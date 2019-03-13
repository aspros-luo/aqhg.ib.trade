using AQHG.IB.DTOs;
using System.Threading.Tasks;

namespace AQHG.IB.Trade.ServiceAgent
{
    public interface IShopService
    {
        Task<ShopDTO> GetShopByUser(long userId);

        Task<ShopDTO> GetShopByFans(long userId);

        Task<ShopDTO> GetShopById(long shopId);
    }
}
