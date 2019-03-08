using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace AQHG.WL.Trade.Domain.ValueObjects
{
    public enum TradeStatus
    {
        /// <summary>
        /// 无效交易
        /// </summary>
        [Display(Description = "无效交易")]
        Invalid = 0,

        /// <summary>
        /// 待支付
        /// </summary>
        [Display(Description = "待支付")]
        WaitBuyerPay = 1,

        /// <summary>
        /// 待支付确认
        /// </summary>
        [Display(Description = "待支付确认")]
        WaitPayConfirm = 2,

        /// <summary>
        /// 待审报
        /// </summary>
        [Display(Description = "待审报")]
        WaitCustomDeclare = 3,

        /// <summary>
        /// 待发货
        /// </summary>
        [Display(Description = "待发货")]
        WaitSellerSendGoods = 4,

        /// <summary>
        /// 部分发货
        /// </summary>
        [Display(Description = "部分发货")]
        SellerConsignedPart = 5,

        /// <summary>
        /// 待收货
        /// </summary>
        [Display(Description = "待收货")]
        WaitBuyerConfirmGoods = 6,

        /// <summary>
        /// 交易成功
        /// </summary>
        [Display(Description = "交易成功")]
        TradeFinished = 7,

        /// <summary>
        /// 交易自动关闭
        /// </summary>
        [Display(Description = "交易自动关闭")]
        TradeClosedAutomatical = 8,

        /// <summary>
        /// 交易主动关闭
        /// </summary>
        [Display(Description = "交易主动关闭")]
        TradeColsedByUser = 9
    }
}
