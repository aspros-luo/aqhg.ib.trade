using AQHG.IB.Trade.Domain.ValueObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace AQHG.IB.Trade.Application.DTOs
{
    public class PostCartGenerateBillUrlDTO
    {
        public List<ItemBuyedDTO> Items { get; set; }

        public long SellerId { get; set; }

        public string TradeFrom { get; set; }

        public string TradeModel { get; set; }

        public string TradeType { get; set; }
    }
}
