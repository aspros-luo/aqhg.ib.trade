using System.Threading.Tasks;

namespace AQHG.IB.Trade.ServiceAgent
{
    public interface ILogisticsService
    {
        Task AddTrace();

//        Task<TraceDTO> GetTrace(long tradeId);
    }
}
