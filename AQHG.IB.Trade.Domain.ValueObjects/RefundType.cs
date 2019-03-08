using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace AQHG.IB.Trade.Domain.ValueObjects
{
    public enum RefundType
    {
        /// <summary>
        /// 仅退款
        /// </summary>
        [Display(Description = "仅退款")]
        Refund = 0,

        /// <summary>
        /// 退货退款
        /// </summary>
        [Display(Description = "退货退款")]
        ReturnGoods = 1,

        /// <summary>
        /// 退税
        /// </summary>
        [Display(Description = "退税")]
        TaxRefund = 2,

        /// <summary>
        /// 退运费
        /// </summary>
        [Display(Description = "退运费")]
        RefundFeight = 3
    }
}
