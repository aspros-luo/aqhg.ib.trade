using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace AQHG.IB.Trade.Domain.ValueObjects
{
    public enum RefundMessageType
    {
        /// <summary>
        /// 普通留言
        /// </summary>
        [Display(Description = "普通留言")]
        Normal = 0,

        /// <summary>
        /// 退款凭证
        /// </summary>
        [Display(Description = "退款凭证")]
        Certificate = 1,

        /// <summary>
        /// 退货
        /// </summary>
        [Display(Description = "卖家留退货地址时留言")]
        ReturnGoodsApproved = 2
    }
}
