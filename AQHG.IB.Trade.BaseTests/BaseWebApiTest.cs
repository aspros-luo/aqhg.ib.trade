using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.AspNetCore.TestHost;
using System.Net.Http;
using Microsoft.AspNetCore.Hosting;
using AQHG.IB.Trade.WebApi;

namespace AQHG.IB.Trade.BaseTests
{
    public class BaseWebApiTest
    {
        protected readonly TestServer _server;
        protected readonly HttpClient _client;
        protected long buyerId = 1;
        protected long sellerId = 2;

        public BaseWebApiTest()
        {
            _server = new TestServer(new WebHostBuilder()
                .UseStartup<Startup>());
            _client = _server.CreateClient();
        }
    }
}
