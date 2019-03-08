using AQHG.Infrastructure.Interfaces.Core;
using AQHG.Infrastructure.Repository.Core;
using AQHG.IB.Trade.Domain;
using AQHG.IB.Trade.Repository.Interfaces;
using System.Collections.Generic;
using System.Linq;

namespace AQHG.IB.Trade.Repository
{
    public class OrderAmountRepository:BaseRepository<OrderAmount>, IOrderAmountRepository
    {
        public OrderAmountRepository(IDbContext dbContext) : base(dbContext)
        {
        }

        public IQueryable<OrderAmount> GretAmountsByOrderIds(List<long> orderIds)
        {
            return _entities.Where(a => orderIds.Contains(a.OrderId));
        }
    }
}
