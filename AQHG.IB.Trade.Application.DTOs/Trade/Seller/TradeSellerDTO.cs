using System;
using System.Collections.Generic;
using AQHG.WL.Logistics.DTOs;

namespace AQHG.IB.Trade.Application.DTOs
{
    public class TradeSellerDTO 
    {
        public long TradeId { get; set; }

        public long Num { get; set; }

        public decimal PostFee { get; set; }

        public long SellerId { get; set; }

        public string SellerNick { get; set; }

        public object Status { get; set; }

        public decimal TotalFee { get; set; }

        public decimal Payment { get; set; }

        public decimal AdjustFee { get; set; }

        public decimal TaxFee { get; set; }

        public object TradeModel { get; set; }

        public DateTime Created { get; set; }

        public string TradeOperate { get; set; }

        public string OuterTradeId { get;  set; }

        public List<OrderSellerDTO> Orders { get; set; }

        public string Memo { get; set; }
        /// <summary>
        /// 是否首单
        /// </summary>
        public bool IsFirstOrder { get; set; } = false;

        /// <summary>
        /// 首单立减金额
        /// </summary>
        public decimal AllFirstOrderCommission { get; set; } = 0;
		public string Remark { get; set; }

        public TraceDTO Trace { get; set; }
	}
}
