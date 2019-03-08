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
using AQHG.WL.Item.DTOs;
using AQHG.WL.Storage.DTOs;
using AQHG.WL.Domain.ValueObjects;

namespace AQHG.WL.Trade.ServiceAgent
{
    public interface IStorageService
    {
        Task<List<BatchInventorySkuDTO>> Get(string productNos, TradeModel tradeModel);

        Task<List<string>> GetSkuIdsByStore(string storeCode);

//        Task UpdateKaolaStock(int supplierId);
    }
}
