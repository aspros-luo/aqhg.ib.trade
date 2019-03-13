using AQHG.IB.ValueObjects;

namespace AQHG.IB.Trade.Application.DTOs
{
    public class PostItemTradeWithSplitDTO
    {
        public long ItemId { get; set; }

        public long SkuId { get; set; }

        public int Num { get; set; }

        public int ShopId { get; set; }

        public string OuterSkuId { get; set; }

        public string ProductNo { get; set; }

        public string Title { get; set; }

        public decimal Price { get; set; }

        public decimal TaxRate { get; set; }

        public string PropertiesName { get; set; }

        public string PicUrl { get; set; }

        public TradeModel TradeModel { get; set; }
    }
}
