using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;
using System.Net;
using AQHG.WL.Trade.Application.DTOs;
using Microsoft.Extensions.DependencyInjection;
using AQHG.Infrastructure.ServiceDiscovery;
using AQHG.Infrastructure.Flurl.Http;
using AQHG.WL.Item.DTOs;
using AQHG.WL.Domain.ValueObjects;
using AQHG.WL.Storage.DTOs;

namespace AQHG.WL.Trade.ServiceAgent
{
    public class StorageService : IStorageService
    {
        private readonly string _serverUrl = "http://127.0.0.1:9999/storage/v1";
        private static readonly IFlurlClient _flurlClient;

        static StorageService()
        {
            _flurlClient = new FlurlClient();
        }

        public async Task<List<BatchInventorySkuDTO>> Get(string productNos, TradeModel tradeModel)
        {
            return await $"{_serverUrl}/storage.inside.inventory.get?productNos={productNos}&tradeModel={tradeModel.ToString()}".WithClient(_flurlClient).GetJsonAsync<List<BatchInventorySkuDTO>>();
        }

        public async Task<List<string>> GetSkuIdsByStore(string storeCode)
        {
            return await $"{_serverUrl}/storage.inside.skuIds.get?storeCode={storeCode}".WithClient(_flurlClient).GetJsonAsync<List<string>>();
        }

//        public async Task UpdateKaolaStock(int supplierId)
//        {
//            await $"{_serverUrl}/storage.inside.inventory.sync?userId={supplierId}".WithClient(_flurlClient).GetAsync();
//        }
    }
}
