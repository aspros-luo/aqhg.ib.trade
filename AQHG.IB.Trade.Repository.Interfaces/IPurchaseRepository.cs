using AQHG.Framework.Domain.Core;
using AQHG.IB.Trade.Domain.Purchase;
using System.Linq;

namespace AQHG.IB.Trade.Repository.Interfaces
{
    public interface IPurchaseRepository : IRepository<Purchase>
    {
        IQueryable<Purchase> GetPurchase(long purchaseId);

        IQueryable<Purchase> GetPurchaseBySellerId(long sellerId);
    }
}
