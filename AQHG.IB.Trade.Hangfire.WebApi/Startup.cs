using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using System.IO;
using Serilog;
using AQHG.Infrastructure.IoC.Core;
using Hangfire;
using Hangfire.MemoryStorage;
using MySql.Data.MySqlClient;
using Dapper;
using AQHG.IB.Trade.Repository.Interfaces;
using Microsoft.EntityFrameworkCore;
using AQHG.IB.Trade.Domain.ValueObjects;
using AQHG.Infrastructure.Interfaces.Core;
using AQHG.IB.Trade.BootStrapper;
using RawRabbit.Enrichers.MessageContext;
using RawRabbit.Enrichers.MessageContext.Context;
using RawRabbit.Operations.PrePublish;
using RawRabbit.Enrichers.GlobalExecutionId;
using RawRabbit.vNext.Pipe;
using RawRabbit.vNext;
using RawRabbit;
using AQHG.WL.Log.MessageModels;
using AQHG.Infrastructure.Configuration;
using AQHG.IB.Trade.Hangfire.WebApi.Filters;
using AQHG.IB.Trade.ServiceAgent;
using AQHG.WL.Domain.ValueObjects;
using AQHG.WL.MessageModels.UCenter;
using AQHG.IB.Trade.Application.Interfaces;
using AQHG.IB.Trade.Domain.DomainServices;
using AQHG.IB.Trade.Domain.ValueObjects.FirstOrderModel;
using AQHG.IB.Trade.ServiceAgent.Interfaces;
using Newtonsoft.Json;

namespace AQHG.IB.Trade.Hangfire.WebApi
{
    public class Startup
    {
        private readonly string _rootPath;
        private readonly string _environmentName;

        public Startup(IHostingEnvironment env)
        {
            _rootPath = env.ContentRootPath;
            _environmentName = env.EnvironmentName;
            var builder = new ConfigurationBuilder()
                .SetBasePath(_rootPath)
                .AddJsonConsul(Program.ConfigurationRegistry)
                .AddJsonFile("appsettings.json", optional: true, reloadOnChange: true)
                .AddJsonFile($"appsettings.{_environmentName}.json", optional: true, reloadOnChange: true)
                .AddEnvironmentVariables();
            Configuration = builder.Build();

            if (env.IsEnvironment("Development"))
            {
                // This will push telemetry data through Application Insights pipeline faster, allowing you to view results immediately.
                builder.AddApplicationInsightsSettings(developerMode: true);
            }

            Serilog.Log.Logger = new LoggerConfiguration()
            .MinimumLevel.Error()
            .WriteTo.Sentry(Configuration["data:SentryDsn"], Serilog.Events.LogEventLevel.Error)
            //.WriteTo.RollingFile(Path.GetFullPath("logs/log-{Date}.txt"))
            .CreateLogger();
        }

        public IConfigurationRoot Configuration { get; }

        // This method gets called by the runtime. Use this method to add services to the container.
        public void ConfigureServices(IServiceCollection services)
        {
            // Add framework services.
            services.AddHangfire(config =>
                config.UseStorage(new MemoryStorage()));

            services.Configure(Configuration["data:ConnectionString"], false);

            services.AddMvc();
            services.AddOptions();

            //web api程序中rawrabbit 注入
            services.AddRawRabbit(new RawRabbitOptions
            {
                Configuration = cfg => cfg.SetBasePath(Directory.GetCurrentDirectory())
                    .AddJsonFile("rawrabbit.json", optional: true, reloadOnChange: true)
                    .AddJsonFile($"rawrabbit.{_environmentName}.json", optional: true, reloadOnChange: true),
                Plugins = p => p.UseMessageContext(context => new MessageContext { GlobalRequestId = Guid.NewGuid() })
                    .UseStateMachine()
                    .UsePrePublish()
                    .UseGlobalExecutionId()
            });
        }

        // This method gets called by the runtime. Use this method to configure the HTTP request pipeline.
        public void Configure(IApplicationBuilder app, IHostingEnvironment env, ILoggerFactory loggerFactory)
        {
            ServiceLocator.Instance = app.ApplicationServices;
            loggerFactory.AddSerilog();
            //loggerFactory.AddConsole(Configuration.GetSection("Logging"));
            //loggerFactory.AddDebug();

            app.UseMvc();

            app.UseHangfireServer();
            app.UseHangfireDashboard("/hangfire", new DashboardOptions()
            {
                Authorization = new[] { new CustomAuthorizeFilter() }
            });
            RecurringJob.AddOrUpdate(() => PayWithTimeOut(), Cron.MinuteInterval(3));
            RecurringJob.AddOrUpdate(() => ConfirmGoodsWithTimeout(), Cron.MinuteInterval(3));
            RecurringJob.AddOrUpdate(() => BuyerRefundWithTimeOut(), Cron.MinuteInterval(3));
            RecurringJob.AddOrUpdate(() => AddTrace(), Cron.HourInterval(6));
            RecurringJob.AddOrUpdate(() => FundSettle(), Cron.HourInterval(1));
            RecurringJob.AddOrUpdate(() => RateTrade(), Cron.DayInterval(15));

            //            BackgroundJob.Enqueue(() => ComformAmount());
        }

