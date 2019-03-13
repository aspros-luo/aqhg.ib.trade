using AQHG.Framework.Domain.Core;
using AQHG.IB.Trade.Domain;
using System.Collections.Generic;
using System.Linq;

namespace AQHG.IB.Trade.Repository.Interfaces
{
    public interface ICartRepository : IRepository<Cart>
    {
        IQueryable<Cart> Get(long id);

        IQueryable<Cart> Get(long buyerId, long id);

        IQueryable<Cart> Get(long buyerId, List<long> ids);

        IQueryable<Cart> Get(long buyerId, long itemId, long skuId, long shopId);

        IQueryable<Cart> GetByBuyerId(long buyerId);

        IQueryable<Cart> GetByBuyerId(long buyerId,long shopId);

        IQueryable<Cart> GetBySkuId(long buyerId, long skuId);

        IQueryable<Cart> GetBySkuId(long buyerId, long skuId,long shopId);

        IQueryable<Cart> GetBySkuIds(long buyerId, List<long> skuIds);

        IQueryable<Cart> GetBySkuIds(long buyerId, List<long> skuIds,long shopId);
    }
}
