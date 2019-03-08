using System;
using AQHG.WL.Domain.ValueObjects;

namespace AQHG.IB.Trade.Application.DTOs.Trade
{
    public class TradeSaleDTO
    {
        public long UserId { get; set; }
        public string Nick { get; set; }
        public string Avatar { get; set; }
        public UserType UserType { get; set; }
        public decimal SaleAmount { get; set; }
        public DateTime Created { get; set; }
    }
}
