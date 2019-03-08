using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace AQHG.IB.Trade.Domain.ValueObjects
{
    public enum RefundStatus
    {
        /// <summary>
        /// 买家已经申请退款，等待卖家同意
        /// </summary>
        [Display(Description = "已申请")]
        Applyed = 0,

        /// <summary>
        /// 买家取消退款申请
        /// </summary>
        [Display(Description = "已取消")]
        Canclelled = 1,

        /// <summary>
        /// 卖家同意退款申请
        /// </summary>
        [Display(Description = "待退款")]
        WaitSellerRefund = 2,

        /// <summary>
        /// 卖家拒绝退款申请
        /// </summary>
        [Display(Description = "已拒绝")]
        Rejected = 3,

        /// <summary>
        /// 买家第二次申请退款，等待卖家同意
        /// </summary>
        [Display(Description = "已重申请")]
        Recreated = 4,

        /// <summary>
        /// 买家已经退货，等待卖家确认收货
        /// </summary>
        [Display(Description = "退货中")]
        ReturningGoods = 5,

        /// <summary>
        /// 退款关闭
        /// </summary>
        [Display(Description = "退款关闭")]
        Closed = 6,

        /// <summary>
        /// 退款成功
        /// </summary>
        [Display(Description = "退款成功")]
        Finished = 7,

        /// <summary>
        /// 同意退货
        /// </summary>
        [Display(Description = "同意退货")]
        AgreedReturnGoods = 8,

        /// <summary>
        /// 待退货
        /// </summary>
        [Display(Description = "待退货")]
        WaitBuyerReturnGoods = 9,

        /// <summary>
        /// 退款中
        /// </summary>
        [Display(Description = "退款中")]
        Refunding = 10
    }
}
