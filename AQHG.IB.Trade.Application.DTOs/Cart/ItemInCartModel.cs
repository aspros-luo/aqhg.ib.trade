using AQHG.WL.Domain.ValueObjects;
using Newtonsoft.Json;
using System;
using System.ComponentModel.DataAnnotations;

namespace AQHG.IB.Trade.Application.DTOs.Cart
{
    public class ItemInCartModel
    {
        public long CartId { get; set; }

        public long ItemId { get; set; }

        public long SkuId { get; set; }

        public string OuterSkuId { get; set; }

        public string ProductNo { get; set; }

        public string Title { get; set; }

        public int Num { get; set; }

        public int Quantity { get; set; }

        public decimal Price { get; set; }

        public decimal CartPrice { get; set; }

        public string PropertiesName { get; set; }

        public string PicUrl { get; set; }

        public decimal TotalFee => Price * Num;

        public decimal TaxFee => Math.Truncate((TotalFee * (TaxRate / 10000m)) * 100) / 100;

        public int TaxRate { get; set; }

        public long SellerId { get; set; }

        public string SellerNick { get; set; }

        public decimal CashCommission { get; set; }
        [JsonIgnore]
        public ApproveStatus ApproveStatus { get; set; }
        public object TradeModel { get; set; }
        public Code ItemCode { get; set; }
        public string ItemCodeMsg { get; set; }
        public string Operate { get; set; }
    }

    public enum Code
    {
        [Display(Description = "在售")]
        Sale = 0,
        [Display(Description = "商品已下架")]
        OutSale = 1,
        [Display(Description = "商品无库存")]
        NoInventory = 2,
        [Display(Description = "商品库存不足")]
        InventoryLess =3,
        [Display(Description = "商品已删除")]
        NoItem = 4,
        [Display(Description = "商品已降价")]
        PriceChange = 5,
        [Display(Description = "商品SKU无库存")]
        SkuNoInventory = 6,
    }
}
