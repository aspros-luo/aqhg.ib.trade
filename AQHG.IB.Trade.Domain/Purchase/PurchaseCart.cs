using AQHG.Framework.Domain.Core;
using System;

namespace AQHG.IB.Trade.Domain.Purchase
{
    public class PurchaseCart : IAggregateRoot
    {
        public PurchaseCart() { }

        public PurchaseCart(long sellerId, long catId, long brandId, string brandName, long skuId, string picUrl,
            string title, string propName, decimal price, int num)
        {
            SellerId = sellerId;
            CatId = catId;
            BrandId = brandId;
            BrandName = brandName;
            SkuId = skuId;
            PicUrl = picUrl;
            Title = title;
            PropName = propName;
            Price = price;
            Num = num;
        }

        #region Properties

        public long Id { get; set; }

        public long SellerId { get; protected set; }

        public long CatId { get; protected set; }

        public long BrandId { get; protected set; }

        public string BrandName { get; protected set; }

        public long SkuId { get; protected set; }

        public string PicUrl { get; protected set; }

        public string Title { get; protected set; }

        public string PropName { get; protected set; }

        public decimal Price { get; protected set; }

        public int Num { get; protected set; }

        public DateTime GmtCreated { get; protected set; } = DateTime.Now;

        public DateTime GmtModified { get; protected set; } = DateTime.Now;

        #endregion

        #region

        public void AddOrUpdateNum(int num)
        {
            Num += num;
            GmtModified = DateTime.Now;
        }

        #endregion
    }
}
