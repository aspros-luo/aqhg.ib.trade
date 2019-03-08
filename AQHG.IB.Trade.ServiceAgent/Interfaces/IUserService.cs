using AQHG.WL.DTOs.Ucenter;
using AQHG.WL.Ucenter.DTOs;
using System.Threading.Tasks;

namespace AQHG.IB.Trade.ServiceAgent
{
    public interface IUserService
    {
        Task<UserSimpleDTO> GetUser(long userId);

        Task<UserCommissionDTO> GetUserCommission(long userId);

        Task<InviterDTO> GetInviters(long userId);
    }
}
