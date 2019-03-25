using System;
using AQHG.IB.Trade.Application.DTOs;
using AQHG.IB.Trade.Application.DTOs.Cart;
using AQHG.IB.Trade.Application.Interfaces;
using AQHG.IB.Trade.Domain;
using AQHG.IB.Trade.Repository.Interfaces;
using AQHG.IB.Trade.ServiceAgent;
using AQHG.IB.ValueObjects;
using AQHG.Infrastructure.Common.Core;
using AQHG.Infrastructure.Interfaces.Core;
using AutoMapper;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AQHG.IB.Trade.Application.Services
{
    public class CartService : ICartService
    {
        private readonly ICommodityService _commodityService;
        private readonly ICartRepository _cartRepository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IWorkContext _workContext;
        private readonly IShopService _shopService;

        public CartService(IUnitOfWork unitOfWork,
            ICartRepository cartRepository,
            ICommodityService commodityService,
            IWorkContext workContext,
            IShopService shopService)
        {
            _unitOfWork = unitOfWork;
            _cartRepository = cartRepository;
            _commodityService = commodityService;
            _workContext = workContext;
            _shopService = shopService;
        }

        public async Task<SubmitResult> RemoveCart(List<long> cartIds)
        {
            var buyerId = await _workContext.GetUserId();
            var carts = await _cartRepository.Get(buyerId, cartIds).ToListAsync();
            if (carts.Count <= 0) return SubmitResult.Fail("商品数据不存在");
            await _unitOfWork.RegisterRangeDeleted(carts);
            return await _unitOfWork.CommitAsync() ? SubmitResult.Success() : SubmitResult.Fail("删除失败");
        }

        public async Task<SubmitResult> AddCart(long itemId, long skuId, int num, decimal price, string itemTittle, long shopId = 0)
        {
            var buyerId = await _workContext.GetUserId();
            if(shopId ==0) shopId = await _workContext.Get<long>("shop_id");
            var cart = await _cartRepository.Get(buyerId, itemId, skuId, shopId).FirstOrDefaultAsync();
            if (cart != null)
            {
                await cart.UpdateNum(num);
                await _unitOfWork.RegisterDirty(cart);
            }
            else
            {
                cart = new Cart(buyerId, itemId, skuId, shopId, num, itemTittle, price);
                await _unitOfWork.RegisterNew(cart);
            }
            if (await _unitOfWork.CommitAsync())
            {
                var cartCount = await _cartRepository.GetByBuyerId(buyerId).Where(c => c.ShopId == shopId).CountAsync();
                return SubmitResult.Success(cartCount);
            }
            return SubmitResult.Fail("添加购物车失败");
        }

        public async Task<SubmitResult> UpdateCartItemNum(long cartId, int num)
        {
            var buyerId = await _workContext.GetUserId();
            var cart = await _cartRepository.Get(buyerId, cartId).FirstOrDefaultAsync();
            if (cart != null)
            {
                await cart.UpdateNum(num);
                await _unitOfWork.RegisterDirty(cart);
                var result = await _unitOfWork.CommitAsync();
                if (!result) return SubmitResult.Fail("更新失败");
                var itemSku = await _commodityService.GetBySkuId(cart.SkuId);
                var cartItem = Mapper.Map<ItemInCartModel>(itemSku);
                cartItem.Num = cart.Num;
                cartItem.CartId = cart.Id;
                if (cartItem.ApproveStatus != ApproveStatus.Onsale)
                {
                    cartItem.ItemCode = Code.OutSale;
                    cartItem.ItemCodeMsg = Code.OutSale.GetDisplayName();
                }
                else if (itemSku.ItemQuantity == 0)
                {
                    cartItem.ItemCode = Code.NoInventory;
                    cartItem.ItemCodeMsg = Code.NoInventory.GetDisplayName();
                    cartItem.CartPrice = cart.Price;
                }
                else if (itemSku.ItemQuantity != 0 && itemSku.SkuQuantity == 0)
                {
                    cartItem.ItemCode = Code.SkuNoInventory;
                    cartItem.ItemCodeMsg = Code.SkuNoInventory.GetDisplayName();
                    cartItem.CartPrice = cart.Price;
                }
                else if (cartItem.Price < cart.Price)
                {
                    cartItem.ItemCode = Code.PriceChange;
                    cartItem.ItemCodeMsg = Code.PriceChange.GetDisplayName();
                    cartItem.CartPrice = cart.Price;
                }
                return SubmitResult.Success(cartItem);
            }
            return SubmitResult.Fail("数据不存在");
        }

        public async Task<SubmitResult> UpdateCartItemSku(long cartId, long skuId, int num)
        {
            var buyerId = await _workContext.GetUserId();
            var shopId = await _workContext.Get<long>("shop_id");
            var cart = await _cartRepository.Get(buyerId, cartId).FirstOrDefaultAsync();
            if (cart == null) return SubmitResult.Fail("数据不存在");

            var skuCart = await _cartRepository.GetBySkuId(buyerId, skuId, shopId).FirstOrDefaultAsync();
            if (skuCart == null)
            {
                if (cart.SkuId == skuId)
                {
                    await cart.UpdateNum(num + cart.Num);
                }
                else
                {
                    cart.UpdateSku(skuId, num);
                }
            }
            else
            {
                if (cart == skuCart)
                {
                    cart.UpdateSku(skuId, num);
                }
                else
                {
                    cart.UpdateSku(skuId, skuCart.Num + num);
                    await _unitOfWork.RegisterDeleted(skuCart);
                }
            }
            await _unitOfWork.RegisterDirty(cart);
            var result = await _unitOfWork.CommitAsync();
            if (!result) return SubmitResult.Fail("更新失败");
            var itemSku = await _commodityService.GetBySkuId(cart.SkuId);
            var cartItem = Mapper.Map<ItemInCartModel>(itemSku);
            cartItem.Num = cart.Num;
            cartItem.CartId = cart.Id;
            if (cartItem.ApproveStatus != ApproveStatus.Onsale)
            {
                cartItem.ItemCode = Code.OutSale;
                cartItem.ItemCodeMsg = Code.OutSale.GetDisplayName();
            }
            else if (itemSku.ItemQuantity == 0)
            {
                cartItem.ItemCode = Code.NoInventory;
                cartItem.ItemCodeMsg = Code.NoInventory.GetDisplayName();
                cartItem.CartPrice = cart.Price;
            }
            else if (itemSku.ItemQuantity != 0 && itemSku.SkuQuantity == 0)
            {
                cartItem.ItemCode = Code.SkuNoInventory;
                cartItem.ItemCodeMsg = Code.SkuNoInventory.GetDisplayName();
                cartItem.CartPrice = cart.Price;
            }
            else if (cartItem.Price < cart.Price)
            {
                cartItem.ItemCode = Code.PriceChange;
                cartItem.ItemCodeMsg = Code.PriceChange.GetDisplayName();
                cartItem.CartPrice = cart.Price;
            }
            return SubmitResult.Success(cartItem);
        }

        public async Task<CartDTO> GetItemList()
        {
            try
            {
                var buyerId = await _workContext.GetUserId();
                var shopId = await _workContext.Get<long>("shop_id");
                var carts = await _cartRepository.GetByBuyerId(buyerId, shopId).OrderByDescending(x => x.GmtModified).ToListAsync();
                //根据用户id获取用户在所有店铺下的sku商品
                //  var carts = await _cartRepository.GetByBuyerId(buyerId).OrderByDescending(x => x.GmtModified).ToListAsync();
                var spiltShops = carts.GroupBy(c => c.ShopId).Select(x => x.Key).ToList();
                var cartDto = new CartDTO(){SplitCarts = new List<SplitCartDTO>()};
                if (carts.Count > 0)
                {
                    foreach (var shop in spiltShops)
                    {
                        var spiltCart = new SplitCartDTO
                        {
                            ShopId = shop,
                            InvalidItems = new List<ItemInCartModel>(),
                            Items = new List<ItemInCartModel>()
                        };
                        var skuIds = carts.Select(x => x.SkuId).ToList();
                        var itemSkus = await _commodityService.GetBySkuIds(skuIds);
                        var cartItems = Mapper.Map<List<ItemInCartModel>>(itemSkus);
                        cartItems.ForEach(x =>
                        {
                            x.Num = carts.Single(c => c.SkuId == x.SkuId).Num;
                            x.CartId = carts.Single(c => c.SkuId == x.SkuId).Id;
                            if (x.ApproveStatus != ApproveStatus.Onsale)
                            {
                                x.ItemCode = Code.OutSale;
                                x.ItemCodeMsg = Code.OutSale.GetDisplayName();
                                spiltCart.InvalidItems.Add(x);
                            }
                            else if (itemSkus.Single(c => c.SkuId == x.SkuId).ItemQuantity == 0)
                            {
                                x.ItemCode = Code.NoInventory;
                                x.ItemCodeMsg = Code.NoInventory.GetDisplayName();
                                x.CartPrice = carts.Single(c => c.SkuId == x.SkuId).Price;
                                spiltCart.InvalidItems.Add(x);
                            }
                            else if (itemSkus.Single(c => c.SkuId == x.SkuId).ItemQuantity != 0 && itemSkus.Single(c => c.SkuId == x.SkuId).SkuQuantity == 0)
                            {
                                x.ItemCode = Code.SkuNoInventory;
                                x.ItemCodeMsg = Code.SkuNoInventory.GetDisplayName();
                                x.CartPrice = carts.Single(c => c.SkuId == x.SkuId).Price;
                                spiltCart.InvalidItems.Add(x);
                            }
                            else if (itemSkus.Single(c => c.SkuId == x.SkuId).Price < carts.Single(c => c.SkuId == x.SkuId).Price)
                            {
                                x.ItemCode = Code.PriceChange;
                                x.ItemCodeMsg = Code.PriceChange.GetDisplayName();
                                x.CartPrice = carts.Single(c => c.SkuId == x.SkuId).Price;
                                spiltCart.Items.Add(x);
                            }
                            else
                            {
                                spiltCart.Items.Add(x);
                            }
                        });
                        cartDto.SplitCarts.Add(spiltCart);
                    }
                    return cartDto;
                }
                return new CartDTO();
            }
            catch (Exception e)
            {
                Console.WriteLine(e);
                throw;
            }
        }

        public async Task<int> GetItemCount()
        {
            var buyerId = await _workContext.GetUserId();
            var shopId = await _workContext.Get<long>("shop_id");
            return await _cartRepository.GetByBuyerId(buyerId, shopId).CountAsync();
        }
    }
}
