using System.Threading.Tasks;

namespace AQHG.IB.Trade.ServiceAgent
{
    public interface IUserService
    {
        Task<string> GetUserMachCode(long sellerId);
    }
}
