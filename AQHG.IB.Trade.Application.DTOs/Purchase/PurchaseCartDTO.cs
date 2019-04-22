namespace AQHG.IB.Trade.Application.DTOs.Purchase
{
    public class PurchaseCartDTO
    {
        public long SkuId { get; set; }
        public long CatId { get; set; }
        public long BrandId { get; set; }
        public string BrandName { get; set; }
        public string PicUrl { get; set; }
        public int Num { get; set; }
        public decimal Price { get; set; }
        public string Title { get; set; }
        public string PropName { get; set; }
    }
}
