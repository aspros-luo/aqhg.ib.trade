using System;
using System.Collections.Generic;
using System.Text;
using AQHG.WL.Domain.ValueObjects;

namespace AQHG.IB.Trade.Application.DTOs.Trade
{
    public class TradeOrdersDTO
    {
        public long OrderId { get; set; }
        public long SellerId { get; set; }
        public long ItemId { get; set; }
        public long SkuId { get; set; }
        public string Title { get; set; }
        public int Num { get; set; }
        public decimal Price { get; set; }
        public string PropertiesName { get; set; }
        public string PicUrl { get; set; }
        public object Status { get; set; }
    }
}
