using AQHG.Infrastructure.Flurl.Http;
using System.Threading.Tasks;
using AQHG.WL.Logistics.DTOs;

namespace AQHG.IB.Trade.ServiceAgent
{
    public class LogisticsService : ILogisticsService
    {
        private readonly string _serverUrl = "http://127.0.0.1:9999/logistics/v1";
        private static readonly IFlurlClient _flurlClient;

        static LogisticsService()
        {
            _flurlClient = new FlurlClient();
        }

        public async Task AddTrace()
        {
            await $"{_serverUrl}/logistics.inside.trace.add".WithClient(_flurlClient).GetAsync();
        }

        public async Task<TraceDTO> GetTrace(long tradeId)
        {
            return await $"{_serverUrl}/logistics.inside.trace.get?tradeid={tradeId}".WithClient(_flurlClient).GetJsonAsync<TraceDTO>();
        }
    }
}
