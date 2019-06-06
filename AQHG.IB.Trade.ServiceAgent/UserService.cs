using System.Threading.Tasks;
using AQHG.Infrastructure.Flurl.Http;

namespace AQHG.IB.Trade.ServiceAgent
{
    public class UserService : IUserService
    {
        private readonly string _serverUrl = "http://127.0.0.1:19999/user/v1";
//        private readonly string _serverUrl = "http://119.3.55.95:40776/user/v1";
        private static readonly IFlurlClient _flurlClient;

        static UserService()
        {
            _flurlClient = new FlurlClient();
        }

        public async Task<string> GetUserMachCode(long sellerId)
        {
            var response = await $"{_serverUrl}/user.inside.seller.mach.get?sellerId={sellerId}".WithClient(_flurlClient).GetAsync();
            return await response.Content.ReadAsStringAsync();
//            return await $"{_serverUrl}/user.inside.seller.mach.get?sellerId={sellerId}".WithClient(_flurlClient).GetJsonAsync<string>();
        }

    }
}
