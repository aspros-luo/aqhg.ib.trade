using System;
using System.Collections.Generic;

namespace AQHG.IB.Trade.Application.DTOs
{
    public class TradeAdjustedDTO
    {
        public long TradeId { get; set; }

        public decimal AdjustFee { get; set; }

        public string OuterTradeId { get; set; }

        public object Status { get; set; }

        public decimal PostFee { get; set; }

        public decimal TotalFee { get; set; }

        public decimal TaxFee { get; set; }

        public DateTime Modified { get; set; }
    }
}
