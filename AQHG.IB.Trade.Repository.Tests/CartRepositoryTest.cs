using AQHG.IB.Trade.Application.DTOs;
using AQHG.IB.Trade.BaseTests;
using AQHG.IB.Trade.Repository.Interfaces;
using AQHG.IB.Trade.ServiceAgent;
using AQHG.Infrastructure.IoC.Core;
using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AQHG.IB.ValueObjects;
using Xunit;

namespace AQHG.IB.Trade.Repository.Tests
{
    public class CartRepositoryTest : BaseTest
    {
        private ICartRepository _cartRepository;
        private ICommodityService _commodityService;

        public CartRepositoryTest()
        {
            _cartRepository = ServiceLocator.Instance.GetService<ICartRepository>();
            _commodityService = ServiceLocator.Instance.GetService<ICommodityService>();
        }

        [Fact]
        public async Task GetCarts()
        {
            var carts = await _cartRepository.GetByBuyerId(buyerId).ToListAsync();
            Assert.NotNull(carts);
            var skuIds = carts.Select(x => x.SkuId).ToList();
            var items = Mapper.Map<List<CartItemDTO>>(await _commodityService.GetBySkuIds(skuIds));
            Assert.NotNull(items);

            var cartDTO = new CartDTO();
            if (items.Count > 0)
            {
                var invalidItems = new List<CartItemDTO>();
                items.ForEach(x =>
                {
                    var num = carts.Where(c => c.SkuId == x.SkuId).Select(c => c.Num).FirstOrDefault();
                    x.Num = num;
                    if (x.ApproveStatus != ApproveStatus.Onsale || x.Quantity < num)
                    {
                        x.CartStatus = "¿â´æ²»×ã";
                        invalidItems.Add(x);
                        items.Remove(x);
                    }
                });
                cartDTO.Items = items;
            }

            Console.WriteLine(JsonConvert.SerializeObject(cartDTO));
        }
    }
}
