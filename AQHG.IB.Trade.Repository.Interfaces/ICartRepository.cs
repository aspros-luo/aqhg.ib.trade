using AQHG.IB.Trade.Domain;
using AQHG.Framework.Domain.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AQHG.IB.Trade.Repository.Interfaces
{
    public interface ICartRepository : IRepository<Cart>
    {
        IQueryable<Cart> Get(long Id);

        IQueryable<Cart> Get(long buyerId, long id);

        IQueryable<Cart> Get(long buyerId, List<long> ids);

        IQueryable<Cart> GetByBuyerId(long buyerId);

        IQueryable<Cart> Get(long buyerId, long itemId, long skuId);

        IQueryable<Cart> GetBySkuIds(long buyerId, List<long> skuIds);

        IQueryable<Cart> GetBySkuId(long buyerId, long skuId);
    }
}
