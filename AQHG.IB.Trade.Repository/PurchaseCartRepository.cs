using System.Collections.Generic;
using AQHG.IB.Trade.Domain.Purchase;
using AQHG.IB.Trade.Repository.Interfaces;
using AQHG.Infrastructure.Interfaces.Core;
using AQHG.Infrastructure.Repository.Core;
using System.Linq;

namespace AQHG.IB.Trade.Repository
{
    public class PurchaseCartRepository : BaseRepository<PurchaseCart>, IPurchaseCartRepository
    {
        public PurchaseCartRepository(IDbContext dbContext) : base(dbContext)
        {
        }

        public IQueryable<PurchaseCart> GetBySeller(long sellerId)
        {
            return _entities.Where(p => p.SellerId == sellerId);
        }

        public IQueryable<PurchaseCart> GetBySellerAndSkuId(long sellerId, long skuId)
        {
            return _entities.Where(p => p.SellerId == sellerId && p.SkuId == skuId);
        }

        public IQueryable<PurchaseCart> SearchPurchaseCarts(List<long> catIds, long sellerId)
        {
            return _entities.Where(c => (catIds.Count <= 0 || catIds.Contains(c.CatId)) && c.SellerId == sellerId);
        }
    }
}
