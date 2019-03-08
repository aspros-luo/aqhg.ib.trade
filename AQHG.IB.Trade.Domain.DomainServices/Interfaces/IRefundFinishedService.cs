using AQHG.IB.Trade.Application.DTOs;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace AQHG.IB.Trade.Domain.DomainServices
{
    public interface IRefundFinishedService
    {
        Task<Domain.Refund> RefundWithReturnPayment(long refundId);
    }
}
