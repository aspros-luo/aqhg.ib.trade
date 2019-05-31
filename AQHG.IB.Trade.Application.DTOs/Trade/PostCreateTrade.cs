using AQHG.IB.Trade.Application.DTOs.Promotion;
using System.Collections.Generic;

namespace AQHG.IB.Trade.Application.DTOs.Trade
{
    public class PostCreateTrade
    {
        public bool IsFromCart { get; set; }

        public bool OwnDelivery { get; set; } = false;
 
        public List<SplitTrade> SplitTrades { get; set; }

        public PostTradeShippingAddressDTO TradeShippingAddress { get; set; }

//        public PostTradeContactDTO TradeContact { get; set; }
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
        public string Memo { get; set; }
        public long SellerId { get; set; }
        public long ShopId { get; set; }
        public string ShopName { get; set; }
        public List<PostItemTradeDTO> Items { get; set; }
        public List<PostPromotionDTO> Promotions { get; set; }
    }

}
