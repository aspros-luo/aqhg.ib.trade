using AQHG.Infrastructure.Common.Core;
using AQHG.Infrastructure.Interfaces.Core;
using AQHG.WL.Domain.ValueObjects;
using AQHG.IB.Trade.Application.DTOs;
using AQHG.IB.Trade.Application.Interfaces;
using AQHG.IB.Trade.Domain;
using AQHG.IB.Trade.Repository.Interfaces;
using AQHG.IB.Trade.ServiceAgent;
using AutoMapper;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AQHG.Domain.ValueObjects;
using AQHG.IB.Trade.Application.DTOs.Cart;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;

namespace AQHG.IB.Trade.Application.Services
{
    public class CartService : ICartService
    {
        private readonly ICommodityService _commodityService;
        private readonly ICartRepository _cartRepository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IWorkContext _workContext;
        private readonly IDistributionService _distributionService;

        private readonly ConsulUserLvConfig _userLvConfig;
        public CartService(IUnitOfWork unitOfWork,
            ICartRepository cartRepository,
            ICommodityService commodityService,
            IWorkContext workContext,
            IDistributionService distributionService,
            IOptionsSnapshot<ConsulUserLvConfig> userLvConfig)
        {
            _unitOfWork = unitOfWork;
            _cartRepository = cartRepository;
            _commodityService = commodityService;
            _workContext = workContext;
            _distributionService = distributionService;
            _userLvConfig = userLvConfig.Value;
        }

        public async Task<SubmitResult> DeleteItem(List<long> cartIds)
        {
            var carts = await _cartRepository.Get(await _workContext.GetUserId(), cartIds).ToListAsync();
            if (carts.Count > 0)
            {
                await _unitOfWork.RegisterRangeDeleted(carts);
                return await _unitOfWork.CommitAsync() ? SubmitResult.Success() :
                    SubmitResult.Fail("删除失败");
            }
            return SubmitResult.Fail("数据不存在");
        }

        public async Task<SubmitResult> PostCart(long itemId, long skuId, long shopId, int num, decimal price, string itemTittle)
        {
            var cart = await _cartRepository.Get(await _workContext.GetUserId(), itemId, skuId).FirstOrDefaultAsync();
            if (cart != null)
            {
                await cart.UpdateNum(num);
                await _unitOfWork.RegisterDirty(cart);
            }
            else
            {
                cart = new Cart(await _workContext.GetUserId(), itemId, skuId, shopId, num, itemTittle, price);
                await _unitOfWork.RegisterNew(cart);
            }
            if (await _unitOfWork.CommitAsync())
            {
                var cartCount = await _cartRepository.GetByBuyerId(await _workContext.GetUserId()).CountAsync();
                return SubmitResult.Success(cartCount);
            }
            return SubmitResult.Fail("添加购物车失败");
        }

        public async Task<SubmitResult> UpdateCartItemNum(long cartId, int num)
        {
            var cart = await _cartRepository.Get(await _workContext.GetUserId(), cartId).FirstOrDefaultAsync();
            if (cart != null)
            {
                await cart.UpdateNum(num);
                await _unitOfWork.RegisterDirty(cart);
                var result = await _unitOfWork.CommitAsync();
                if (result)
                {
                    var updateCatItem = await _commodityService.Get(cart.SkuId);
                    var item = Mapper.Map<ItemInCartModel>(updateCatItem);
                    item.Num = cart.Num;
                    item.CartId = cart.Id;
                    var baseItem = await _commodityService.GetItemsByItemIds(new List<long> { item.ItemId });
                    if (item.ApproveStatus != ApproveStatus.Onsale)
                    {
                        item.ItemCode = Code.OutSale;
                        item.ItemCodeMsg = Code.OutSale.GetDisplayName();

                    }
                    else if (baseItem.FirstOrDefault().Quantity != 0 && item.Quantity == 0)
                    {
                        item.ItemCode = Code.NoInventory;
                        item.ItemCodeMsg = Code.NoInventory.GetDisplayName();
                        item.CartPrice = cart.Price;
                    }
                    else if (baseItem.FirstOrDefault().Quantity != 0 && item.Quantity != 0 && item.Quantity < cart.Num)
                    {
                        item.ItemCode = Code.InventoryLess;
                        item.ItemCodeMsg = Code.InventoryLess.GetDisplayName();
                        item.CartPrice = cart.Price;
                    }
                    else if (item.Price < cart.Price)
                    {
                        item.ItemCode = Code.PriceChange;
                        item.ItemCodeMsg = Code.PriceChange.GetDisplayName();
                        item.CartPrice = cart.Price;
                    }
                    return SubmitResult.Success(item);
                }
                return SubmitResult.Fail("更新失败");
            }
            return SubmitResult.Fail("数据不存在");
        }

