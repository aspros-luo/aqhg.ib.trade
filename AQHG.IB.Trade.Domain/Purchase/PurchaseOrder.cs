using System;
using AQHG.Framework.Domain.Core;

namespace AQHG.IB.Trade.Domain.Purchase
{
    public class PurchaseOrder : IEntity
    {
        public PurchaseOrder() { }

        public PurchaseOrder(long purchaseId, long catId, long brandId, string brandName, long itemId, long skuId, string outSkuId
            , int num, decimal price, decimal totalFee, string picUrl, int taxRate, decimal postFee, string title, string skuProperties)
        {
            PurchaseId = purchaseId;
            CatId = catId;
            BrandId = brandId;
            BrandName = brandName;
            ItemId = itemId;
            SkuId = skuId;
            OutSkuId = outSkuId;
            Num = num;
            Price = price;
            TotalFee = totalFee;
            PicUrl = picUrl;
            TaxRate = taxRate;
            PostFee = postFee;
            Title = title;
            SkuProperties = skuProperties;
        }

        #region Properties

        public long Id => PurchaseOrderId;

        public long PurchaseOrderId { get; set; }

        public long PurchaseId { get; protected set; }

        public long CatId { get; protected set; }

        public long BrandId { get; protected set; }

        public string BrandName { get; protected set; }

        public long ItemId { get; protected set; }

        public long SkuId { get; protected set; }

        public string OutSkuId { get; protected set; }

        public int Num { get; protected set; }

        public decimal Price { get; protected set; }

        public decimal TotalFee { get; protected set; }

        public string PicUrl { get; protected set; }

        public int TaxRate { get; protected set; }

        public decimal PostFee { get; protected set; }

        public string Title { get; protected set; }

        public string SkuProperties { get; protected set; }

        public DateTime GmtCreated { get; protected set; } = DateTime.Now;

        public DateTime GmtModified { get; protected set; } = DateTime.Now;

        public virtual  Purchase Purchase { get; set; }

        #endregion

    }
}
