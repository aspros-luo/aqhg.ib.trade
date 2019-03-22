using System.Collections.Generic;
using System.Threading.Tasks;
using AQHG.IB.Trade.Application.DTOs;
using AQHG.IB.Trade.Application.DTOs.Trade;
using AQHG.IB.Trade.Application.Interfaces;
using AQHG.IB.Trade.BaseTests;
using AQHG.IB.Trade.Domain.DomainServices;
using AQHG.IB.Trade.Repository.Interfaces;
using AQHG.IB.Trade.ServiceAgent;
using AQHG.Infrastructure.IoC.Core;
using Microsoft.Extensions.DependencyInjection;
using Newtonsoft.Json;
using Xunit;

namespace AQHG.IB.Trade.Domain.Tests
{
    public class TradeTest : BaseTest
    {
        private ITradeService _createTradeService;

        public TradeTest()
        {
            
            _createTradeService = ServiceLocator.Instance.GetService<ITradeService>();

        }

        [Fact]
        public async Task Create()
        {
            var str = @"{
	""is_from_cart"":""true"",
	""own_delivery"":""false"",
	""split_trades"":
	[
		{
                    ""items"": [
                        {
                            ""item_id"": 10004362,
                            ""num"": 2,
                            ""sku_id"": 7412,
                            ""trade_model"": 1
                        },
                        {
                            ""item_id"": 10004362,
                            ""num"": 1,
                            ""sku_id"": 7413,
                            ""trade_model"": 1
                        }
                    ],
                    ""outer_trade_id"": ""09e267d4-ca73-4af4-af8c-00665d6afc7e"",
                    ""post_fee"": 0,
                    ""seller_id"": 1021,
                    ""shop_id"": 2,
                    ""shop_name"": """",
                    ""memo"":"""",
                    ""tax_fee"": 0,
                    ""total_fee"": 6.66
                }
	],
	""trade_contact"":
	{
		""contact_name"":""18658130328"",
		""mobile"":""18658130328""
	}
}";
            var data = JsonConvert.DeserializeObject<PostCreateTrade>(str);
            var trade = await _createTradeService.CreateTrade(data);
            await _unitOfWork.RegisterNew(trade);
            Assert.True(await _unitOfWork.CommitAsync());
        }
//
//        [Fact]
//        public async Task CancelTrade()
//        {
//            var tradeId = 1000000;
//
//            var trade = await _tradeRepository.GetByBuyer(buyerId, tradeId).Include(x => x.Orders).FirstOrDefaultAsync();
//            Assert.NotNull(trade);
//
//            trade.Cancel();
//            await _unitOfWork.RegisterDirty(trade);
//            Assert.True(await _unitOfWork.CommitAsync());
//        }
//
//        [Fact]
//        public async Task DeleteTrade()
//        {
//            var tradeId = 1000000;
//
//            var trade = await _tradeRepository.Get(tradeId).FirstOrDefaultAsync();
//            Assert.NotNull(trade);
//            Assert.True(trade.Delete(buyerId));
//
//            await _unitOfWork.RegisterDirty(trade);
//            Assert.True(await _unitOfWork.CommitAsync());
//        }
//
//        [Fact]
//        public async Task AdjustedAmount()
//        {
//            var tradeId = 1000000;
//            var adjustFee = 10;
//            var postFee = "10";
//
//            var trade = await _tradeRepository.GetBySeller(sellerId, tradeId).Include(x => x.Orders).FirstOrDefaultAsync();
//            Assert.NotNull(trade);
//
//            trade.AdjustedAmount(adjustFee, postFee);
//            await _unitOfWork.RegisterDirty(trade);
//            Assert.True(await _unitOfWork.CommitAsync());
//        }
//
//        [Fact]
//        public async Task ConfirmDelivery()
//        {
//            var tradeId = 1000000;
//            var orderIds = "1,2";
//            var isPartCosign = true;
//            var shipingNo = "1234567";
//            var logisticsCompany = "Ë³·á";
//            var shippingType = ShippingType.Express;
//
//            var oids = orderIds.Split(',').Select(long.Parse).ToList();
//            var trade = await _tradeRepository.GetBySeller(sellerId, tradeId).Include(x => x.Orders).Where(x => x.Orders.Any(o => oids.Contains(o.OrderId))).FirstOrDefaultAsync();
//            Assert.NotNull(trade);
//
//            trade.ConfirmDelivery(orderIds, isPartCosign, shipingNo, logisticsCompany, shippingType);
//            await _unitOfWork.RegisterDirty(trade);
//            Assert.True(await _unitOfWork.CommitAsync());
//        }
//
//        [Fact]
//        public async Task ConfirmGoods()
//        {
//            var tradeId = 1000000;
//
//            var trade = await _tradeRepository.GetByBuyer(buyerId, tradeId).Include(x => x.Orders).FirstOrDefaultAsync();
//            Assert.NotNull(trade);
//
//             trade.ConfirmGoods();
//            await _unitOfWork.RegisterDirty(trade);
//            Assert.True(await _unitOfWork.CommitAsync());
//        }
//
//        [Fact]
//        public async Task ConfirmGoodsTimeout()
//        {
//            var tradeId = 1000000;
//
//            var trade = await _tradeRepository.GetByBuyer(buyerId, tradeId).Include(x => x.Orders).FirstOrDefaultAsync();
//            Assert.NotNull(trade);
//
//             trade.ConfirmGoods();
//            await _unitOfWork.RegisterDirty(trade);
//            Assert.True(await _unitOfWork.CommitAsync());
//        }
    }
}
