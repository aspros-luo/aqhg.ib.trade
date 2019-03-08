using AQHG.IB.Trade.Domain.ValueObjects;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace AQHG.IB.Trade.Application.DTOs
{
    public class RefundDeatilDTO
    {
        public long RefundId { get; set; }

        public long TradeId { get; set; }

        public long OrderId { get; set; }

        public long SellerId { get; set; }

        public string SellerNick { get; set; }

        public long BuyerId { get; set; }

        public string BuyerNick { get; set; }

        public object RefundStatus { get; set; }

        public object GoodStatus { get; set; }

        public bool HasReturnGoods { get; set; }

        public decimal RefundFee { get; set; }

        public decimal TotalFee { get; set; }

        public string Reason { get; set; }

        public string Description { get; set; }

        public string PicUrl { get; set; }

        public long ItemId { get; set; }

        public long SkuId { get; set; }

        public string Title { get; set; }

        public string PropertiesName { get; set; }

        public decimal Price { get; set; }

        public int Num { get; set; }

        public int RefundNum { get; set; }

        public DateTime ReturnGoodsTime { get; set; }

        public object ShippingType { get; set; }

        public string CompanyName { get; set; }

        public string ShippingNo { get; set; }

        public string ReturnGoodsAddress { get; set; }

        public DateTime Created { get; set; }

        public DateTime OrderTime { get; set; }

        public int TaxRate { get; set; }

        public decimal TaxFee { get; set; }

        public decimal PostFee { get; set; }

        public object TradeModel { get; set; }

        public decimal Payment { get; set; }

        public string RefundPicUrls { get; set; }

        public string ReturnGoodsZip { get;  set; }

        public string ReturnGoodsPhone { get;  set; }

        public string ReturnGoodsReceiverName { get;  set; }

        public string ShippingPicUrls { get; set; }

        public double SellerTimeoutMs { get; set; }

        public decimal CommissionFee { get; set; }

        public object RefundType { get; set; }

        public long DistributorId { get; set; }

        public bool IsBought { get; set; } = true;

        public string RefundOperate { get; set; }

        public string Remark { get; set; }
    }
}
