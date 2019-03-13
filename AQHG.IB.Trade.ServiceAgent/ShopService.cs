using AQHG.Infrastructure.Flurl.Http;
using System.Threading.Tasks;
using AQHG.IB.DTOs;

namespace AQHG.IB.Trade.ServiceAgent
{
    public class ShopService : IShopService
    {
        private readonly string _serverUrl = "http://127.0.0.1:9999/shop_ib/v1";
        private static readonly IFlurlClient _flurlClient;

        static ShopService()
        {
            _flurlClient = new FlurlClient();
        }

        public async Task<ShopDTO> GetShopByUser(long userId)
        {
            return await $"{_serverUrl}/distribution.inside.shop.by-user.get?userId={userId}".WithClient(_flurlClient).GetJsonAsync<ShopDTO>();
        }

        public async Task<ShopDTO> GetShopByFans(long userId)
        {
            return await $"{_serverUrl}/distribution.inside.shop.by-fans.get?userId={userId}".WithClient(_flurlClient).GetJsonAsync<ShopDTO>();
        }

        public async Task<ShopDTO> GetShopById(long shopId)
        {
            return await $"{_serverUrl}/distribution.inside.shop.get?shopId={shopId}".WithClient(_flurlClient).GetJsonAsync<ShopDTO>();
        }
    }
}
