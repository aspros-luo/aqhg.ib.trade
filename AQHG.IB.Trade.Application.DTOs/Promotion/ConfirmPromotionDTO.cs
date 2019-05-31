using System;

namespace AQHG.IB.Trade.Application.DTOs.Promotion
{
    public class ConfirmPromotionDTO
    {
        public long UserId { get; set; }
        public long ShopId { get; set; }
        public string CouponId { get; set; }
        public DateTime UsedTime { get; set; }
        public decimal UsedValue { get; set; }
        public long TradeNo { get; set; }
        public string PayNo { get; set; }
    }
}
