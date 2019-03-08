using AQHG.WL.Domain.ValueObjects;

namespace AQHG.IB.Trade.Application.DTOs.BuildTrade
{
    public class BuildTrade
    {
        public long DistributorId { get; set; } = 0;
        public string DistributorName { get; set; }
        public int ShopId { get; set; } = 0;
        public long SellerId { get; set; }
        public string SellerName { get; set; }
        public long ItemId { get; set; }
        public long SkuId { get; set; }
        public int Num { get; set; }
        public string ProductNo { get; set; }
        public string Title { get; set; }
        public decimal Price { get; set; }
        public decimal TaxRate { get; set; }
        public string PropertiesName { get; set; }
        public TradeModel TradeModel { get; set; }
    }
}
