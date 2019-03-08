using AQHG.IB.Trade.Domain.ValueObjects;
using Newtonsoft.Json;
using System;
using AQHG.WL.Domain.ValueObjects;

namespace AQHG.IB.Trade.Application.DTOs
{
    public class OrderDTO
    {
        public long OrderId { get; set; }

        public long ItemId { get; set; }

        public long SkuId { get; set; }

        public string Title { get; set; }

        public string PicUrl { get; set; }

        public decimal Price { get; set; }

        public int Num { get; set; }

        public string PropertiesName { get; set; }

        public decimal TaxFee { get; set; }

        public object RefundStatus { get; set; }

        /// <summary>
        /// 是否首单
        /// </summary>
        public bool IsFirstOrder { get; set; } = false;

        /// <summary>
        /// 首单立减金额
        /// </summary>
        public decimal AllFirstOrderCommission { get; set; } = 0;

        [JsonIgnore]
        public OrderRefundStatus OrderRefundStatus { get; set; }

        public string OrderOperate { get; set; }

        public decimal CommissionFee { get; set; }
    }
}
