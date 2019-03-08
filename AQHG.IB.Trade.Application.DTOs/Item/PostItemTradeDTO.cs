using AQHG.WL.Domain.ValueObjects;
using AQHG.IB.Trade.Domain.ValueObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace AQHG.IB.Trade.Application.DTOs
{
    public class PostItemTradeDTO
    {
        public long ItemId { get; set; }

        public long SkuId { get; set; }

        public int Num { get; set; }

        public TradeModel TradeModel { get; set; }


        public long InventoryId { get; set; }
    }
}
