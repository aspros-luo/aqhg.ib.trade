using AQHG.IB.Trade.Domain.ValueObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace AQHG.IB.Trade.Application.DTOs
{
    public class PayTradeDTO
    {
        public string TradeIds { get; set; }

        public string Title { get; set; }

        public decimal TotalAmount { get; set; }
    }
}
