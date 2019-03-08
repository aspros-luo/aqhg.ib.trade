using AQHG.IB.Trade.BaseTests;
using System;
using Xunit;
using AQHG.IB.Trade.QuerySevice;
using System.Threading.Tasks;
using Microsoft.Extensions.DependencyInjection;
using AQHG.IB.Trade.Query.Interfaces;
using AQHG.Infrastructure.IoC.Core;

namespace AQHG.IB.Trade.QuerySevice.Tests
{
    public class CartQuerySerivceTest : BaseTest
    {
        private ICartQuerySerivce _cartQuerySerivce;

        public CartQuerySerivceTest()
        {
            _cartQuerySerivce = ServiceLocator.Instance.GetService<ICartQuerySerivce>();
        }

        [Fact]
        public async Task GetList()
        {
            var carts = await _cartQuerySerivce.GetList();
            Assert.NotNull(carts);
        }
    }
}
