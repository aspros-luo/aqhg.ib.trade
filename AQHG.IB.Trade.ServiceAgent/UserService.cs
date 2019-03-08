using AQHG.Infrastructure.Flurl.Http;
using AQHG.WL.DTOs.Ucenter;
using AQHG.WL.Ucenter.DTOs;
using System.Threading.Tasks;

namespace AQHG.IB.Trade.ServiceAgent
{
    public class UserService : IUserService
    {
        private readonly string _serverUrl = "http://127.0.0.1:9999/user/v1";
        private static readonly IFlurlClient _flurlClient;

        static UserService()
        {
            _flurlClient = new FlurlClient();
        }

        public async Task<UserSimpleDTO> GetUser(long userId)
        {
            return await $"{_serverUrl}/user.inside.simple.get?userId={userId}".WithClient(_flurlClient).GetJsonAsync<UserSimpleDTO>();
        }

        public async Task<UserCommissionDTO> GetUserCommission(long userId)
        {
            return await $"{_serverUrl}/user.inside.commission.get?userId={userId}".WithClient(_flurlClient).GetJsonAsync<UserCommissionDTO>();
        }

        public async Task<InviterDTO> GetInviters(long userId)
        {
            var str = await $"{_serverUrl}/user.inside.inviters.get?userId={userId}".WithClient(_flurlClient).GetJsonAsync<InviterDTO>();
            return str;
        }
    }
}
