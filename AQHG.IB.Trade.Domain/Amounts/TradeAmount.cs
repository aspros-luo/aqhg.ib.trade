using AQHG.Framework.Domain.Core;
using AQHG.Infrastructure.Interfaces.Core;
using AQHG.IB.Trade.Application.DTOs.Commission;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using AQHG.WL.Domain.ValueObjects;
using AQHG.IB.Trade.Domain.ValueObjects;

namespace AQHG.IB.Trade.Domain
{
    /// <summary>
    /// trade_amounts
    /// </summary>
    public class TradeAmount : IAggregateRoot, IEvent
    {
        public TradeAmount()
        { }

        #region Properties

        public long Id
        {
            get { return TradeAmountId; }
        }

        /// <summary>
        /// 交易账务ID
        /// </summary>
        public long TradeAmountId { get; protected set; }

        /// <summary>
        /// 交易主订单编号
        /// </summary>
        public long TradeId { get; protected set; }

        /// <summary>
        /// 支付账号
        /// </summary>
        public string OuterTradeId { get; protected set; }

        /// <summary>
        /// 创建时间
        /// </summary>
        public DateTime GmtCreated { get; protected set; } = DateTime.Now;

        /// <summary>
        /// 最后修改时间
        /// </summary>
        public DateTime GmtModified { get; protected set; } = DateTime.Now;

        /// <summary>
        /// 付款时间。格式:yyyy-MM-dd HH:mm:ss
        /// </summary>
        public Nullable<DateTime> PayTime { get; protected set; }

        /// <summary>
        /// 交易成功时间(更新交易状态为成功的同时更新)/确认收货时间。格式:yyyy-MM-dd HH:mm:ss
        /// </summary>
        public Nullable<DateTime> EndTime { get; protected set; }

        /// <summary>
        /// 主订单的商品金额（各子订单中商品price * num的和，不包括任何优惠信息）。精确到2位小数;单位:元。
        /// </summary>
        public decimal TotalFee { get; protected set; }

        /// <summary>
        /// 邮费。精确到2位小数;单位:元。如:200.07，表示:200元7分。目前只提供整笔交易的邮费，暂不提供各子订单的邮费
        /// </summary>
        public decimal PostFee { get; protected set; }

        /// <summary>
        /// 税费
        /// </summary>
        public decimal TaxFee { get; protected set; }

        /// <summary>
        /// 主订单实付金额。精确到2位小数;单位:元。如:200.07，表示:200元7分，
        /// 计算公式如下：如果主订单只有一笔子订单 payment = 子订单的实付金额 + 货到付款服务费(如果是货到付款订单) - 主订单的系统级优惠；
        /// 如果主订单有多笔子订单 payment = 各子订单的实付金额之和 + 货到付款服务费(如果是货到付款订单) + 邮费 - 主订单的系统级优惠
        /// </summary>
        public decimal Payment { get; protected set; }

        /// <summary>
        /// 交易佣金。精确到2位小数;单位:元。
        /// </summary>
        public decimal CommissionFee { get; protected set; }
        /// <summary>
        /// 佣金详情
        /// </summary>
        public string TotalCommissionDetail { get; private set; }=string.Empty;
        /// <summary>
        /// 资金状态
        /// </summary>
        public CommissionStatus CommissionStatus { get; set; } = CommissionStatus.Balanced;
        public virtual List<OrderAmount> OrderAmounts { get; set; }

        public void SumTotalCommission(string tradeCommissionDetail)
        {
            var tradeCommissionDetails = JsonConvert.DeserializeObject<List<CommissionDetail>>(tradeCommissionDetail);
//            foreach (var commissionDetail in tradeCommissionDetails)
//            {
//                commissionDetail.Status = 1;
//            }
            var totalCommissionDetail = new TotalCommissionDetail
            {
                CommissionDetails = tradeCommissionDetails,
                TotalCommission = tradeCommissionDetails.Sum(a => a.Commission)
            };
            TotalCommissionDetail = JsonConvert.SerializeObject(totalCommissionDetail);
        }

        public void ConformAmount()
        {
            CommissionStatus=CommissionStatus.Fund;
            OrderAmounts.ForEach(o=>o.ConformAmount());
        }

        #endregion
    }
}
