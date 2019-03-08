using AQHG.IB.Trade.Domain.ValueObjects;
using System;

namespace AQHG.IB.Trade.Application.DTOs.Commission
{
    public class CommissionTradeDetail
    {
        public long TradeId { get; set; }
        public long OrderId { get; set; }
        public decimal Sales { get; set; }
        public object CommissionType { get; set; }
        public decimal Commission { get; set; }
        public object CommissionStatus { get; set; }
        public DateTime Created { get; set; }
    }
}
