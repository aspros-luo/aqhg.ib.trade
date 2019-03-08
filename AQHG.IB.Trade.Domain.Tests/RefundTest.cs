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
using AQHG.WL.Domain.ValueObjects;
using AQHG.IB.Trade.Domain.DomainServices;

namespace AQHG.IB.Trade.Domain.Tests
{
    public class RefundTest : BaseTest
    {
        private ICommodityService _commodityService;
        private ITradeRepository _tradeRepository;
        private IRefundRepository _refundRepository;
        private IApplyRefundService _applyRefundService;
        private IRefundFinishedService _refundFinishedService;

        public RefundTest()
        {
            _commodityService = ServiceLocator.Instance.GetService<ICommodityService>();
            _tradeRepository = ServiceLocator.Instance.GetService<ITradeRepository>();
            _refundRepository = ServiceLocator.Instance.GetService<IRefundRepository>();
            _applyRefundService = ServiceLocator.Instance.GetService<IApplyRefundService>();
            _refundFinishedService = ServiceLocator.Instance.GetService<IRefundFinishedService>();
        }

        [Fact]
        public async Task Apply()
        {
            var refundDTO = new PostRefundDTO
            {
                TradeId = 1000001,
                OrderId = 4,
                Num = 1,
                RefundType = "refund",
                Reason = "不想买了",
                Description = "就是不想买了",
                PicUrls = "",
                RefundFee = 12
            };

            var refund = await _applyRefundService.Apply(refundDTO);
            _unitOfWork.BeginTransaction();
            await _unitOfWork.RegisterNew(refund);
            await _applyRefundService.Applyed(refund.RefundId, refund.TradeId, refund.OrderId, refund.RefundFee,0,OrderRefundStatus.Refunding);
            Assert.True(await _unitOfWork.CommitAsync());
        }

        [Fact]
        public async Task UpdateRefund()
        {
            var refundDTO = new PutRefundDTO
            {
                RefundId = 1,
                Num = 1,
                RefundType = "refund",
                Reason = "不想买了2",
                Description = "就是不想买了2",
                PicUrls = "",
                RefundFee = 12
            };

            var refund = await _refundRepository.Get(refundDTO.RefundId).Include(x => x.Messages).FirstOrDefaultAsync();
            Assert.NotNull(refund);

            refund.Update(refundDTO.RefundFee, refundDTO.Num, RefundType.Refund, refundDTO.Reason, refundDTO.Description, refundDTO.PicUrls);
            await _unitOfWork.RegisterDirty(refund);
            Assert.True(await _unitOfWork.CommitAsync());
        }

        [Fact]
        public async Task CancelRefund()
        {
            var refundId = 1;

            var refund = await _refundRepository.Get(refundId).Include(x => x.Messages).FirstOrDefaultAsync();
            Assert.NotNull(refund);

            await refund.Cancel();
            await _unitOfWork.RegisterDirty(refund);
            Assert.True(await _unitOfWork.CommitAsync());
        }

        [Fact]
        public async Task AgreeWithReturnGoods()
        {
            var dto = new AgreeWithReturnGoodsDTO
            {
                RefundId = 1,
                Address = "",
                Phone = "",
                ReceiverName = "",
                Zip = "",
                Remark = ""
            };

            var refund = await _refundRepository.Get(dto.RefundId).Include(x => x.Messages).FirstOrDefaultAsync();
            Assert.NotNull(refund);

            refund.AgreeWithReturnGoods(dto.ReceiverName, dto.Phone, dto.Address, dto.Zip, dto.Remark);
            await _unitOfWork.RegisterDirty(refund);
            Assert.True(await _unitOfWork.CommitAsync());
        }

        [Fact]
        public async Task RefuseWithReturnGoods()
        {
            var refundId = 1;
            var remark = "就是要拒绝";

            var refund = await _refundRepository.Get(refundId).Include(x => x.Messages).FirstOrDefaultAsync();
            Assert.NotNull(refund);

            await refund.RefuseWithReturnGoods(remark);
            await _unitOfWork.RegisterDirty(refund);
            Assert.True(await _unitOfWork.CommitAsync());
        }

        [Fact]
        public async Task RefuseRefund()
        {
            var refundId = 6;
            var remark = "就是要拒绝";

            var refund = await _refundRepository.Get(refundId).Include(x => x.Messages).FirstOrDefaultAsync();
            Assert.NotNull(refund);

            await refund.Refuse(remark);
            await _unitOfWork.RegisterDirty(refund);
            Assert.True(await _unitOfWork.CommitAsync());
        }

        [Fact]
        public async Task RetunGoods()
        {
            var refundId = 1;
            var shippingNo = "123456789";
            var companyName = "顺丰";
            var shippingPicUrls = "";

            var refund = await _refundRepository.Get(refundId).Include(x => x.Messages).FirstOrDefaultAsync();
            Assert.NotNull(refund);

            refund.ReturnGoods(shippingNo, companyName, shippingPicUrls);
            await _unitOfWork.RegisterDirty(refund);
            Assert.True(await _unitOfWork.CommitAsync());
        }

        [Fact]
        public async Task AgreeWithReturnPayment()
        {
            var refundId = 1;

            var refund = await _refundFinishedService.RefundWithReturnPayment(refundId);
            Assert.NotNull(refund);

            await _unitOfWork.RegisterDirty(refund);
            Assert.True(await _unitOfWork.CommitAsync());
        }
    }
}
