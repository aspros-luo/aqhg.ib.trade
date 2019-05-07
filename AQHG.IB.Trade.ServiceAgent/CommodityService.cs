using AQHG.IB.DTOs.Item;
using AQHG.Infrastructure.Flurl.Http;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading.Tasks;
using AQHG.IB.MessageModels.Item;
using AQHG.Infrastructure.Common.Core;
using Newtonsoft.Json;

namespace AQHG.IB.Trade.ServiceAgent
{
    public class CommodityService : ICommodityService
    {
        private readonly string _serverUrl = "http://127.0.0.1:19999/item/v1";
//        private readonly string _serverUrl = "http://119.3.55.95:51971/item/v1";
        private static readonly IFlurlClient _flurlClient;

        static CommodityService()
        {
            _flurlClient = new FlurlClient();
        }

//        public async Task<int> GetStock(long skuId)
//        {
//            return await $"{_serverUrl}/item.inside.sku.stock.get?skuId={skuId}".WithClient(_flurlClient).GetJsonAsync<int>();
//        }

        public async Task<ItemDTO> GetBySkuId(long skuId)
        {
            return await $"{_serverUrl}/item.inside.sku.get?skuId={skuId}".WithClient(_flurlClient).GetJsonAsync<ItemDTO>();
        }

        public async Task<List<ItemDTO>> GetBySkuIds(List<long> skuIds, long userId = 0, bool hasCommission = false)
        {
            return await $"{_serverUrl}/item.inside.sku.list.get?skuIds={string.Join(",", skuIds)}&userId={userId}&flagCommission={hasCommission}".WithClient(_flurlClient).GetJsonAsync<List<ItemDTO>>();
        }

        public async Task<SubmitResult> UpdateInventory(ItemInventoryUpdateWithOrderModel data)
        {
            var result = await $"{_serverUrl}/item.inside.inventory.update".WithClient(_flurlClient).PostJsonAsync(data).ReceiveJson<SubmitResult>();
            return result;
        }

        public async Task<SubmitResult> UpdateSoldQuantity(long itemId, int num)
        {
            return await $"{_serverUrl}/item.inside.sold.update?itemId={itemId}&num={num}".WithClient(_flurlClient).GetJsonAsync<SubmitResult>();
        }

//        public async Task<List<SkuWithOrderDTO>> GetInventoryBySkuIds(List<long> skuIds)
//        {
//            return await $"{_serverUrl}/item.inside.sku.inventory.get?skuIds={string.Join(",", skuIds)}".WithClient(_flurlClient).GetJsonAsync<List<SkuWithOrderDTO>>();
//        }
//
//        public async Task<List<ItemCommonDTO>> GetItemsByItemIds(List<long> itemIds)
//        {
//            return await $"{_serverUrl}/item.inside.item.list.get?itemIds={string.Join(",", itemIds)}".WithClient(_flurlClient).GetJsonAsync<List<ItemCommonDTO>>();
//        }
    }
}
