using AQHG.IB.Trade.Domain.ValueObjects;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using AQHG.WL.Domain.ValueObjects;

namespace AQHG.IB.Trade.Application.DTOs
{
    public class TradeDetailDTO
    {
        public long TradeId { get; set; }

        public long SellerId { get; set; }

        public string SellerNick { get; set; }

        public DateTime ConsignTime { get; set; }

        public DateTime EndTime { get; set; }

        public DateTime Created { get; set; }

        public decimal AdjustFee { get; set; }

        public string OrderTimeout { get; set; }

        public string PayNo { get; set; }

        public object PayType { get; set; }

        public decimal ReceivedPayment { get; set; }

        public DateTime PayTime { get; set; }

        public decimal PostFee { get; set; }

        public object Status { get; set; }

        public decimal TotalFee { get; set; }
        public decimal Payment { get; set; }

        public decimal TaxFee { get; set; }

        public object TradeModel { get; set; }

        public string TradeOperate { get; set; }

        public double PayTimeoutMs { get; set; }

        public decimal CashBalanceFee { get; set; }

        public decimal VirtualBalanceFee { get; set; }

        public decimal Commission { get; set; }

        public decimal PurchaseAmount { get; set; }

        public long DistributorId { get; set; }

        public string StoreName { get; set; }

        public string MarkDesc { get; set; }

        public bool IsBought { get; set; } = true;
        public bool OwnDelivery { get; set; } = false;
        /// <summary>
        /// 是否首单
        /// </summary>
        public bool IsFirstOrder { get; set; } = false;

        /// <summary>
        /// 首单立减金额
        /// </summary>
        public decimal AllFirstOrderCommission { get; set; } = 0;
        [JsonIgnore]
        public long BuyerId { get; set; }

        [JsonIgnore]
        public TradeStatus TradeStatus { get; set; }

        public List<OrderDetailDTO> Orders { get; set; }

        public ShippingAddressDTO ShippingAddress { get; set; }
        public string Memo { get; set; }
    }
}
