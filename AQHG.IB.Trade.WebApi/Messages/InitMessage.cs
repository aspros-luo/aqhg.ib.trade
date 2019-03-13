using AQHG.IB.Trade.Application.Interfaces;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using RawRabbit;
using RawRabbit.Enrichers.MessageContext.Context;
using System;
using AQHG.IB.MessageModels.Trade;

namespace AQHG.IB.Trade.WebApi.Messages
{
    public static class InitMessage
    {
        public static IBusClient _client;

        public static void BindMessages(this IApplicationBuilder app)
        {
            _client = app.ApplicationServices.GetService<IBusClient>();

           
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
                            
                        }
                    }
                }
                catch (Exception ex)
                {
                   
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

        }
    }
}
