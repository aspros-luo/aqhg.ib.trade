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
using Microsoft.AspNetCore.Cors.Infrastructure;
using AQHG.IB.Trade.BootStrapper;
using Newtonsoft.Json.Serialization;
using AQHG.IB.Trade.Infrastructure;
using System.Net;
using Microsoft.AspNetCore.Diagnostics;
using Newtonsoft.Json;
using System.Text;
using AQHG.Domain.ValueObjects;
using AQHG.Infrastructure.Middleware.Core;
using AQHG.Infrastructure.Configuration;
using RawRabbit.Extensions.Client;
using RawRabbit.Common;
using RawRabbit.vNext.Logging;
using AQHG.Infrastructure.IoC.Core;
using AQHG.IB.Trade.WebApi.Messages;
using RawRabbit.Enrichers.MessageContext;
using RawRabbit.Enrichers.MessageContext.Context;
using RawRabbit.Operations.PrePublish;
using RawRabbit.Enrichers.GlobalExecutionId;
using RawRabbit.vNext.Pipe;
using RawRabbit.vNext;
using AQHG.Infrastructure.ServiceDiscovery;
using RawRabbit;
using Swashbuckle.AspNetCore.Swagger;
using AQHG.Infrastructure.Swagger.Core;

namespace AQHG.IB.Trade.WebApi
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
            services.ConfigureReloadable<ConsulUserLvConfig>(Configuration, Program.ConfigurationRegistry);

            services.AddCors(options =>
            {
                options.AddPolicy("default", policy =>
                {
                    policy.AllowAnyOrigin()
                        .AllowAnyHeader()
                        .AllowAnyMethod()
                        .AllowAnyOrigin();
                });
            });

            // Add framework services.
            services.AddMvc(options =>
            {
                options.Filters.Add(typeof(WebApiResultMiddleware));
                options.RespectBrowserAcceptHeader = true;
            })
            .AddJsonOptions(options =>
            {
                options.SerializerSettings.DateFormatString = "yyyy-MM-dd HH:mm";
            });
            //            .AddJsonOptions(options => options.SerializerSettings.ContractResolver = new DefaultContractResolver()
            //            {
            //#if !DEBUG
            //                NamingStrategy = new CamelCaseNamingStrategy()
            //#else
            //                NamingStrategy = new SnakeCaseNamingStrategy()
            //#endif
            //            });

            services.Configure(Configuration["data:ConnectionString"]);

            services.AddOptions();
            //services.ConfigureReloadable<ConsulConfig>(Configuration, Program.ConfigurationRegistry);
            services.AddSingleton(Configuration);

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

            services.AddDistributedRedisCache(options =>
            {
                options.InstanceName = "";
                options.Configuration = Configuration["BasicSetting:RedisServer"];
            });

            services.AddSwaggerGen(options =>
            {
                options.SwaggerDoc("v1", new Info
                {
                    Version = "v1",
                    Title = "爱琴嗨购API开放平台",
                    Description = "交易/退款模块（trade/refund）",
                });
                options.DocumentFilter<CustomDocumentFilter>();
                options.OperationFilter<CustomOperationFilter>();
            });

            services.BuildServiceProvider();
        }

        // This method gets called by the runtime. Use this method to configure the HTTP request pipeline.
        public void Configure(IApplicationBuilder app, IHostingEnvironment env, ILoggerFactory loggerFactory)
        {
            ServiceLocator.Instance = app.ApplicationServices;
            loggerFactory.AddSerilog();
            //loggerFactory.AddConsole(Configuration.GetSection("Logging"));
            //loggerFactory.AddDebug();

            app.UseErrorHandling();
            //app.UseCors("default");
            app.UseSwagger();
            //app.UseRewriteQueryString();
            app.BindMessages();

            app.UseIdentityServerAuthentication(new IdentityServerAuthenticationOptions
            {
                Authority = Configuration["BasicSetting:IssuerUri"],
                ApiName = "trade_refund",
                RequireHttpsMetadata = false
            });

            app.UseMvc();
        }
    }
}
