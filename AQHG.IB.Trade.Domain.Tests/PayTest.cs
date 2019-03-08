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
using AQHG.Domain.ValueObjects;
using AQHG.IB.Trade.Application.DTOs;
using AQHG.Infrastructure.IoC.Core;
using AQHG.WL.Domain.ValueObjects;

namespace AQHG.IB.Trade.Domain.Tests
{
    public class PayTest : BaseTest
    {
        private ITradeRepository _tradeRepository;

        public PayTest()
        {
            _tradeRepository = ServiceLocator.Instance.GetService<ITradeRepository>();
        }

        [Fact]
        public async Task PayWithSuccessed()
        {
            var tradeId = 1000000;
            var payNo = "111122222";
            var payType = PayType.Alipay;
            var payTime = DateTime.Now;

            var trade = await _tradeRepository.Get(tradeId).Include(x => x.Orders).FirstOrDefaultAsync();
            Assert.NotNull(trade);

            await trade.PayWithSuccessed(payType, payNo, payTime,0);
            await _unitOfWork.RegisterDirty(trade);
            Assert.True(await _unitOfWork.CommitAsync());
        }

        [Fact]
        public async Task PayWithTimeout()
        {
            var tradeId = 1000000;

            var trade = await _tradeRepository.Get(tradeId).Include(x => x.Orders).FirstOrDefaultAsync();
            Assert.NotNull(trade);

            trade.PayWithTimeout();
            await _unitOfWork.RegisterDirty(trade);
            Assert.True(await _unitOfWork.CommitAsync());
        }
    }
}
