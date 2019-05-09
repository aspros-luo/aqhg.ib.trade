using AQHG.IB.ValueObjects;
using Newtonsoft.Json;

namespace AQHG.IB.Trade.Application.DTOs
{
    public class OrderDTO
    {
        public string OrderId { get; set; }

        public long ItemId { get; set; }

        public long SkuId { get; set; }

        public string Title { get; set; }

        public string PicUrl { get; set; }

        public decimal Price { get; set; }

        public int Num { get; set; }

        public string PropertiesName { get; set; }

        public decimal TaxFee { get; set; }

        public object RefundStatus { get; set; }
        
        [JsonIgnore]
        public OrderRefundStatus OrderRefundStatus { get; set; }

        public string OrderOperate { get; set; }
        
    }
}
