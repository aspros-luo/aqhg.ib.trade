using System.Net.Http;
using System.Text;
using AQHG.Infrastructure.Flurl.Http;
using AQHG.IB.Trade.ServiceAgent.Interfaces;
using System.Threading.Tasks;
using Newtonsoft.Json;

namespace AQHG.IB.Trade.ServiceAgent
{
    public class TradeRateService : ITradeRateService
    {
        private readonly string _serverUrl = "http://127.0.0.1:9999/wl-traderate/v1";
        private static readonly IFlurlClient _flurlClient;

        static TradeRateService()
        {
            _flurlClient = new FlurlClient();
        }

        public async Task<string> GetTradeRateByTradeId(long tradeId, long userId)
        {
            return
                await $"{_serverUrl}/wl-traderate.inside.trade.get?Uid={userId}&TradeId={tradeId}".WithClient(
                    _flurlClient).GetStringAsync();
        }

        public async Task RateTradeWithTimeOut(object data)
        {
            //await $"{_serverUrl}/wl-traderate.inside.traderate.default.post".WithClient(_flurlClient).PostJsonAsync(data);
            var httpContent = new StringContent(JsonConvert.SerializeObject(data), Encoding.UTF8, "application/json");
//            await $"http://10.9.2.211:8801/wl-traderate/v1/wl-traderate.inside.traderate.default.post".WithClient(_flurlClient).PostAsync(httpContent);
            await $"{_serverUrl}/wl-traderate.inside.traderate.default.post".WithClient(_flurlClient).PostAsync(httpContent);
        }
    }
}
