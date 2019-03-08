using AQHG.IB.Trade.Domain.ValueObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace AQHG.IB.Trade.Application.DTOs
{
    public class PostItemGenerateBillUrlDTO
    {
        public long ItemId { get; set; }

        public long SkuId { get; set; }

        public long SellerId { get; set; }

        public int Num { get; set; }

        public decimal Price { get; set; }

        public string TradeFrom { get; set; }

        public string TradeModel { get; set; }

        public string TradeType { get; set; }
    }
}
