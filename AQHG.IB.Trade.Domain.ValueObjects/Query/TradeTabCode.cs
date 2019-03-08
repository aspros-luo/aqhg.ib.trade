using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace AQHG.IB.Trade.Domain.ValueObjects
{
    public enum TradeTabCode
    {
        /// <summary>
        /// 全部
        /// </summary>
        all = 0,

        /// <summary>
        /// 待付款
        /// </summary>
        wait_pay = 1,

        /// <summary>
        /// 待发货
        /// </summary>
        wait_consign = 2,

        /// <summary>
        /// 待收货
        /// </summary>
        wait_sign = 3,

        /// <summary>
        /// 交易成功
        /// </summary>
        trade_successed = 4,

        /// <summary>
        /// 交易失败
        /// </summary>
        trade_failed = 5
    }
}
