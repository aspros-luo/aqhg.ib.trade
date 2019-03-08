using AQHG.Infrastructure.Flurl.Http;
using AQHG.WL.Distribution.DTOs;
using System.Threading.Tasks;

namespace AQHG.IB.Trade.ServiceAgent
{
    public class DistributionService : IDistributionService
    {
        private readonly string _serverUrl = "http://127.0.0.1:9999/distribution/v1";
        private static readonly IFlurlClient _flurlClient;

        static DistributionService()
        {
            _flurlClient = new FlurlClient();
        }

        public async Task<DistributionShopDTO> GetShopByUser(long userId)
        {
            return await $"{_serverUrl}/distribution.inside.shop.by-user.get?userId={userId}".WithClient(_flurlClient).GetJsonAsync<DistributionShopDTO>();
        }

        public async Task<DistributionShopDTO> GetShopByFans(long userId)
        {
            return await $"{_serverUrl}/distribution.inside.shop.by-fans.get?userId={userId}".WithClient(_flurlClient).GetJsonAsync<DistributionShopDTO>();
        }

        public async Task<DistributionShopDTO> GetShopById(long shopId)
        {
            return await $"{_serverUrl}/distribution.inside.shop.get?shopId={shopId}".WithClient(_flurlClient).GetJsonAsync<DistributionShopDTO>();
        }
    }
}
