using AQHG.IB.Trade.Domain.Purchase;
using AQHG.IB.Trade.Repository.Interfaces;
using AQHG.Infrastructure.Interfaces.Core;
using AQHG.Infrastructure.Repository.Core;
using System.Linq;

namespace AQHG.IB.Trade.Repository
{
    public class PurchaseRepository : BaseRepository<Purchase>, IPurchaseRepository
    {
        public PurchaseRepository(IDbContext dbContext) : base(dbContext)
        {

        }

        public IQueryable<Purchase> GetPurchase(long purchaseId)
        {
            return _entities.Where(p => p.PurchaseId == purchaseId);
        }

        public IQueryable<Purchase> GetPurchaseBySellerId(long sellerId)
        {
            return _entities.Where(p => p.SellerId == sellerId);
        }
    }
}
