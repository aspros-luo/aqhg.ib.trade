using AQHG.Infrastructure.Interfaces.Core;
using AQHG.Infrastructure.Repository.Core;
using AQHG.IB.Trade.Domain;
using AQHG.IB.Trade.Repository.Interfaces;
using System.Collections.Generic;
using System.Linq;

namespace AQHG.IB.Trade.Repository
{
    public class TradeAmountRepository:BaseRepository<TradeAmount>, ITradeAmountRepository
    {
        public TradeAmountRepository(IDbContext dbContext) : base(dbContext)
        {
        }

        public IQueryable<TradeAmount> GetTradeAmounts(List<long> tradeIds)
        {
            return _entities.Where(a => tradeIds.Contains(a.TradeId));
        }

        public IQueryable<TradeAmount> GetTradeAmount(long tradeId)
        {
            return _entities.Where(a => a.TradeId== tradeId);
        }
    }
}
