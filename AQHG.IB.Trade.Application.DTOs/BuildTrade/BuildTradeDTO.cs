using System;
using System.Collections.Generic;
using System.Text;
using AQHG.WL.Domain.ValueObjects;
using Newtonsoft.Json;

namespace AQHG.IB.Trade.Application.DTOs.BuildTrade
{
    public class BuildTradeDTO
    {
        /// <summary>
        /// 是否首单
        /// </summary>
        public decimal ToatlFirstOrderCommission { get; set; }
        /// <summary>
        /// 邮费
        /// </summary>
        public decimal TotalPostFee { get; set; } = 0;
        /// <summary>
        /// 税费
        /// </summary>
        public decimal TotalTaxFee { get; set; }
        /// <summary>
        /// 总金额
        /// </summary>
        public decimal AllTotalFee { get; set; }
        /// <summary>
        /// 返佣
        /// </summary>
        public decimal Commission { get; set; }
        /// <summary>
        /// 构建交易列表
        /// </summary>
        public List<SplitBuildTrade> BuildTrades { get; set; }
    }

    public class SplitBuildTrade
    {
        [JsonProperty("outer_trade_id")]
        public string GlobalId { get; set; }
        /// <summary>
        /// 邮费
        /// </summary>
        public decimal PostFee { get; set; } = 0;
        /// <summary>
        /// 税费
        /// </summary>
        public decimal TaxFee { get; set; }
        /// <summary>
        /// 总金额
        /// </summary>
        public decimal TotalFee { get; set; }
        /// <summary>
        /// 返佣
        /// </summary>
        public decimal Commission { get; set; }
        /// <summary>
        /// 首单立金额
        /// </summary>
        public decimal FirstOrderCommission { get; set; } = 0;
        public long DistributorId { get; set; }
        public string DistributorName { get; set; }
        public long SellerId { get; set; }
        public string SellerNick { get; set; }
        public long ShopId { get; set; }
        public string ShopName { get; set; }
        public List<BuildItem> Items { get; set; }
    }
}
