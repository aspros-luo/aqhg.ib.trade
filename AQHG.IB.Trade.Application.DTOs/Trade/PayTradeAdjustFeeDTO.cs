using AQHG.IB.Trade.Domain.ValueObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace AQHG.IB.Trade.Application.DTOs
{
    public class PayTradeAdjustFeeDTO
    {
        public long TradeId { get; set; }

        public decimal AdjustFee { get; set; }

        public string PostFee { get; set; }
    }
}
