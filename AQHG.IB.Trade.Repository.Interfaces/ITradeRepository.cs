using AQHG.IB.Trade.Domain;
using AQHG.Framework.Domain.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AQHG.IB.Trade.Domain.ValueObjects;
using AQHG.WL.Domain.ValueObjects;

namespace AQHG.IB.Trade.Repository.Interfaces
{
    public interface ITradeRepository : IRepository<Domain.Trade.Trade>
    {
        IQueryable<Domain.Trade.Trade> Get(long id);

        IQueryable<Domain.Trade.Trade> Get(List<long> ids);

        IQueryable<Domain.Trade.Trade> GetByGlobalId(long buyerId, string globalId);

        IQueryable<Domain.Trade.Trade> GetByBuyer(long buyerId);

        IQueryable<Domain.Trade.Trade> GetByBuyer(long buyerId, TradeTabCode tradeTabCode);

        IQueryable<Domain.Trade.Trade> GetByBuyer(long buyerId, long tradeId);
        
        IQueryable<Domain.Trade.Trade> GetBySeller(long sellerId, long tradeId);

        IQueryable<Domain.Trade.Trade> GetBySeller(long sellerId, TradeTabCode tradeTabCode);

        IQueryable<Domain.Trade.Trade> GetByQuery( TradeTabCode tradeTabCode, long tradeId, string title, string outerTradeId, TradeModel? tradeModel,
            DateTime startConsignTime, DateTime endConsignTime, DateTime startEndtime, DateTime endEndtime, int ownDelivery, long sellerId=0);

        IQueryable<Domain.Trade.Trade> GetByOuterTradeId(string outerTradeId);

	}
}
