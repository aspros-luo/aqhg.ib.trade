using AQHG.IB.Trade.Domain;
using AQHG.IB.Trade.Repository.Interfaces;
using AQHG.Infrastructure.Interfaces.Core;
using AQHG.Infrastructure.Repository.Core;
using System.Collections.Generic;
using System.Linq;

namespace AQHG.IB.Trade.Repository
{
    public class CartRepository : BaseRepository<Cart>, ICartRepository
    {
        public CartRepository(IDbContext dbContext) : base(dbContext) { }

        public IQueryable<Cart> Get(long id)
        {
            return _entities.Where(x => x.Id == id);
        }

        public IQueryable<Cart> Get(long buyerId, long id)
        {
            return _entities.Where(x => x.BuyerId == buyerId && x.Id == id);
        }

        public IQueryable<Cart> Get(long buyerId, List<long> ids)
        {
            return _entities.Where(x => x.BuyerId == buyerId && ids.Contains(x.Id));
        }

        public IQueryable<Cart> GetByBuyerId(long buyerId)
        {
            return _entities.Where(x => x.BuyerId == buyerId);
        }

        public IQueryable<Cart> GetByBuyerId(long buyerId, long shopId)
        {
            return _entities.Where(x => x.BuyerId == buyerId && x.ShopId == shopId);
        }

        public IQueryable<Cart> Get(long buyerId, long itemId, long skuId, long shopId)
        {
            return _entities.Where(x => x.BuyerId == buyerId && x.ItemId == itemId && x.SkuId == skuId && x.ShopId == shopId);
        }

        public IQueryable<Cart> GetBySkuId(long buyerId, long skuId)
        {
            return _entities.Where(x => x.BuyerId == buyerId && x.SkuId == skuId);
        }

        public IQueryable<Cart> GetBySkuId(long buyerId, long skuId, long shopId)
        {
            return _entities.Where(x => x.BuyerId == buyerId && x.SkuId == skuId && x.ShopId==shopId);
        }

        public IQueryable<Cart> GetBySkuIds(long buyerId, List<long> skuIds, long shopId)
        {
            return _entities.Where(x => x.BuyerId == buyerId && skuIds.Contains(x.SkuId) && x.ShopId==shopId);
        }

        public IQueryable<Cart> GetBySkuIds(long buyerId, List<long> skuIds)
        {
            return _entities.Where(x => x.BuyerId == buyerId && skuIds.Contains(x.SkuId));
        }
    }
}
