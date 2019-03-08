using AQHG.IB.Trade.BaseTests;
using Newtonsoft.Json;
using System;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using Xunit;

namespace AQHG.IB.Trade.WebApi.Tests
{
    public class CartTests : BaseWebApiTest
    {
        [Fact]
        public async Task PostCart()
        {
            var cart = new
            {
                buyer_id = 1,
                item_id = 435189,
                skuId = -427,
                propertiesName = "",
                num = 2
            };
            var httpContent = new StringContent(JsonConvert.SerializeObject(cart), Encoding.UTF8, "application/json");
            var response = await _client.PostAsync($"{Program.TradeServiceName}/{Program.Version}/trade/carts", httpContent);
            response.EnsureSuccessStatusCode();
            Console.WriteLine(await response.Content.ReadAsStringAsync());
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        }

        [Fact]
        public async Task UpdateCartItemNum()
        {
            var cart = new
            {
                sku_id = 427,
                num = 2
            };

            var httpContent = new StringContent(JsonConvert.SerializeObject(cart), Encoding.UTF8, "application/json");
            var response = await _client.PutAsync($"{Program.TradeServiceName}/{Program.Version}/trade/carts/update", httpContent);
            response.EnsureSuccessStatusCode();
            Console.WriteLine(await response.Content.ReadAsStringAsync());
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        }

        [Fact]
        public async Task GetCart()
        {
            var response = await _client.GetAsync($"{Program.TradeServiceName}/{Program.Version}/trade/carts?buyerId={buyerId}");
            response.EnsureSuccessStatusCode();
            Console.WriteLine(await response.Content.ReadAsStringAsync());
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        }
    }
}
