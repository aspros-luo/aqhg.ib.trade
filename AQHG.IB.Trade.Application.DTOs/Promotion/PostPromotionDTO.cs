using System;
using System.Collections.Generic;
using System.Text;

namespace AQHG.IB.Trade.Application.DTOs.Promotion
{
    public class PostPromotionDTO
    {
        public string CouponId { get; set; }
        public long ShopId { get; set; }
        public long UserId { get; set; }
        public List<PromotionItem> Items { get; set; }
    }

    public class PromotionItem
    {
        public long ItemId { get; set; }
        public int Num { get; set; }
        public decimal Price { get; set; }
    }
}
