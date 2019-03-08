namespace AQHG.IB.Trade.Application.DTOs.BuildTrade
{
    public class BuildItem
    {
        public long ItemId { get; set; }

        public long SkuId { get; set; }

        public int Num { get; set; }

        public int ShopId { get; set; }

        public decimal TaxRate { get; set; }

        public decimal PostFee { get; set; }

        public string Title { get; set; }

        public decimal Price { get; set; }

        public string PropertiesName { get; set; }

        public string PicUrl { get; set; }

        public object TradeModel { get; set; }

        public decimal CashCommission { get; set; }
        public bool TaxFreePromise { get; set; }
        public string SellerNick { get; set; }
        public long SellerId { get; set; }
        public string CommissionRate { get; set; } = "{\"0\":0,\"1\":0,\"2\":0,\"3\":0}";
        public decimal ItemFirstOrderCommission { get; set; }
        public bool IsFirstOrder { get; set; }
        public bool IsFenxiao { get; set; }
    }
}
