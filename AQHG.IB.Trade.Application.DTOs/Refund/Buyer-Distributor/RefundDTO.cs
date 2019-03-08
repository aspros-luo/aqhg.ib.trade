using AQHG.IB.Trade.Domain.ValueObjects;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace AQHG.IB.Trade.Application.DTOs
{
    public class RefundDTO
    {
        public long RefundId { get; set; }

        public object RefundStatus { get; set; }

        public object RefundType { get; set; }

        public object TradeModel { get; set; }

        public long ItemId { get; set; }

        public string Title { get; set; }

        public string PropertiesName { get; set; }

        public decimal Price { get; set; }

        public string PicUrl { get; set; }

        public decimal RefundFee { get; set; }

        public int RefundNum { get; set; }

        public DateTime Created { get; set; }

        [JsonIgnore]
        public long BuyerId { get; set; }

        public decimal CommissionFee { get; set; }

        public long DistributorId { get; set; }

        public bool IsBought { get; set; } = true;
    }
}