        public static async Task PayWithTimeOut()
        {
            var busClient = ServiceLocator.Instance.GetService<IBusClient>();
            var tradeRepository = ServiceLocator.Instance.GetService<ITradeRepository>();
            var unitOfWork = ServiceLocator.Instance.GetService<IUnitOfWork>();
            var tradeIds = new List<long>();

            try
            {
                var trades = await tradeRepository.GetAll().Include(x => x.Orders).Where(x => x.Status == TradeStatus.WaitBuyerPay && x.PayTimeout < DateTime.Now && !x.BuyerDeleted && !x.SellerDeleted).ToListAsync();
                foreach (var trade in trades)
                {
                    tradeIds.Add(trade.TradeId);
                    trade.PayWithTimeout();
                    await unitOfWork.RegisterDirty(trade);
                }
                if (trades.Count > 0)
                {
                    if (await unitOfWork.CommitAsync())
                    {
                        foreach (var trade in trades)
                        {
                            await trade.ReductionBanlanceAndQuantity();
                            //交易支付后更改首单状态
//                            if (JsonConvert.DeserializeObject<FirstOrderModel>(trade.Feature).FirstOrder)
//                            {
//                                await busClient.PublishAsync(new UserCreateFirstOrderModel { UserId = trade.BuyerId, HasTrade = false });
//                            }
                        }
                       
                    }
                    else
                    {
                        await busClient.PublishAsync(new OperationLogModel { EntityId = string.Join(",", tradeIds), Memo = "交易/订单数据保存失败（支付超时时）", ErrorMsg = "" });
                    }
                }
                Console.WriteLine("PayWithTimeOut!");
            }
            catch (Exception ex)
            {
                await busClient.PublishAsync(new OperationLogModel { EntityId = string.Join(",", tradeIds), Memo = "交易/订单处理失败（支付超时时）", ErrorMsg = ex.Message });
            }
        }

        public static async Task ConfirmGoodsWithTimeout()
        {
            var busClient = ServiceLocator.Instance.GetService<IBusClient>();
            var tradeRepository = ServiceLocator.Instance.GetService<ITradeRepository>();
            var unitOfWork = ServiceLocator.Instance.GetService<IUnitOfWork>();
            var tradeIds = new List<long>();

            try
            {
                var trades = await tradeRepository.GetAll().Include(x => x.Orders).Where(x => x.Status == TradeStatus.WaitBuyerConfirmGoods && x.EndTimeout < DateTime.Now && !x.BuyerDeleted && !x.SellerDeleted).ToListAsync();
                foreach (var trade in trades)
                {
                    tradeIds.Add(trade.TradeId);
                    trade.ConfirmGoods();
                    await trade.ConfirmGoodsed();
                    await unitOfWork.RegisterDirty(trade);
                }
                if (trades.Count > 0)
                {
                    if (await unitOfWork.CommitAsync())
                    {
//                      foreach (var trade in trades)
//                        {
//                      
//                        }
                    }
                    else
                    {
                        await busClient.PublishAsync(new OperationLogModel { EntityId = string.Join(",", tradeIds), Memo = "交易/订单数据保存失败（确认收货超时时）", ErrorMsg = "" });
                    }
                }
                Console.WriteLine("ConfirmGoodsWithTimeout!");
            }
            catch (Exception ex)
            {
                await busClient.PublishAsync(new OperationLogModel { EntityId = string.Join(",", tradeIds), Memo = "交易/订单处理失败（确认收货超时时）", ErrorMsg = ex.StackTrace });
            }
        }

