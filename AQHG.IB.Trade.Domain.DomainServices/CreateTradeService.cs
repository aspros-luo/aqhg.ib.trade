using AQHG.IB.MessageModels.Item;
using AQHG.IB.Trade.Application.DTOs.BuildTrade;
using AQHG.IB.Trade.Application.DTOs.Trade;
using AQHG.IB.Trade.Domain.Trade;
using AQHG.IB.Trade.Repository.Interfaces;
using AQHG.IB.Trade.ServiceAgent;
using AQHG.IB.ValueObjects;
using AQHG.Infrastructure.Common.Core;
using AQHG.Infrastructure.Interfaces.Core;
using AutoMapper;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AQHG.IB.DTOs.Item;
using AQHG.IB.Trade.Application.DTOs;
using AQHG.IB.Trade.ServiceAgent.Interfaces;
using Newtonsoft.Json;

namespace AQHG.IB.Trade.Domain.DomainServices
{
    public class CreateTradeService : ICreateTradeService
    {
        private readonly ICommodityService _commodityService;
        private readonly ITradeRepository _tradeRepository;
        private readonly IWorkContext _workContext;
        private readonly IUserService _userService;
        private readonly IPromotionService _pormotionService;
        private readonly IShopService _shopService;
        public CreateTradeService(
            ICommodityService commodityService,
            ITradeRepository tradeRepository,
            IWorkContext workContext,
            IUserService userService, IPromotionService pormotionService, IShopService shopService)
        {
            _commodityService = commodityService;
            _tradeRepository = tradeRepository;
            _workContext = workContext;
            _userService = userService;
            _pormotionService = pormotionService;
            _shopService = shopService;
        }

