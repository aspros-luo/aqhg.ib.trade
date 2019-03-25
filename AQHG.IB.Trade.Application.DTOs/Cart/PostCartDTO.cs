namespace AQHG.IB.Trade.Application.DTOs
{
    public class PostCartDTO
    {
        public long ItemId { get; set; }

        public long SkuId { get; set; }

        public int Num { get; set; }

        public decimal Price { get; set; }

		public string ItemTittle { get; set; }

        public long ShopId { get; set; } = 0;
    }
}