        public async Task<SubmitResult> UpdateCartItemSku(long cartId, long skuId, int num)
        {
            //todo 判断当前sku是否存在
            //todo 判断要更改的sku是否存在
            //todo 合并skus 删除
            var cart = await _cartRepository.Get(await _workContext.GetUserId(), cartId).FirstOrDefaultAsync();
            if (cart == null) return SubmitResult.Fail("数据不存在");

            var skuCart = await _cartRepository.GetBySkuId(await _workContext.GetUserId(), skuId).FirstOrDefaultAsync();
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

            var updateCatItem = await _commodityService.Get(cart.SkuId);
            var item = Mapper.Map<ItemInCartModel>(updateCatItem);
            item.Num = cart.Num;
            item.CartId = cart.Id;
            var baseItem = await _commodityService.GetItemsByItemIds(new List<long> { item.ItemId });
            if (item.ApproveStatus != ApproveStatus.Onsale)
            {
                item.ItemCode = Code.OutSale;
                item.ItemCodeMsg = Code.OutSale.GetDisplayName();

            }
            else if (baseItem.FirstOrDefault().Quantity != 0 && item.Quantity == 0)
            {
                item.ItemCode = Code.NoInventory;
                item.ItemCodeMsg = Code.NoInventory.GetDisplayName();
                item.CartPrice = cart.Price;
            }
            else if (baseItem.FirstOrDefault().Quantity != 0 && item.Quantity != 0 && item.Quantity < cart.Num)
            {
                item.ItemCode = Code.InventoryLess;
                item.ItemCodeMsg = Code.InventoryLess.GetDisplayName();
                item.CartPrice = cart.Price;
            }
            else if (item.Price < cart.Price)
            {
                item.ItemCode = Code.PriceChange;
                item.ItemCodeMsg = Code.PriceChange.GetDisplayName();
                item.CartPrice = cart.Price;
            }

            return SubmitResult.Success(item);
        }

        public async Task<CartDTO> GetItemList()
        {
            var carts = await _cartRepository.GetByBuyerId(await _workContext.GetUserId()).OrderByDescending(x => x.GmtModified).ToListAsync();
            if (carts.Count > 0)
            {
                var skuIds = carts.Select(x => x.SkuId).ToList();
                var items = Mapper.Map<List<CartItemDTO>>(await _commodityService.GetBySkuIds(skuIds));
                if (items.Count > 0)
                {
                    var cartDTO = new CartDTO();
                    var invalidItems = new List<CartItemDTO>();
                    var validItems = new List<CartItemDTO>();
                    carts.ForEach(x =>
                    {
                        var item = items.Where(c => c.SkuId == x.SkuId).FirstOrDefault();
                        if (item != null)
                        {
                            item.Num = x.Num;
                            item.CartId = x.Id;
                            item.ShopId = x.ShopId;
                            if (item.ApproveStatus != ApproveStatus.Onsale)
                            {
                                item.CartStatus = "商品已下架";
                                invalidItems.Add(item);
                            }
                            else if (item.Quantity == 0)
                            {
                                item.CartStatus = "对不起，商品无库存";
                                invalidItems.Add(item);
                            }
                            else if (item.Quantity < x.Num)
                            {
                                item.CartStatus = $"库存已更新，当前库存{item.Quantity}件";
                                validItems.Add(item);
                            }
                            else
                            {
                                validItems.Add(item);
                            }
                        }
                        else
                        {
                            item = new CartItemDTO();
                            item.CartStatus = "商品不存在";
                            item.Num = x.Num;
                            item.PropertiesName = x.PropertiesName;
                            invalidItems.Add(item);
                        }
                    });

                    cartDTO.Items = validItems;
                    cartDTO.InvalidItems = invalidItems;
                    return cartDTO;
                }
            }
            return new CartDTO();
        }

