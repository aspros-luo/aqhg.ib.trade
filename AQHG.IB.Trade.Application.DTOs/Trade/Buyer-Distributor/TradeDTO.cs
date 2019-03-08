using System;
using System.Collections.Generic;
using AQHG.WL.Domain.ValueObjects;
using Newtonsoft.Json;
using AQHG.IB.Trade.Domain.ValueObjects;

namespace AQHG.IB.Trade.Application.DTOs
{
    public class TradeDTO
    {
        public long TradeId { get; set; }

        public long Num { get; set; }

        public decimal PostFee { get; set; }

        public long SellerId { get; set; }

        public string SellerNick { get; set; }

        public string Status { get; set; }

        public decimal TotalFee { get; set; }

        public decimal Payment { get; set; }

        public decimal ReceivedPayment { get; set; }

        public object TradeModel { get; set; }

        public DateTime Created { get; set; }

        public string TradeOperate { get; set; }

        public long DistributorId { get; set; }

        public bool IsBought { get; set; } = true;
        public bool OwnDelivery { get; set; } = false;
        public string Memo { get; set; }

        /// <summary>
        /// 是否首单
        /// </summary>
        public bool IsFirstOrder { get; set; } = false;

        /// <summary>
        /// 首单立减金额
        /// </summary>
        public decimal AllFirstOrderCommission { get; set; } = 0;

        //[JsonIgnore]
        public long BuyerId { get; set; }

        [JsonIgnore]
        public TradeStatus TradeStatus { get; set; }

        public List<OrderDTO> Orders { get; set; }
    }
}
