using AQHG.WL.Domain.ValueObjects;
using AQHG.IB.Trade.Domain.ValueObjects;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace AQHG.IB.Trade.Application.DTOs
{
    public class CartItemDTO
    {
        public long CartId { get; set; }

        public long ItemId { get; set; }

        public long SkuId { get; set; }

        public string OuterSkuId { get; set; }

        public string ProductNo { get; set; }

        public long BrandId { get; set; }

        public string Title { get; set; }

        public int Num { get; set; }

        public int Quantity { get; set; }

        public decimal Price { get; set; }

        public string PropertiesName { get; set; }

        public string PicUrl { get; set; }

        public decimal TotalFee { get { return Price * Num; } }

        public decimal TaxFee { get { return Math.Truncate((TotalFee * (TaxRate / 10000m)) * 100) / 100; } }

        public int TaxRate { get; set; }

        public long ShopId { get; set; }

        public long SellerId { get; set; }

        public string SellerNick { get; set; }

        [JsonIgnore]
        public ApproveStatus ApproveStatus { get; set; }

        public object TradeModel { get; set; }

        public string CartStatus { get; set; }
    }
}
