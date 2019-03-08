using System;
using System.Collections.Generic;
using System.Text;

namespace AQHG.IB.Trade.Application.DTOs.Trade
{
    public class TradeSucceedStatisticDTO
    {
        public List<TradeSucceedStatistic> TradeSucceedStatistic { get; set; }
        public List<TradeMonthStatisticDTO> TradeMonthStatistics { get; set; }
    }

    public class TradeSucceedStatistic
    {
        public long UserId { get; set; }
        public DateTime Created { get; set; }
        public double PayCount { get;  set; } 
        public int SaleOrderCnt { get;  set; } 
        public decimal SaleAmountDetail { get;  set; } 
        public decimal Commission { get; set; }
    }
}
