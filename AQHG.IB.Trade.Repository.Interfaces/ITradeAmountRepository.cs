using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using AQHG.Framework.Domain.Core;
using AQHG.IB.Trade.Domain;

namespace AQHG.IB.Trade.Repository.Interfaces
{
    public interface ITradeAmountRepository:IRepository<TradeAmount>
    {
        IQueryable<TradeAmount> GetTradeAmounts(List<long> tradeIds );
        IQueryable<TradeAmount> GetTradeAmount(long tradeId);
    }
}
