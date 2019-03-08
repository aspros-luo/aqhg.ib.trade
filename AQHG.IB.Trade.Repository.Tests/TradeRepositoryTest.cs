using AQHG.IB.Trade.BaseTests;
using AQHG.IB.Trade.Repository.Interfaces;
using System;
using System.Threading.Tasks;
using Xunit;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using AQHG.IB.Trade.ServiceAgent;
using AQHG.IB.Trade.Application.DTOs;
using System.Collections.Generic;
using AQHG.IB.Trade.Domain.ValueObjects;
using Newtonsoft.Json;
using AutoMapper;
using System.ComponentModel;
using AQHG.Infrastructure.IoC.Core;
using AQHG.WL.Domain.ValueObjects;

namespace AQHG.IB.Trade.Repository.Tests
{
    public class TradeRepositoryTest : BaseTest
    {
        private ITradeRepository _tradeRepository;



        public TradeRepositoryTest()
        {
            _tradeRepository = ServiceLocator.Instance.GetService<ITradeRepository>();
        }

        [Theory]
        [InlineData(null, null)]
        public async Task GetTradesWithSeller(TradeTabCode tradeTabCode, TradeModel? tradeModel)
        {
            var tradeId = 1;
            var title = "";
            var outerTradeId = "";
            var startConsignTime = DateTime.Now;
            var endConsignTime = DateTime.Now;
            var startEndtime = DateTime.Now;
            var endEndtime = DateTime.Now;
            var pageNo = 1;
            var pageSize = 30;
            var ownDelivery = 0;
            var skip = (pageNo - 1) * pageSize;

            var trades = await _tradeRepository.GetByQuery( tradeTabCode, tradeId, title, outerTradeId, tradeModel, startConsignTime, endConsignTime, startEndtime, endEndtime, ownDelivery, sellerId)
                .OrderBy(x => x.GmtCreated).Skip(skip).Take(pageSize).ToListAsync();
            var tradeDTOs = Mapper.Map<List<TradeSellerDTO>>(trades);
            Assert.NotNull(tradeDTOs);
        }

        [Fact]
        public async Task GetTradeDetailWithSeller()
        {
            var tradeId = 1;

            var trade = await _tradeRepository.GetBySeller(sellerId, tradeId).FirstOrDefaultAsync();
            var tradeDTO = Mapper.Map<TradeDetailSellerDTO>(trade);
            Assert.NotNull(tradeDTO);
        }
    }
}
