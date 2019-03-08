using AQHG.IB.Trade.BaseTests;
using AQHG.Infrastructure.Interfaces.Core;
using System;
using Xunit;
using Microsoft.Extensions.DependencyInjection;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using AQHG.IB.Trade.Repository.Interfaces;
using AQHG.IB.Trade.ServiceAgent;
using AQHG.IB.Trade.Domain.ValueObjects;
using System.Collections.Generic;
using AQHG.IB.Trade.Application.DTOs;
using AutoMapper;
using AQHG.Infrastructure.IoC.Core;
using System.Linq;
using AQHG.IB.Trade.Domain.DomainServices;
using AQHG.WL.Domain.ValueObjects;

namespace AQHG.IB.Trade.Domain.Tests
{
    public class TradeTest : BaseTest
    {
        private ICreateTradeService _createTradeService;
        private ICommodityService _commodityService;
        private ITradeRepository _tradeRepository;

        public TradeTest()
        {
            _createTradeService = ServiceLocator.Instance.GetService<ICreateTradeService>();
            _commodityService = ServiceLocator.Instance.GetService<ICommodityService>();
            _tradeRepository = ServiceLocator.Instance.GetService<ITradeRepository>();
        }

//        [Fact]
//        public async Task Create()
//        {
//            var items = new List<ItemTradeDTO>
//            {
//                new ItemTradeDTO{ ItemId=1, SkuId=1, Num=4 },
//                new ItemTradeDTO{ ItemId=1, SkuId=2, Num=2 },
//                new ItemTradeDTO{ ItemId=2, SkuId=3, Num=5 }
//            };
//            var shippingAddressDTO = new PostTradeShippingAddressDTO
//            {
//                ReceiverName = "xishuai",
//                Country = "china",
//                State = "zhejiang",
//                City = "hangzhou",
//                Address = "xxxxxxx",
//                Mobile = "1234567890"
//            };
//            var tradeDTO = new PostTradeDTO
//            {
//                //Items = items,
//                TradeShippingAddress = shippingAddressDTO,
//                OuterTradeId = "",
//                //ShopId = 1,
//                PurchaseAmount = 0,
//                Commission = 0,
//                BalancePassword = ""
//            };
//
//            var trade = await _createTradeService.Create(tradeDTO);
//            await _unitOfWork.RegisterNew(trade);
//            Assert.True(await _unitOfWork.CommitAsync());
//        }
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
