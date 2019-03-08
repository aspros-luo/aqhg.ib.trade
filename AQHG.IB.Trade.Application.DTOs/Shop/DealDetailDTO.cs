using System;
using System.Collections.Generic;
using System.Text;

namespace AQHG.IB.Trade.Application.DTOs
{
	public class DealDetailDTO
	{
		public long TradeId { get; set; }
		public decimal TotalFee { get; set; }
		public decimal Commission { get; set; }
		public DateTime PayTime { get; set; }
		public long BuyerId { get; set; }
		public string BuyerNick { get; set; }
		public long ShopId { get; set; }
		public long SellerId { get; set; }
	}
}
