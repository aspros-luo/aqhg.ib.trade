using System.Collections.Generic;
using System.Threading.Tasks;

namespace AQHG.IB.Trade.ServiceAgent.Interfaces
{
    public interface ITradeRateService
    {
        Task<string> GetTradeRateByTradeId(long tradeId, long userId);

        Task RateTradeWithTimeOut(object data);
    }
}
