using AQHG.IB.MessageModels.Trade;
using AQHG.IB.Trade.Application.Interfaces;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using RawRabbit;
using RawRabbit.Enrichers.MessageContext.Context;
using System;

namespace AQHG.IB.Trade.WebApi.Messages
{
    public static class InitMessage
    {
        public static IBusClient Client;

        public static void BindMessages(this IApplicationBuilder app)
        {
            Client = app.ApplicationServices.GetService<IBusClient>();
           
            Client.SubscribeAsync<PaySuccessedModel, MessageContext>(async (msg, context) =>
            {
                try
                {
                    var scopeFactory = app.ApplicationServices.GetRequiredService<IServiceScopeFactory>();
                    using (var scope = scopeFactory.CreateScope())
                    {
                        var tradeService = scope.ServiceProvider.GetService<ITradeService>();
                        var result = await tradeService.PaySuccessed(msg.TradeIds, msg.PayType, msg.PayNo, msg.PayTime, msg.TotalAmount);
                        if (!result.IsSuccess)
                        {
                            
                        }
                    }
                }
                catch (Exception e)
                {
                    Console.WriteLine(e);
                    throw;
                }
            });

            Client.SubscribeAsync<TradeConfirmDeliveryModel, MessageContext>(async (msg, context) =>
            {
                try
                {
                    var scopeFactory = app.ApplicationServices.GetRequiredService<IServiceScopeFactory>();
                    using (var scope = scopeFactory.CreateScope())
                    {
                        var tradeService = scope.ServiceProvider.GetService<ITradeService>();
                        var result = await tradeService.ConfirmDelivery(msg.TradeId, msg.OrderIds, msg.IsPartCosign, msg.ShipingNo, msg.LogisticsCompany,msg.ShippingType);
                        if (!result.IsSuccess)
                        {

                        }
                    }
                }
                catch (Exception e)
                {
                    Console.WriteLine(e);
                    throw;
                }
            });
        }
    }
}
