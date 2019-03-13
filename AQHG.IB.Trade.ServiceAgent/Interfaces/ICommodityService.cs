using AQHG.IB.DTOs.Item;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace AQHG.IB.Trade.ServiceAgent
{
    public interface ICommodityService
    {
        Task<ItemDTO> GetBySkuId(long skuId);

        Task<List<ItemDTO>> GetBySkuIds(List<long> skuIds, long userId = 0, bool hasCommission = false);
    }
}
