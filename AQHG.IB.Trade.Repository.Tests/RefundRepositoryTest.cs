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
using AQHG.IB.Trade.Infrastructure;

namespace AQHG.IB.Trade.Repository.Tests
{
    public class RefundRepositoryTest : BaseTest
    {
        private IRefundRepository _refundRepository;

        public RefundRepositoryTest()
        {
            _refundRepository = ServiceLocator.Instance.GetService<IRefundRepository>();
        }

        [Fact]
        public async Task GetRefundsWithSeller()
        {
            var q = "";
            var refundId = 0;
            var refundType = RefundType.Refund;
            var refundStatus = RefundStatus.Applyed;
            var startCreateTime = DateTime.Now;
            var endCreateTime = DateTime.Now;

            var query = _refundRepository.GetBySeller(sellerId, q, refundId, refundType, refundStatus, startCreateTime, endCreateTime);
            var refunds = await query.ToListAsync();
            var refundDTOs = Mapper.Map<List<RefundSellerDTO>>(refunds);

            Console.WriteLine(query.ToSql());
            Assert.NotNull(refundDTOs);
        }

        [Fact]
        public async Task GetRefundDetail()
        {
            var refundId = 1;

            var refund = await _refundRepository.GetBySeller(sellerId, refundId).Include(x => x.Messages).FirstOrDefaultAsync();
            var refundDTO = Mapper.Map<RefundDetailSellerDTO>(refund);
            Assert.NotNull(refundDTO);
        }

        [Fact]
        public async Task GetRefundMessagesWithBuyer()
        {
            var refundId = 1;

            var refund = await _refundRepository.GetByBuyer(buyerId, refundId).Include(x => x.Messages).FirstOrDefaultAsync();
            Assert.NotNull(refund);

            var messsageDTOs = Mapper.Map<List<RefundMessageDTO>>(refund.Messages);
            Assert.NotNull(messsageDTOs);
        }
    }
}
