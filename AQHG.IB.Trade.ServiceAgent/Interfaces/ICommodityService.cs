using AQHG.IB.DTOs.Item;
using System.Collections.Generic;
using System.Threading.Tasks;
using AQHG.IB.MessageModels.Item;
using AQHG.Infrastructure.Common.Core;

namespace AQHG.IB.Trade.ServiceAgent
{
    public interface ICommodityService
    {
        Task<ItemDTO> GetBySkuId(long skuId);

        Task<List<ItemDTO>> GetBySkuIds(List<long> skuIds, long userId = 0, bool hasCommission = false);

        Task<SubmitResult> UpdateInventory(ItemInventoryUpdateWithOrderModel data);

        Task<SubmitResult> UpdateSoldQuantity(long itemId, int num);
    }
}
