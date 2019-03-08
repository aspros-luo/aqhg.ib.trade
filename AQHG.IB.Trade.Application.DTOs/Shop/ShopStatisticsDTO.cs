using System;
using System.Collections.Generic;
using System.Text;

namespace AQHG.IB.Trade.Application.DTOs
{
	public class ShopStatisticsDTO
	{
		public int TotalOrderCnt { get; set; }
		public int SettledOrderCnt { get; set; }
		public int TradingOrderCnt { get; set; }
		public int ClosedOrderCnt { get; set; }
		public decimal TotalSalesCnt { get; set; }
		public decimal SettledSalesCnt { get; set; }
		public decimal TradingSalesCnt { get; set; }
		public decimal ClosedSalesCnt { get; set; }
		public decimal TotalCommissionCnt { get; set; }
		public decimal SettledCommissionCnt { get; set; }
		public decimal TradingCommissionCnt { get; set; }
		public decimal ClosedCommissionCnt { get; set; }
		public decimal PayedAmtCnt { get; set; }
		public int PayedBuyerCnt { get; set; }
		public int PayedOrderCnt { get; set; }
	}
}
