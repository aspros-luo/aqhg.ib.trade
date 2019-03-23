using System;
using System.Collections.Generic;
using AQHG.IB.Trade.Application.DTOs.Trade;

namespace AQHG.IB.Trade.Application.DTOs
{
    public class TradeDetailSellerDTO
    {
        public long TradeId { get; set; }

        public int StoreId { get; set; }

        public long SellerId { get; set; }

        public string SellerNick { get; set; }

        public DateTime ConsignTime { get; set; }

        public DateTime EndTime { get; set; }

        public DateTime Created { get; set; }

        public decimal AdjustFee { get; set; }

        public string PayNo { get; set; }

        public object PayType { get; set; }

        public decimal Payment { get; set; }

        public decimal ReceivedPayment { get; set; }

        public DateTime PayTime { get; set; }

        public decimal PostFee { get; set; }

        public object Status { get; set; }

        public decimal TotalFee { get; set; }

        public decimal TaxFee { get; set; }

        public object TradeModel { get; set; }

        public string TradeOperate { get; set; }

        public double PayTimeoutMs { get; set; }

        public double ConsignTimeoutMs { get; set; }

        public double EndTimeoutMs { get; set; }

        public string ShopName { get; set; }

        public string OuterTradeId { get;  set; }
        public bool OwnDelivery { get; set; } = false;
        public List<OrderDetailSellerDTO> Orders { get; set; }

        public ShippingAddressSellerDTO ShippingAddress { get; set; }
        public PostTradeContactDTO Contact { get; set; }
        public string Memo { get; set; }

		public string Remark { get; set; }

//        public TraceDTO Trace { get; set; }
	}
}
