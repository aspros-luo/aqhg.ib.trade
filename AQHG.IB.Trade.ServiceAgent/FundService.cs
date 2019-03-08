using AQHG.Infrastructure.Flurl.Http;
using AQHG.WL.Fund.DTOs;
using System.Threading.Tasks;

namespace AQHG.IB.Trade.ServiceAgent
{
    public class FundService : IFundService
    {
        private readonly string _serverUrl = "http://127.0.0.1:9999/fund/v1";
        private static readonly IFlurlClient _flurlClient;

        static FundService()
        {
            _flurlClient = new FlurlClient();
        }

        public async Task<FundAccountDTO> GetFundAccount(long userId)
        {
            return await $"{_serverUrl}/fund.inside.account.get?userId={userId}".WithClient(_flurlClient).GetJsonAsync<FundAccountDTO>();
        }

        public async Task<bool> HangFireFundSettle()
        {
            return await $"{_serverUrl}/fund.inside.settle".WithClient(_flurlClient).GetJsonAsync<bool>();
        }
    }
}
