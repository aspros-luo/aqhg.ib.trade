using AQHG.IB.ValueObjects;

namespace AQHG.IB.Trade.Application.DTOs
{
    public class PostItemTradeDTO
    {
        public long ItemId { get; set; }

        public long SkuId { get; set; }

        public int Num { get; set; }

        public TradeModel TradeModel { get; set; }


        public long InventoryId { get; set; }
    }
}
