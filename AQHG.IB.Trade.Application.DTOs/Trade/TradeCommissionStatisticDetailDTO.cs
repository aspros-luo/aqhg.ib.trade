using System;
using System.Collections.Generic;

namespace AQHG.IB.Trade.Application.DTOs.Trade
{
    public class TradeCommissionStatisticDetailDTO
    {
        public List<TradeInfoDTO> TradeInfos { get; set; }
        public List<TradeMonthStatisticDTO> TradeMonthStatistics { get; set; }
    }

    public class TradeInfoDTO
    {
        public DateTime Created { get; set; }
        public string Nick { get; set; }
        public string Avatar { get; set; }
        public decimal TotalFee { get; set; }
        public decimal Commission { get; set; }
    }

    public class TradeMonthStatisticDTO
    {
        public long UserId { get; set; }
        public DateTime Created { get; set; }
        public decimal SaleAmount { get; set; }
        public int SaleOrderCount { get; set; }
        public int UserPayedCount { get; set; }
        public decimal TotalCommission { get; set; }
    }
}
