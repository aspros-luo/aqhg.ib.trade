using AQHG.IB.Trade.Application.DTOs;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using AQHG.WL.Domain.ValueObjects;

namespace AQHG.IB.Trade.Domain.DomainServices
{
    public interface IApplyRefundService
    {
        Task<Domain.Refund> Apply(PostRefundDTO refundDTO);

        Task Applyed(long refundId, long tradeId, long orderId, decimal refundFee,int num,OrderRefundStatus orderRefundStatus);
    }
}
