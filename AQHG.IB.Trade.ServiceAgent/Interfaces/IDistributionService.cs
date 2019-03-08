using AQHG.WL.Distribution.DTOs;
using System.Threading.Tasks;

namespace AQHG.IB.Trade.ServiceAgent
{
    public interface IDistributionService
    {
        Task<DistributionShopDTO> GetShopByUser(long userId);

        Task<DistributionShopDTO> GetShopByFans(long userId);

        Task<DistributionShopDTO> GetShopById(long shopId);
    }
}
