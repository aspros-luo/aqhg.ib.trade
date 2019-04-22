using System.Collections.Generic;
using AQHG.Framework.Domain.Core;
using AQHG.IB.Trade.Domain.Purchase;
using System.Linq;

namespace AQHG.IB.Trade.Repository.Interfaces
{
    public interface IPurchaseCartRepository : IRepository<PurchaseCart>
    {
        IQueryable<PurchaseCart> GetBySeller(long sellerId);
        IQueryable<PurchaseCart> GetBySellerAndSkuId(long sellerId, long skuId);
        IQueryable<PurchaseCart> SearchPurchaseCarts(List<long> catIds, long sellerId);
    }
}
