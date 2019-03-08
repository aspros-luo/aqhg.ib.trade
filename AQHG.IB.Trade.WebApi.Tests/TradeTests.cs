using AQHG.IB.Trade.Application.DTOs;
using AQHG.IB.Trade.BaseTests;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using Xunit;

namespace AQHG.IB.Trade.WebApi.Tests
{
    public class TradeTests : BaseWebApiTest
    {
        [Fact]
        public async Task PostTrade()
        {
            var items = new List<ItemTradeDTO>
            {
                new ItemTradeDTO{ ItemId=1, SkuId=1, Num=4 },
                new ItemTradeDTO{ ItemId=1, SkuId=2, Num=2 },
                new ItemTradeDTO{ ItemId=2, SkuId=3, Num=5 }
            };
            var trade = new PostTradeDTO
            {
                //Items = items
            };

            var httpContent = new StringContent(JsonConvert.SerializeObject(trade), Encoding.UTF8, "application/json");
            var response = await _client.PostAsync($"{Program.TradeServiceName}/{Program.Version}/trade.create", httpContent);
            var ttt=  await response.Content.ReadAsStringAsync();
            response.EnsureSuccessStatusCode();
            Console.WriteLine(await response.Content.ReadAsStringAsync());
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        }
    }
}
