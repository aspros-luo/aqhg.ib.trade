using AQHG.IB.Trade.Application.DTOs;
using AQHG.IB.ValueObjects;
using System.Threading.Tasks;

namespace AQHG.IB.Trade.Domain.DomainServices
{
    public interface IApplyRefundService
    {
        Task<Domain.Refund> Apply(PostRefundDTO refundDTO);

        Task Applyed(long refundId, long tradeId, long orderId, decimal refundFee,int num,OrderRefundStatus orderRefundStatus);
    }
}
