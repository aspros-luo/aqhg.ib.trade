using AQHG.IB.Trade.Domain.ValueObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace AQHG.IB.Trade.Application.DTOs
{
    public class TradeStatisticsDTO
    {
        public int WaitPayCount { get; set; }

        public int WaitSendCount { get; set; }

        public int WaitConfirmCount { get; set; }

        public int TodayCount { get; set; }
        public decimal TodayPayment { get; set; }

        public int RefundCount { get; set; }
        public int RefundingCount { get; set; }
    }
}
