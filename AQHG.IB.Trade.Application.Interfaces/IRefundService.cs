using AQHG.IB.Trade.Application.DTOs;
using AQHG.IB.Trade.Domain.ValueObjects;
using AQHG.Infrastructure.Common.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AQHG.IB.Trade.Application.Interfaces
{
    public interface IRefundService
    {
        #region 退款状态操作
        Task<SubmitResult> Apply(PostRefundDTO refundDTO);

        Task<SubmitResult> Update(PutRefundDTO refundDTO);

        Task<SubmitResult> Cancel(long refundId);

        Task<SubmitResult> AgreeWithReturnGoods(long refundId, string receiverName, string phone, string address, string zip, string remark);

        Task<SubmitResult> RefuseWithReturnGoods(long refundId, string remark);

        Task<SubmitResult> Refuse(long refundId, string remark);

        Task<SubmitResult> ReturnGoods(long refundId, string shippingNo, string companyName, string shippingPicUrls);

        Task<SubmitResult> AgreeWithReturnPayment(long refundId);
        #endregion

        Task<List<RefundMessageDTO>> GetRefundMessages(long refundId);

        Task<PagingResult<RefundDTO>> GetRefunds(int pageIndex, int pageSize);

        Task<PagingResult<RefundDTO>> GetSellerRefunds(bool refunding, int pageIndex, int pageSize);

        Task<RefundDeatilDTO> GetRefundDetail(long refundId);

        Task<PagingResult<RefundSellerDTO>> GetRefundsWithSeller(string title, long refundId, RefundType? refundType, RefundStatus? refundStatus, DateTime startCreateTime, DateTime endCreateTime, int pageIndex, int pageSize);

        Task<RefundDetailSellerDTO> GetRefundDetailWithSeller(long refundId);

        Task<Tuple<int,int>> GetStatistics();
    }
}
