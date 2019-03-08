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
    public class SplitTradeDTO
    {
        [JsonProperty("outer_trade_id")]
        public string GlobalId { get; set; }

        public decimal PostFee { get; set; } = 0;

        public decimal TaxFee { get; set; }

        public decimal TotalFee { get; set; }

        public decimal Commission { get; set; }

        public decimal PurchaseAmount { get; set; }

        public List<StorageDTO> Storages { get; set; }
    }
}
