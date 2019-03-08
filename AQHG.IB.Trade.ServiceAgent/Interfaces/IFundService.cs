using AQHG.WL.Fund.DTOs;
using System.Threading.Tasks;

namespace AQHG.IB.Trade.ServiceAgent
{
    public interface IFundService
    {
        Task<FundAccountDTO> GetFundAccount(long userId);
        Task<bool> HangFireFundSettle();
    }
}