        public async Task<CartModel> GetCarts()
        {
            var userId = await _workContext.GetUserId();
            var cartModel = new CartModel();
            var invalidItems = new List<ItemInCartModel>();
            var groupCarts = await _cartRepository.GetByBuyerId(await _workContext.GetUserId()).GroupBy(a => a.ShopId).Select(x => x.Key).ToListAsync();
            foreach (var groupCart in groupCarts)
            {
                var carts = new SpiltCarts();
                var shopCarts = await _cartRepository.GetByBuyerId(await _workContext.GetUserId()).OrderByDescending(x => x.GmtModified).Where(a => a.ShopId == groupCart).ToListAsync();
                var shopInfo = Mapper.Map<ShopInfo>(await _distributionService.GetShopById(groupCart));
                if (shopCarts.Count > 0)
                {
                    var skuIds = shopCarts.Select(x => x.SkuId).ToList();
                    var itemSkus =  await _commodityService.GetBySkuIds(skuIds, userId, true);
                    itemSkus.ForEach(i=>i.CashCommission = i.IsFenxiao ? i.Price * JsonConvert.DeserializeObject<Dictionary<string, int>>(i.CommissionRate)["1"] / 100m * JsonConvert.DeserializeObject<Dictionary<string, int>>(_userLvConfig.UserCommissionRate)["1"] / 100m : 0);
                    var items = Mapper.Map<List<ItemInCartModel>>(itemSkus);
                    if (items.Count > 0)
                    {
                        var validItems = new List<ItemInCartModel>();

                        foreach (var x in shopCarts)
                        {
                            var item = items.FirstOrDefault(c => c.SkuId == x.SkuId);
                            if (item != null)
                            {
                                item.Num = x.Num;
                                item.CartId = x.Id;
                                item.CartPrice = x.Price;
                                var baseItem = await _commodityService.GetItemsByItemIds(new List<long> { item.ItemId });
                                if (item.ApproveStatus != ApproveStatus.Onsale)
                                {
                                    item.ItemCode = Code.OutSale;
                                    item.ItemCodeMsg = Code.OutSale.GetDisplayName();
                                    item.CartPrice = x.Price;
                                    invalidItems.Add(item);
                                }
                                else if (baseItem.FirstOrDefault().Quantity == 0 && item.Quantity == 0)
                                {
                                    item.ItemCode = Code.NoInventory;
                                    item.ItemCodeMsg = Code.NoInventory.GetDisplayName();
                                    item.CartPrice = x.Price;
                                    invalidItems.Add(item);
                                }
                                else if (baseItem.FirstOrDefault().Quantity != 0 && item.Quantity == 0)
                                {
                                    var isSkuDic = JsonConvert.DeserializeObject<Dictionary<string, bool>>(baseItem.FirstOrDefault().Features);
                                    if (isSkuDic.FirstOrDefault().Value)
                                    {
                                        item.ItemCode = Code.NoInventory;
                                        item.ItemCodeMsg = Code.NoInventory.GetDisplayName();
                                        item.CartPrice = x.Price;
                                        invalidItems.Add(item);
                                    }
                                    else
                                    {
                                        item.ItemCode = Code.SkuNoInventory;
                                        item.ItemCodeMsg = Code.SkuNoInventory.GetDisplayName();
                                        item.CartPrice = x.Price;
                                        validItems.Add(item);
                                    }
                                }
                                else if (baseItem.FirstOrDefault().Quantity != 0 && item.Quantity != 0 && item.Quantity < x.Num)
                                {
                                    item.ItemCode = Code.InventoryLess;
                                    item.ItemCodeMsg = Code.InventoryLess.GetDisplayName();
                                    item.CartPrice = x.Price;
                                    validItems.Add(item);
                                }
                                else if (item.Price < x.Price)
                                {
                                    item.ItemCode = Code.PriceChange;
                                    item.ItemCodeMsg = Code.PriceChange.GetDisplayName();
                                    item.CartPrice = x.Price;
                                    validItems.Add(item);
                                }
                                else
                                {
                                    item.CartPrice = x.Price;
                                    validItems.Add(item);
                                }
                            }
                            else
                            {
                                item = new ItemInCartModel
                                {
                                    ItemCode = Code.NoItem,
                                    ItemCodeMsg = Code.NoItem.GetDisplayName(),
                                    Num = x.Num,
                                    PropertiesName = x.PropertiesName
                                };
                                invalidItems.Add(item);
                            }
                        }
                        carts.Items = validItems;
                        carts.ShopInfo = shopInfo;
                    }
                }
                cartModel.Carts.Add(carts);
            }
            cartModel.InvaliedItems = invalidItems;
            cartModel.TotalCashCommission = cartModel.Carts.Sum(x => x.Items.Sum(a => a.CashCommission));
            return cartModel;
        }

