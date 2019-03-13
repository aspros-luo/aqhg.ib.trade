using AQHG.IB.DTOs.Item;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace AQHG.IB.Trade.ServiceAgent
{
    public interface ICommodityService
    {
        Task<int> GetStock(long skuId);

        Task<ItemDTO> Get(long skuId);

        Task<List<ItemDTO>> GetBySkuIds(List<long> skuIds, long userId = 0, bool hasCommission = false);

//        Task<List<SkuWithOrderDTO>> GetInventoryBySkuIds(List<long> skuIds);
//
//        Task<List<ItemCommonDTO>> GetItemsByItemIds(List<long> itemIds);
    }
}
