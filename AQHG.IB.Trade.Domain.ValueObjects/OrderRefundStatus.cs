using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace AQHG.WL.Trade.Domain.ValueObjects
{
    public enum OrderRefundStatus
    {
        /// <summary>
        /// 无退款
        /// </summary>
        [Display(Description = "")]
        NoRefund = 0,

        /// <summary>
        /// 退款中
        /// </summary>
        [Display(Description = "退款中")]
        Refunding = 1,

        /// <summary>
        /// 退款成功
        /// </summary>
        [Display(Description = "退款成功")]
        RefundSuccessed = 2,

        /// 退款关闭
        /// </summary>
        [Display(Description = "退款关闭")]
        RefundClosed = 3,
    }
}
