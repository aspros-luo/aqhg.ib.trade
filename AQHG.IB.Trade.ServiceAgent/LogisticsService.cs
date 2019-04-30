using AQHG.Infrastructure.Flurl.Http;
using System.Threading.Tasks;
using AQHG.IB.MessageModels.Logistics;
using AQHG.Infrastructure.Common.Core;

namespace AQHG.IB.Trade.ServiceAgent
{
    public class LogisticsService : ILogisticsService
    {
        private readonly string _serverUrl = "http://127.0.0.1:19999/logistics/v1";
        private static readonly IFlurlClient _flurlClient;

        static LogisticsService()
        {
            _flurlClient = new FlurlClient();
        }

        public async Task AddTrace()
        {
            await $"{_serverUrl}/logistics.inside.trace.add".WithClient(_flurlClient).GetAsync();
        }

        public async Task<SubmitResult> CreateLogisticsOrder(CreateLogisticsOrderModel data)
        {
            var result = await $"{_serverUrl}/logistics.inside.order.create".WithClient(_flurlClient).PostJsonAsync(data).ReceiveJson<SubmitResult>();
            return result;
        }
    }
}
