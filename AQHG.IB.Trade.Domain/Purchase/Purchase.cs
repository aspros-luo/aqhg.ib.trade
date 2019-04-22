using AQHG.Framework.Domain.Core;
using AQHG.Infrastructure.Interfaces.Core;
using System;
using System.Collections.Generic;
using System.Linq;

namespace AQHG.IB.Trade.Domain.Purchase
{
    public class Purchase : IAggregateRoot, IEvent
    {
        public Purchase() { }

        public Purchase(long purchaseId, long sellerId, string sellerName, decimal purchaseFee, string sellerMemo, string memoPic,
            List<PurchaseOrder> purchaseOrders)
        {
            PurchaseId = purchaseId;
            SellerId = sellerId;
            SellerName = sellerName;
            SellerMemo = sellerMemo;
            MemoPic = memoPic;
            PurchaseFee = purchaseFee;
            TotalFee = purchaseOrders.Sum(p => p.TotalFee);
            PostFee = purchaseOrders.Sum(p => p.PostFee);
            TaxFee = purchaseOrders.Sum(p => p.TaxRate);
            PurchaseOrders = purchaseOrders;
        }


        #region properties

        public long PurchaseId { get; set; }

        public long SellerId { get; protected set; }

        public string SellerName { get; protected set; }

        public string SellerMemo { get; protected set; }

        public decimal PurchaseFee { get; protected set; }

        public decimal TotalFee { get; protected set; }

        public decimal TaxFee { get; protected set; }

        public decimal PostFee { get; protected set; }

        public string MemoPic { get; protected set; }

        public DateTime GmtCreated { get; protected set; } = DateTime.Now;

        public DateTime GmtModified { get; protected set; } = DateTime.Now;

        public virtual List<PurchaseOrder> PurchaseOrders { get; set; }

        #endregion
    }
}
