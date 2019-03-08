using AQHG.Framework.Domain.Core;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AQHG.WL.Domain.ValueObjects;
using AQHG.IB.Trade.Application.DTOs.Commission;
using AQHG.IB.Trade.Domain.ValueObjects;
using Newtonsoft.Json;

namespace AQHG.IB.Trade.Domain
{
    /// <summary>
    /// order_amounts
    /// </summary>
    public class OrderAmount : IEntity
    {
        public OrderAmount()
        { }

        #region Properties

        public long Id
        {
            get { return OrderAmountId; }
        }

        /// <summary>
        /// 子订单账务ID
        /// </summary>
        public long OrderAmountId { get; protected set; }

        /// <summary>
        /// 交易账务ID
        /// </summary>
        public long TradeAmountId { get; protected set; }

        /// <summary>
        /// 交易主订单编号
        /// </summary>
        public long TradeId { get; protected set; }

        /// <summary>
        /// 子交易订单编号
        /// </summary>
        public long OrderId { get; protected set; }

        /// <summary>
        /// 商品标题
        /// </summary>
        public string Title { get; protected set; }

        /// <summary>
        /// SKU的值。
        /// </summary>
        public string PropertiesName { get; protected set; }

        /// <summary>
        /// 子交易订单中购买商品的数量
        /// </summary>
        public int Num { get; protected set; }

        /// <summary>
        /// 商品价格。精确到2位小数;单位:元。
        /// </summary>
        public decimal Price { get; protected set; }

        /// <summary>
        /// 子订单的系统优惠金额。精确到2位小数;单位:元。
        /// </summary>
        public decimal DiscountFee { get; protected set; }

        /// <summary>
        /// 卖家手工调整的子订单的优惠金额.格式为:1.01;单位:元;精确到小数点后两位.
        /// </summary>
        public decimal AdjustFee { get; protected set; }

        /// <summary>
        /// 子订单对应的商品数字id
        /// </summary>
        public long ItemId { get; protected set; }

        /// <summary>
        /// 子订单对应的商品的sku_id
        /// </summary>
        public long SkuId { get; protected set; }

        /// <summary>
        /// 子订单实付金额。精确到2位小数，单位:元。如:200.07，表示:200元7分。
        ///计算公式如下：payment = price* num + adjust_fee - discount_fee + post_fee
        ///(邮费，单笔子订单时子订单实付金额包含邮费，多笔子订单时不包含邮费)；
        ///对于退款成功的子订单，由于主订单的优惠分摊金额，会造成该字段可能不为0.00元。
        ///建议使用退款前的实付金额减去退款单中的实际退款金额计算。
        /// </summary>
        public decimal Payment { get; protected set; }

        /// <summary>
        /// 分摊之后的实付金额
        /// </summary>
        public decimal DivideOrderFee { get; protected set; }

        /// <summary>
        /// 优惠分摊
        /// </summary>
        public decimal PartMjzDiscount { get; protected set; }

        /// <summary>
        /// 税费
        /// </summary>
        public decimal TaxFee { get; protected set; }
        /// <summary>
        /// 佣金详情
        /// </summary>
        public string TotalCommissionDetail { get; private set; } = string.Empty;
        /// <summary>
        /// 资金状态
        /// </summary>
        public CommissionStatus CommissionStatus { get; set; } =CommissionStatus.Balanced;

        public virtual TradeAmount TradeAmount { get; protected set; }

        public void SumTotalCommission(string orderCommissionDetail)
        {
            var orderCommissionDetails = JsonConvert.DeserializeObject<List<CommissionDetail>>(orderCommissionDetail);
//            foreach (var commissionDetail in orderCommissionDetails)
//            {
//                commissionDetail.Status = 1;
//            }
            var totalCommissionDetail= new TotalCommissionDetail
            {
                CommissionDetails = orderCommissionDetails,
                TotalCommission = orderCommissionDetails.Sum(a => a.Commission)
            };
            TotalCommissionDetail = JsonConvert.SerializeObject(totalCommissionDetail);
        }

        public void ConformAmount()
        {
            CommissionStatus = CommissionStatus.Fund;
        }
        #endregion
    }
}