        public async Task<SplitCartDTO> GetSpliteCarts()
        {
            var userId = await _workContext.GetUserId();
            var spliteCarts = new SplitCartDTO();
            //2018-12-29 购物车根据供应商拆单
            var shopCarts = await _cartRepository.GetByBuyerId(userId).OrderByDescending(x => x.GmtModified).ToListAsync();
            if (shopCarts.Count > 0)
            {
                var items = await _commodityService.GetBySkuIds(shopCarts.Select(x => x.SkuId).ToList(), userId, true);

                var supplierIds = items.GroupBy(i => i.SellerId).Select(x => x.Key).ToList();
                var tradeModels = items.GroupBy(i => i.TradeModel).Select(x => x.Key).ToList();
                var spliteSuppliers = new List<SpliteSupplier>();
                foreach (var supplierId in supplierIds)
                {
                    foreach (var tradeModel in tradeModels)
                    {
                        var cartItems = new List<ItemInCartModel>();
                        foreach (var item in items)
                        {
                            if (item.SellerId == supplierId && item.TradeModel == tradeModel)
                            {                                
                                cartItems.Add(Mapper.Map<ItemInCartModel>(item));
                            }
                        }

                        foreach (var x in shopCarts)
                        {
                            var item = cartItems.FirstOrDefault(c => c.SkuId == x.SkuId);
                            if (item != null)
                            {
                                item.Num = x.Num;
                                item.CartId = x.Id;
                                item.CartPrice = x.Price;
                                var baseItem = await _commodityService.GetItemsByItemIds(new List<long> { item.ItemId });
                                if (item.ApproveStatus != ApproveStatus.Onsale)
                                {
                                    item.ItemCode = Code.OutSale;
                                    item.ItemCodeMsg = Code.OutSale.GetDisplayName();
                                    item.CartPrice = x.Price;
                                }
                                else if (baseItem.FirstOrDefault().Quantity == 0 && item.Quantity == 0)
                                {
                                    item.ItemCode = Code.NoInventory;
                                    item.ItemCodeMsg = Code.NoInventory.GetDisplayName();
                                    item.CartPrice = x.Price;
                                    
                                }
                                else if (baseItem.FirstOrDefault().Quantity != 0 && item.Quantity == 0)
                                {
                                    var isSkuDic = JsonConvert.DeserializeObject<Dictionary<string, bool>>(baseItem.FirstOrDefault().Features);
                                    if (isSkuDic.FirstOrDefault().Value)
                                    {
                                        item.ItemCode = Code.NoInventory;
                                        item.ItemCodeMsg = Code.NoInventory.GetDisplayName();
                                        item.CartPrice = x.Price;

                                    }
                                    else
                                    {
                                        item.ItemCode = Code.SkuNoInventory;
                                        item.ItemCodeMsg = Code.SkuNoInventory.GetDisplayName();
                                        item.CartPrice = x.Price;

                                    }
                                }
                                else if (baseItem.FirstOrDefault().Quantity != 0 && item.Quantity != 0 && item.Quantity < x.Num)
                                {
                                    item.ItemCode = Code.InventoryLess;
                                    item.ItemCodeMsg = Code.InventoryLess.GetDisplayName();
                                    item.CartPrice = x.Price;

                                }
                                else if (item.Price < x.Price)
                                {
                                    item.ItemCode = Code.PriceChange;
                                    item.ItemCodeMsg = Code.PriceChange.GetDisplayName();
                                    item.CartPrice = x.Price;

                                }
                                else
                                {
                                    item.CartPrice = x.Price;
                                }
                            }
                            else
                            {
                                item = new ItemInCartModel
                                {
                                    ItemCode = Code.NoItem,
                                    ItemCodeMsg = Code.NoItem.GetDisplayName(),
                                    Num = x.Num,
                                    PropertiesName = x.PropertiesName
                                };
                            }
                        }
                        var spliteSupplier = new SpliteSupplier() { Items = cartItems, SupplierId = supplierId, SupplierName = items.First(i => i.SellerId == supplierId).SellerNick };
                        spliteSuppliers.Add(spliteSupplier);
                    }
                }
                spliteCarts.SpliteSuppliers = spliteSuppliers;
                spliteCarts.TotalCashCommission = spliteSuppliers.Sum(s => s.Items.Sum(i => i.CashCommission));
            }
            return spliteCarts;
        }


        public async Task<int> GetItemCount()
        {
            return await _cartRepository.GetByBuyerId(await _workContext.GetUserId()).CountAsync();
        }
    }
}
