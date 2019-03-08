using System.Threading.Tasks;
using AQHG.WL.Logistics.DTOs;

namespace AQHG.IB.Trade.ServiceAgent
{
    public interface ILogisticsService
    {
        Task AddTrace();

        Task<TraceDTO> GetTrace(long tradeId);
    }
}
