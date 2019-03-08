using AQHG.IB.Trade.Application.Interfaces;
using AQHG.WL.Log.MessageModels;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using RawRabbit;
using RawRabbit.Enrichers.MessageContext.Context;
using System;
using AQHG.WL.Trade.MessageModels;

namespace AQHG.IB.Trade.WebApi.Messages
{
    public static class InitMessage
    {
        public static IBusClient _client;

        public static void BindMessages(this IApplicationBuilder app)
        {
            _client = app.ApplicationServices.GetService<IBusClient>();

            _client.SubscribeAsync<TradeConfirmDeliveryModel, MessageContext>(async (msg, context) =>
            {
                try
                {
                    var scopeFactory = app.ApplicationServices.GetRequiredService<IServiceScopeFactory>();
                    using (var scope = scopeFactory.CreateScope())
                    {
                        var _tradeService = scope.ServiceProvider.GetService<ITradeService>();
                        var result = await _tradeService.ConfirmDelivery(msg.TradeId, msg.OrderIds, msg.IsPartCosign, msg.ShipingNo, msg.LogisticsCompany, msg.ShippingType);
                        if (!result.IsSuccess)
                        {
                            await _client.PublishAsync(new OperationLogModel { EntityId = msg.TradeId.ToString(), Memo = "（业务错误）确认发货失败，物流调用交易修改状态（TradeService.ConfirmDelivery）", ErrorMsg = result.Message });
                        }
                    }
                }
                catch (Exception ex)
                {
                    await _client.PublishAsync(new OperationLogModel { EntityId = msg.TradeId.ToString(), Memo = "（异常错误）确认发货失败，物流调用交易修改状态（TradeService.ConfirmDelivery）", ErrorMsg = ex.Message });
                }
            });

            _client.SubscribeAsync<PaySuccessedModel, MessageContext>(async (msg, context) =>
            {
                try
                {
                    var scopeFactory = app.ApplicationServices.GetRequiredService<IServiceScopeFactory>();
                    using (var scope = scopeFactory.CreateScope())
                    {
                        var _tradeService = scope.ServiceProvider.GetService<ITradeService>();
                        var result = await _tradeService.PaySuccessed(msg.TradeIds, msg.PayType, msg.PayNo, msg.PayTime, msg.TotalAmount);
                        if (!result.IsSuccess)
                        {
                            await _client.PublishAsync(new OperationLogModel { EntityId = string.Join(",", msg.TradeIds), Memo = "（业务错误）支付成功回调交易失败（TradeService.PaySuccessed）", ErrorMsg = result.Message });
                        }
                    }
                }
                catch (Exception ex)
                {
                    await _client.PublishAsync(new OperationLogModel { EntityId = string.Join(",", msg.TradeIds), Memo = "（异常错误）支付成功回调交易失败（TradeService.PaySuccessed）", ErrorMsg = ex.Message });
                }
            });

            //            _client.SubscribeAsync<CreateTradeModel, MessageContext>(async (msg, context) =>
            //            {
            //                try
            //                {
            //                    var scopeFactory = app.ApplicationServices.GetRequiredService<IServiceScopeFactory>();
            //                    using (var scope = scopeFactory.CreateScope())
            //                    {
            //                        var _tradeService = scope.ServiceProvider.GetService<ITradeService>();
            //                        var result = await _tradeService.CreateWithKaola(msg);
            //                        if (!result.IsSuccess)
            //                        {
            //                            await _client.PublishAsync(new CreateTradeFailedModel { ErrorMsg = result.Message });
            //                        }
            //                        await _client.PublishAsync(new CreateTradeSuccessedModel());
            //                    }
            //                }
            //                catch (Exception ex)
            //                {
            //                    await _client.PublishAsync(new CreateTradeFailedModel { ErrorMsg = ex.Message });
            //                }
            //            });

            //            _client.SubscribeAsync<CancelTradeModel, MessageContext>(async (msg, context) =>
            //            {
            //                try
            //                {
            //                    var scopeFactory = app.ApplicationServices.GetRequiredService<IServiceScopeFactory>();
            //                    using (var scope = scopeFactory.CreateScope())
            //                    {
            //                        var _tradeService = scope.ServiceProvider.GetService<ITradeService>();
            //                        var result = await _tradeService.CancelWithKaola(msg.OrderId);
            //                        if (!result.IsSuccess)
            //                        {
            //                            await _client.PublishAsync(new CancelTradeFailedModel { ErrorMsg = result.Message });
            //                        }
            //                        await _client.PublishAsync(new CancelTradeSuccessedModel());
            //                    }
            //                }
            //                catch (Exception ex)
            //                {
            //                    await _client.PublishAsync(new CancelTradeFailedModel { ErrorMsg = ex.Message });
            //                }
            //            });

            _client.SubscribeAsync<TradeConformAmountModel, MessageContext>(async (msg, context) =>
            {
                try
                {
                    var scopeFactory = app.ApplicationServices.GetRequiredService<IServiceScopeFactory>();
                    using (var scope = scopeFactory.CreateScope())
                    {
                        var tradeService = scope.ServiceProvider.GetService<ITradeService>();
                        var result = await tradeService.ConformAmount(msg);
                        if (!result.IsSuccess)
                        {
                            await _client.PublishAsync(new OperationLogModel
                            {
                                EntityId = msg.TradeId.ToString(),
                                Memo = "（业务错误）确认资金到账失败（TradeService.ConformAmount）",
                                ErrorMsg = result.Message
                            });
                        }
                    }
                }
                catch (Exception ex)
                {
                    await _client.PublishAsync(new OperationLogModel { EntityId = msg.TradeId.ToString(), Memo = "（业务错误）确认资金到账异常（TradeService.ConformAmount）", ErrorMsg = ex.Message });
                }
            });
        }
    }
}