        public static async Task BuyerRefundWithTimeOut()
        {
            var busClient = ServiceLocator.Instance.GetService<IBusClient>();
            var refundRepository = ServiceLocator.Instance.GetService<IRefundRepository>();
            var unitOfWork = ServiceLocator.Instance.GetService<IUnitOfWork>();
            var applyRefundService = ServiceLocator.Instance.GetService<IApplyRefundService>();
            var refundIds = new List<long>();

            try
            {
                var refunds = await refundRepository.GetAll().Include(x => x.Messages)
                    .Where(x => (x.RefundStatus == RefundStatus.WaitSellerRefund ||
                    x.RefundStatus == RefundStatus.Rejected ||
                    x.RefundStatus == RefundStatus.AgreedReturnGoods ||
                    x.RefundStatus == RefundStatus.WaitBuyerReturnGoods) &&
                    x.BuyerTimeout < DateTime.Now)
                    .ToListAsync();
                foreach (var refund in refunds)
                {
                    refundIds.Add(refund.RefundId);
                    await refund.BuyerDealWithTimeout();
                    await unitOfWork.RegisterDirty(refund);
                    await applyRefundService.Applyed(refund.RefundId, refund.TradeId, refund.OrderId, refund.RefundFee, refund.Num, OrderRefundStatus.RefundClosed);
                }
                if (refunds.Count > 0)
                {
                    if (!await unitOfWork.CommitAsync())
                    {
                        await busClient.PublishAsync(new OperationLogModel { EntityId = string.Join(",", refundIds), Memo = "退款数据保存失败（买家处理超时时）", ErrorMsg = "" });
                    }
                }
                Console.WriteLine("BuyerRefundWithTimeOut!");
            }
            catch (Exception ex)
            {
                await busClient.PublishAsync(new OperationLogModel { EntityId = string.Join(",", refundIds), Memo = "退款处理失败（买家处理超时时）", ErrorMsg = ex.Message });
            }
        }

        public static async Task AddTrace()
        {
            var busClient = ServiceLocator.Instance.GetService<IBusClient>();
            var logisticsService = ServiceLocator.Instance.GetService<ILogisticsService>();

            try
            {
                await logisticsService.AddTrace();
                Console.WriteLine("AddTrace!");
            }
            catch (Exception ex)
            {
                await busClient.PublishAsync(new OperationLogModel { Memo = "获取物流流转信息失败（定时执行时）", ErrorMsg = ex.Message });
            }
        }

//        public static async Task UpdateKaolaStock()
//        {
//            var busClient = ServiceLocator.Instance.GetService<IBusClient>();
//            var storageService = ServiceLocator.Instance.GetService<IStorageService>();
//
//            try
//            {
//                await storageService.UpdateKaolaStock(SupplierInfo.SinoSkyInternationnal);
//                Console.WriteLine("UpdateKaolaStock!");
//            }
//            catch (Exception ex)
//            {
//                await busClient.PublishAsync(new OperationLogModel { Memo = "更新考拉库存失败（定时执行时）", ErrorMsg = ex.Message });
//            }
//        }

        public static async Task FundSettle()
        {
            var busClient = ServiceLocator.Instance.GetService<IBusClient>();
            var fundService = ServiceLocator.Instance.GetService<IFundService>();
            try
            {
                await fundService.HangFireFundSettle();
                Console.WriteLine("FundSettle!");
            }
            catch (Exception ex)
            {
                await busClient.PublishAsync(new OperationLogModel { Memo = "确认资金到账失败（定时执行时）", ErrorMsg = ex.StackTrace });
            }
        }

        public static async Task RateTrade()
        {
            var busClient = ServiceLocator.Instance.GetService<IBusClient>();
            var tradeRateService = ServiceLocator.Instance.GetService<ITradeRateService>();
            var userService = ServiceLocator.Instance.GetService<IUserService>();
            var tradeRepository = ServiceLocator.Instance.GetService<ITradeRepository>();
            try
            {
                var trades = await tradeRepository.GetAll().Include(x => x.Orders).Where(x => x.Status == TradeStatus.TradeFinished && x.GmtModified < DateTime.Now.AddDays(15) && !x.BuyerDeleted && !x.SellerDeleted).ToListAsync();
                var rateTradeModels= new List<RateTradeModel>();
                foreach (var trade in trades)
                {
                    rateTradeModels.AddRange(trade.Orders.Select(order => new RateTradeModel()
                    {
                        UserId = order.BuyerId, Nick = order.BuyerNick, Avatar = userService.GetUser(order.BuyerId).Result.Avatar, TradeId = trade.TradeId, OrderId = order.OrderId, ItemId = order.ItemId, Properties = order.PropertiesName, SkuId = order.SkuId, PicUrl = order.PicUrl,Title = order.Title
                    }));
                }
                await tradeRateService.RateTradeWithTimeOut(rateTradeModels);
                Console.WriteLine("Rate Trade!");
            }
            catch (Exception ex)
            {
                await busClient.PublishAsync(new OperationLogModel { Memo = "自动评价（定时执行时）", ErrorMsg = ex.StackTrace });
            }
        }

        class RateTradeModel
        {
            public  long UserId { get; set; }
            public string Nick { get; set; }
            public string Avatar { get; set; }
            public long TradeId { get; set; }
            public long OrderId { get; set; }
            public long ItemId { get; set; }
            public string Properties { get; set; }
            public string Title { get; set; }
            public long SkuId { get; set; }
            public string PicUrl { get; set; }
            
        }
    }
}
