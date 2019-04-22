using AQHG.Infrastructure.Interfaces.Core;

namespace AQHG.IB.Trade.Domain.Events
{
    public class PurchaseCartCreateEvent : IEvent
    {
        public long SellerId { get; set; }

        public long CatId { get; set; }

        public long BrandId { get; set; }

        public string BrandName { get; set; }

        public long SkuId { get; set; }

        public string PicUrl { get; set; }

        public string Title { get; set; }

        public string PropName { get; set; }

        public decimal Price { get; set; }

        public int Num { get; set; }
    }
}
