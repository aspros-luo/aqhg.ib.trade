using System.Collections.Generic;
using System.Threading.Tasks;
using AQHG.IB.Trade.Application.DTOs;
using AQHG.IB.Trade.Application.DTOs.Trade;
using AQHG.IB.Trade.Application.Interfaces;
using AQHG.IB.Trade.BaseTests;
using AQHG.IB.Trade.Domain.DomainServices;
using AQHG.IB.Trade.Domain.Trade;
using AQHG.IB.Trade.Repository.Interfaces;
using AQHG.IB.Trade.ServiceAgent;
using AQHG.IB.ValueObjects;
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
//            _createTradeService = ServiceLocator.Instance.GetService<ITradeService>();
        }

        [Fact]
        public async Task Create()
        {
            var orders = new List<Order>();
            var order = new Order(1, 12, 12, 0, 0, "","", "", 1021,
                                  "", buyerId, "a", "title", "pic", 10, 1,
                                  "pro", 0,0, 0, 0);
            orders.Add(order);
            var contact = new TradeContact("a","18658130326");
            var address= new TradeShippingAddress();
            var trade = new Trade.Trade(1, buyerId, "", TradeModel.General, 
                                 orders, address,
                                2, "aa", "",
                                 0,false,null,"");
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
