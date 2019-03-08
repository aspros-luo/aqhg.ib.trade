using System;
using System.Collections.Generic;
using System.Text;

namespace AQHG.IB.Trade.Application.DTOs.Trade
{
    public class TradeStatisticDTO
    {
        public StatisticData TotalStatistic { get; set; }
        public StatisticData ConformStatistic { get; set; }
        public StatisticData ClosedStatistic { get; set; }
    }

    public class StatisticData
    {
        public int OrderCount { get; set; }
        public decimal SaleAmount { get; set; }
        public decimal Commission { get; set; }
    }

    public class PayStatisticDTO
    {
        public int OrderCount { get; set; }
        public decimal SaleAmount { get; set; }
        public int UserPayCount { get; set; }
    }
}
