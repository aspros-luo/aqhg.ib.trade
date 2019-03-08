using AQHG.IB.Trade.Domain.ValueObjects;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace AQHG.IB.Trade.Application.DTOs
{
    public class PostTradeDTO
    {
        public bool IsFromCart { get; set; }
        public bool OwnDelivery { get; set; } = false;

        //[JsonProperty("outer_trade_id")]
        public string OuterTradeId { get; set; }

        public decimal Commission { get; set; }

        public decimal PurchaseAmount { get; set; }

        public string BalancePassword { get; set; }


        public List<PostStorageDTO> Storages { get; set; }

        public PostTradeShippingAddressDTO TradeShippingAddress { get; set; }
    }
}
