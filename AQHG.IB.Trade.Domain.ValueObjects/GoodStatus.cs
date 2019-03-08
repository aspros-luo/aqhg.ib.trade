using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace AQHG.IB.Trade.Domain.ValueObjects
{
    public enum GoodStatus
    {
        /// <summary>
        /// 买家未收到货
        /// </summary>
        [Display(Description = "用户未收到货")]
        Unreceived = 0,

        /// <summary>
        /// 买家已收到货
        /// </summary>
        [Display(Description = "用户已收到货")]
        Received = 1,

        /// <summary>
        /// 买家已退货
        /// </summary>
        [Display(Description = "已退货")]
        ReturnGoods = 2
    }
}