        /// <summary>
        /// </summary>
        /// <param name="buildTrades"></param>
        /// <returns></returns>
        public async Task<SubmitResult> SplitBuildTrade(List<BuildTrade> buildTrades)
        {
            var userId = await _workContext.GetUserId();
            var itemSkus = await _commodityService.GetBySkuIds(buildTrades.Select(a => a.SkuId).ToList(), userId, true);
            if (itemSkus.Count < 1) return SubmitResult.Fail("未查询到库存信息");
            var sellerId = itemSkus.FirstOrDefault()?.SellerId;
            var splitBuildTrades = new List<SplitBuildTrade>();
            var resultItems = new List<BuildItem>();
            foreach (var buildTrade in buildTrades)
            {
                var item = itemSkus.FirstOrDefault(x => x.SkuId == buildTrade.SkuId);
                if (item == null) return SubmitResult.Fail("商品不存在");
                if (item.ItemQuantity < 1) return SubmitResult.Fail($"商品{item.ItemQuantity}暂无库存");
                if (item.SkuQuantity < 1) return SubmitResult.Fail($"商品{item.SkuId}暂无库存");
                if (item.ApproveStatus != ApproveStatus.Onsale) return SubmitResult.Fail($"商品{item.Title}已下架");
                if (item.SkuQuantity < buildTrade.Num) return SubmitResult.Fail($"商品{item.Title}库存不足");
                var buildItem = Mapper.Map<BuildItem>(item);
                buildItem.Num = buildTrade.Num;
                resultItems.Add(buildItem);
            }
            if (resultItems.Count > 0)
            {
                var splitBuildTrade = new SplitBuildTrade { Items = resultItems };
                var skuIds = new Dictionary<long, int>();
                foreach (var resultItem in resultItems)
                {
                    splitBuildTrade.TaxFee += resultItem.TaxFreePromise ? 0 : Math.Truncate(resultItem.Price * resultItem.Num * (resultItem.TaxRate / 10000m) * 100) / 100;
                    splitBuildTrade.TotalFee += resultItem.Price * resultItem.Num;
                    skuIds.Add(resultItem.SkuId, resultItem.Num);
                }
                //                var sellerInfo = await _userService.GetUser(sellerId.Value);
                splitBuildTrade.GlobalId = Guid.NewGuid().ToString();
                //                splitBuildTrade.ShopId = sellerInfo.ShopId;
                //                splitBuildTrade.ShopName = sellerInfo.Nick;
                splitBuildTrade.SellerId = sellerId.Value;
                splitBuildTrades.Add(splitBuildTrade);
            }

            return SubmitResult.Success(splitBuildTrades);
        }
        /// <summary>
        /// 创建交易 2018-07
        /// </summary>
        /// <param name="createTrade"></param>
        /// <returns></returns>
        public async Task<SubmitResult> CreateTrade(PostCreateTrade createTrade)
        {
            try
            {
                var buyerId = await _workContext.GetUserId();
                var userNick = await _workContext.GetUserNick();
                var trades = new List<Trade.Trade>();

                foreach (var splitTrade in createTrade.SplitTrades)
                {
                    if (await _tradeRepository.GetByGlobalId(buyerId, splitTrade.OuterTradeId).AnyAsync())
                    {
                        continue;
                    }
                    var tradeId = long.Parse((int)DateTime.UtcNow.Subtract(new DateTime(1970, 1, 1)).TotalSeconds + new Random().Next(10, 99).ToString() + (await _workContext.GetUserId()).ToString());

                    //优惠券信息
                    var promotions = new List<Promotion.Promotion>();
                    var promotionDtos =new List<PromotionDTO>();
                    if (splitTrade.Promotions.Count > 0)
                    {
                        splitTrade.Promotions.ForEach(p => p.UserId = buyerId);
                        promotionDtos = await _pormotionService.GetPromotions(splitTrade.Promotions);
                        if (promotionDtos.Any(p => !p.Success)) return SubmitResult.Fail("优惠券不可用");                       
                        promotions = Mapper.Map<List<Promotion.Promotion>>(promotionDtos);
                    }

                    var items = await _commodityService.GetBySkuIds(splitTrade.Items.Select(x => x.SkuId).ToList());
                    if (items.Count <= 0) return SubmitResult.Fail("商品信息不存在");
                    var orders = (from item in items let itemDto = splitTrade.Items.FirstOrDefault(x => x.SkuId == item.SkuId) where itemDto != null let orderDiscountFee = promotionDtos.Count > 0 ? (from promotionDto in promotionDtos from promotionItem in promotionDto.PromotionItems where promotionItem.ItemId == item.ItemId select promotionItem.PaidPromotionFee).Sum() : 0m select new Order(tradeId, item.ItemId, item.SkuId, item.CatId, item.BrandId, item.BrandName, item.OuterItemId, item.OuterSkuId, item.SellerId, item.SellerNick, buyerId, userNick, item.Title, item.PicUrl, item.Price, itemDto.Num, item.PropertiesName, item.TaxFreePromise ? 0 : item.TaxRate, item.PostFee, item.ShippingType, 0, orderDiscountFee)).ToList();

                    //                if (items.Any(x => x.TradeModel == TradeModel.Bonded))
                    //                {
                    //                    if (string.IsNullOrWhiteSpace(createTrade.TradeShippingAddress.IdentityId))
                    //                    {
                    //                        throw new ArgumentException("请填写清关信息");
                    //                    }
                    //                    if (orders.Sum(x => x.Price * x.Num + x.PostFee) >= 2000)
                    //                    {
                    //                        throw new ArgumentException("政策规定购买多件的总价不能超¥2000，请您分多次购买。");
                    //                    }
                    //                }
                    var shippingAddress = Mapper.Map<TradeShippingAddress>(createTrade.TradeShippingAddress);
                    //                    var contact = Mapper.Map<TradeContact>(createTrade.TradeContact);               
                    var shopId = items.FirstOrDefault().ShopId;
                    var shop = await _shopService.GetShopById(shopId);
                    var trade = new Trade.Trade(tradeId, buyerId, userNick, items.FirstOrDefault().TradeModel,
                        orders, shippingAddress,
                        shopId, shop.ShopName, splitTrade.OuterTradeId,
                        0, createTrade.OwnDelivery, promotions, splitTrade.Memo);
                    trades.Add(trade);
                }


                //finish to do（调用商品服务预扣库存）
                var skuInventorys = new List<SkuInventoryUpdateModel>();
                createTrade.SplitTrades.ForEach(splitTrade =>
                {
                    splitTrade.Items.ForEach(item =>
                    {
                        skuInventorys.Add(new SkuInventoryUpdateModel
                        {
                            Quantity = item.Num,
                            SkuId = item.SkuId,
                        });
                    });
                });
                var data = new ItemInventoryUpdateWithOrderModel
                {
                    Skus = skuInventorys,
                    InventoryAction = InventoryAction.Lock
                };

                var result = await _commodityService.UpdateInventory(data);
                if (!result.IsSuccess) throw new ArgumentException("预扣商品库存失败" + result.Message);
                //                var executeSequenceSuccess = true;
                //                var withholdQuantitySequenceErrorMsg = "";
                //                var withholdQuantitySequence = _busClient.ExecuteSequence(s => s
                //                .PublishAsync(data)
                //                .When<WithholdQuantityFailedModel, MessageContext>(
                //                    (failed, context) =>
                //                    {
                //                        executeSequenceSuccess = false;
                //                        withholdQuantitySequenceErrorMsg = failed.ErrorMsg;
                //                        return Task.FromResult(true);
                //                    }, it => it.AbortsExecution())
                //                .Complete<WithholdQuantitySuccessedModel>());
                //                await withholdQuantitySequence.Task;
                //                if (!executeSequenceSuccess)
                //                {
                //                    //                await _busClient.PublishAsync(new OperationLogModel { EntityId = "", CurrentUserId = buyerId, Memo = "预扣商品库存失败（创建交易时）", ErrorMsg = withholdQuantitySequenceErrorMsg });
                //                    throw new ArgumentException("预扣商品库存失败");
                //                }
                return SubmitResult.Success( trades);

            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message + e.StackTrace);
                throw;
            }
        }
    }
}
