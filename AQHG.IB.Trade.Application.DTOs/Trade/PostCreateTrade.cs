using AQHG.IB.Trade.Application.DTOs.BuildTrade;
using System.Collections.Generic;
using Newtonsoft.Json;

namespace AQHG.IB.Trade.Application.DTOs.Trade
{
    public class PostCreateTrade
    {
        public bool IsFromCart { get; set; }

        public bool OwnDelivery { get; set; } = false;
        /// <summary>
        /// 余额抵扣 2018-08-02
        /// </summary>
        public decimal CashBalanceFee { get; set; }

        public List<SplitTrade> SplitTrades { get; set; }

        public PostTradeShippingAddressDTO TradeShippingAddress { get; set; }
    }

    public class SplitTrade
    {
        public string OuterTradeId { get; set; }
        /// <summary>
        /// 邮费
        /// </summary>
        public decimal PostFee { get; set; } = 0;
        /// <summary>
        /// 税费
        /// </summary>
        public decimal TaxFee { get; set; }
        /// <summary>
        /// 总金额
        /// </summary>
        public decimal TotalFee { get; set; }
        /// <summary>
        /// 返佣
        /// </summary>
        public decimal Commission { get; set; }
       
        public string Memo { get; set; }
        public long DistributorId { get; set; }
        public string DistributorName { get; set; }
        public long SellerId { get; set; }
        public long ShopId { get; set; }
        public string ShopName { get; set; }
        public List<PostItemTradeDTO> Items { get; set; }
    }
}
