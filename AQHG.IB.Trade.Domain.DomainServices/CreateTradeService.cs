using AQHG.Infrastructure.Common.Core;
using AQHG.Infrastructure.Interfaces.Core;
using AQHG.WL.Distribution.DTOs;
using AQHG.WL.Domain.ValueObjects;
using AQHG.WL.Fund.MessageModels;
using AQHG.WL.Item.MessageModels;
using AQHG.WL.Log.MessageModels;
using AQHG.IB.Trade.Application.DTOs;
using AQHG.IB.Trade.Application.DTOs.BuildTrade;
using AQHG.IB.Trade.Application.DTOs.Commission;
using AQHG.IB.Trade.Application.DTOs.Trade;
using AQHG.IB.Trade.Repository.Interfaces;
using AQHG.IB.Trade.ServiceAgent;
using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using RawRabbit;
using RawRabbit.Enrichers.MessageContext.Context;
using RawRabbit.Operations.MessageSequence;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AQHG.Domain.ValueObjects;
using Microsoft.Extensions.Options;

namespace AQHG.IB.Trade.Domain.DomainServices
{
    public class CreateTradeService : ICreateTradeService
    {
        private readonly ICommodityService _commodityService;
        private readonly ITradeRepository _tradeRepository;
        private readonly IFundService _fundService;
        private readonly IDistributionService _distributionService;
        private readonly IBusClient _busClient;
        private readonly IWorkContext _workContext;
        private readonly IUserService _userService;

        private readonly ConsulUserLvConfig _userLvConfig;
        public CreateTradeService(ICommodityService commodityService,
            ITradeRepository tradeRepository,
            IFundService fundService,
            IDistributionService distributionService,
            IBusClient busClient,
            IWorkContext workContext,
            IUserService userService,
            IOptionsSnapshot<ConsulUserLvConfig> userLvConfig)
        {
            _commodityService = commodityService;
            _tradeRepository = tradeRepository;
            _fundService = fundService;
            _distributionService = distributionService;
            _busClient = busClient;
            _workContext = workContext;
            _userService = userService;
            _userLvConfig = userLvConfig.Value;
        }

        public async Task<List<Trade.Trade>> Create(PostTradeDTO tradeDTO)
        {
            var buyerId = await _workContext.GetUserId();
            if (await _tradeRepository.GetByGlobalId(buyerId, tradeDTO.OuterTradeId).AnyAsync())
            {
                throw new ArgumentException("无效创建");
            }

            decimal cashBalance = tradeDTO.Commission, virtualBalance = tradeDTO.PurchaseAmount;
            var tradeModel = tradeDTO.Storages.FirstOrDefault().Items.FirstOrDefault().TradeModel;
            var trades = new List<Trade.Trade>();
            var userType = await _workContext.GetUserType();
            var userNick = await _workContext.GetUserNick();
            if (userType == UserType.Distributor)
            {
                if (cashBalance != 0 || virtualBalance != 0)
                {
                    //finish to do 调用用户服务判断余额密码是否正确（tradeDTO.BalancePassword）
                    //if (!await _userService.VerifyPayPwd(await _workContext.GetUserId(), tradeDTO.BalancePassword))
                    //{
                    //    throw new ArgumentException("支付密码错误");
                    //}

                    //finish to do 调用用户服务获取资金余额账户cashBalance/virtualBalance
                    var fundAccountDTO = await _fundService.GetFundAccount(buyerId);
                    if (cashBalance != 0 && fundAccountDTO.CashBalance != 0 && fundAccountDTO.CashBalance != cashBalance)
                    {
                        cashBalance = fundAccountDTO.CashBalance;
                    }
                    if (virtualBalance != 0 && fundAccountDTO.VirtualBalance != 0 && fundAccountDTO.VirtualBalance != virtualBalance)
                    {
                        virtualBalance = fundAccountDTO.VirtualBalance;
                    }
                }
            }
            else
            {
                cashBalance = virtualBalance = 0;
            }

            foreach (var storage in tradeDTO.Storages)
            {
                if (trades.Any(x => x.GlobalId == tradeDTO.OuterTradeId))
                {
                    continue;
                }
                var distributionShop = new DistributionShopDTO();
                if (userType == UserType.Distributor)
                {
                    distributionShop = await _distributionService.GetShopByUser(await _workContext.GetUserId());
                }
                else
                {
                    if (storage.ShopId == 0)
                        distributionShop = await _distributionService.GetShopByFans(await _workContext.GetUserId());
                    else
                        distributionShop = await _distributionService.GetShopById(storage.ShopId);
                }

                var tradeId = long.Parse(((Int32)(DateTime.UtcNow.Subtract(new DateTime(1970, 1, 1))).TotalSeconds).ToString() + new Random().Next(10, 99).ToString() + (await _workContext.GetUserId()).ToString());
                var orders = new List<Order>();
                var items = await _commodityService.GetBySkuIds(storage.Items.Select(x => x.SkuId).ToList(), distributionShop.UserId, true);
                foreach (var item in items)
                {
                    var itemDTO = storage.Items.FirstOrDefault(x => x.SkuId == item.SkuId);
                    if (item != null)
                    {
                        var order = new Order(tradeId, item.ItemId, item.SkuId, (int)item.CatId, (int)item.BrandId, item.OuterItemId, item.OuterSkuId, item.SellerId,
                            item.SellerNick, buyerId, userNick, item.Title, item.PicUrl, item.Price, itemDTO.Num,
                            item.PropertiesName, item.TaxRate, item.PostFee, item.ShippingType, item.CashCommission, item.VirtualCommission, itemDTO.InventoryId);
                        orders.Add(order);
                    }
                }

                if (items.Where(x => x.TradeModel == TradeModel.Bonded).Any())
                {
                    if (string.IsNullOrWhiteSpace(tradeDTO.TradeShippingAddress.IdentityId))
                    {
                        throw new ArgumentException("请填写清关信息");
                    }
                    if (orders.Sum(x => x.Price * x.Num + x.PostFee) >= 2000)
                    {
                        throw new ArgumentException("政策规定购买多件的总价不能超¥2000，请您分多次购买。");
                    }
                }

                var shippingAddress = Mapper.Map<TradeShippingAddress>(tradeDTO.TradeShippingAddress);
                var trade = new Trade.Trade(tradeId, buyerId, userNick, tradeModel, orders,
                    shippingAddress, distributionShop.ShopId, distributionShop.ShopName, cashBalance,
                    virtualBalance, tradeDTO.OuterTradeId, distributionShop.UserId, storage.StoreId, tradeDTO.OwnDelivery);
                if (cashBalance <= 0)
                    cashBalance = 0;
                if (virtualBalance <= 0)
                    virtualBalance = 0;
                trades.Add(trade);
            }

            //finish to do（调用商品服务预扣库存）
            var skuInventorys = new List<SkuInventoryUpdateModel>();
            tradeDTO.Storages.ForEach(storage =>
            {
                storage.Items.ForEach(item =>
                {
                    skuInventorys.Add(new SkuInventoryUpdateModel
                    {
                        Quantity = item.Num,
                        SkuId = item.SkuId,
                    });
                });
            });
            var executeSequenceSuccess = true;
            var withholdQuantitySequenceErrorMsg = "";
            var withholdQuantitySequence = _busClient.ExecuteSequence(s => s
            .PublishAsync(new ItemInventoryUpdateWithOrderModel
            {
                Skus = skuInventorys,
                InventoryAction = InventoryAction.Lock
            })
            .When<WithholdQuantityFailedModel, MessageContext>(
                (failed, context) =>
                {
                    executeSequenceSuccess = false;
                    withholdQuantitySequenceErrorMsg = failed.ErrorMsg;
                    return Task.FromResult(true);
                }, it => it.AbortsExecution())
            .Complete<WithholdQuantitySuccessedModel>());
            await withholdQuantitySequence.Task;
            if (!executeSequenceSuccess)
            {
                await _busClient.PublishAsync(new OperationLogModel { EntityId = "", CurrentUserId = buyerId, Memo = "预扣商品库存失败（创建交易时）", ErrorMsg = withholdQuantitySequenceErrorMsg });
                throw new ArgumentException("预扣商品库存失败");
            }

            return trades;
        }

        public async Task Created(Trade.Trade trade)
        {
            var buyerId = await _workContext.GetUserId();
            //finish to do 实际扣除可用现金余额/可用虚拟余额trade.CashBalanceFee/trade.VirtualBalanceFee，并产生分销商的余额扣减明细
        }

        /// <summary>
        /// 拆分交易/订单
        /// </summary>
        public async Task<List<StorageDTO>> SplitTrades(List<PostItemTradeWithSplitDTO> itemDTOs, int supplierId = 0)
        {
            var storages = new List<StorageDTO>();
            var resultItems = new List<ItemTradeDTO>();
            var tradeModel = itemDTOs.FirstOrDefault().TradeModel;
            var itemSkus = await _commodityService.GetInventoryBySkuIds(itemDTOs.Select(a => a.SkuId).ToList());
            if (itemSkus.Count < 1) throw new ArgumentException("未查询到库存信息");

            //            var stockItems = await _storageService.Get(string.Join(",", itemDTOs.Select(x => x.ProductNo).ToList()), tradeModel);
            //            if (supplierId != 0)
            //            {
            //                stockItems = stockItems.Where(x => x.SupplierId == supplierId).ToList();
            //            }
            //            if (stockItems.Count < 1)
            //            {
            //                throw new ArgumentException("未查询到库存信息");
            //            }

            //            var stocks = stockItems.GroupBy(x => x.StoreId).Select(x => x.Key).ToList();
            itemDTOs.ForEach(itemDTO =>
            {
                var num = itemDTO.Num;
                //                var items = stockItems.Where(x => x.ProductNo == itemDTO.ProductNo && x.TradeModel == tradeModel).ToList();
                var items = itemSkus.Where(x => x.SkuId == itemDTO.SkuId).ToList();
                foreach (var item in items)
                {
                    if (item.Quantity < 1)
                    {
                        continue;
                    }
                    if (itemDTO.PropertiesName.Split(';').FirstOrDefault().Split(':').Count() > 2)
                    {
                        var propertiesName = string.Join(";", itemDTO.PropertiesName.Split(';').Select(t =>
                        {
                            if (t.Contains(":"))
                            {
                                var pvInfo = t.Split(':');
                                return $"{pvInfo[2]}:{pvInfo[3]}";
                            }
                            return "";
                        }).Where(f => !string.IsNullOrWhiteSpace(f)));
                        itemDTO.PropertiesName = propertiesName;
                    }
                    if (itemDTO.TradeModel == TradeModel.General)
                    {
                        itemDTO.TaxRate = 0;
                    }
                    var itemTradeDTO = Mapper.Map<ItemTradeDTO>(itemDTO);
                    if (item.Quantity >= num)
                    {
                        itemTradeDTO.Num = num;
                        resultItems.Add(itemTradeDTO);
                        break;
                    }
                    else
                    {
                        num = num - item.Quantity;
                        if (num < 1)
                        {
                            break;
                        }
                        itemTradeDTO.Num = item.Quantity;
                        resultItems.Add(itemTradeDTO);
                    }
                }
                if (resultItems.Where(x => x.SkuId == itemDTO.SkuId).Sum(x => x.Num) != itemDTO.Num)
                {
                    throw new ArgumentException("库存不足");
                }
            });


            var shopId = resultItems.LastOrDefault()?.ShopId ?? 0;
            storages.Add(new StorageDTO
            {
                Items = resultItems,
                ShopId = shopId,
                StoreId = 0,
                StoreName = "",
            });
            //            stocks.ForEach(stockId =>
            //            {
            //                //var items = resultItems.Where(x => x.StoreId == stockId).ToList();
            //                //var shopIds = items.GroupBy(x => x.ShopId).Select(x => x.Key).ToList();
            //                //shopIds.ForEach(shopId => 
            //                //{
            //                //    storages.Add(new StorageDTO
            //                //    {
            //                //        Items = items,
            //                //        ShopId = shopId,
            //                //        StoreId = stockId,
            //                //        StoreName = $"爱琴嗨购{stockId}号仓",
            //                //    });
            //                //});
            //                var items = resultItems.Where(x => x.StoreId == stockId).ToList();
            //                var shopId = items.LastOrDefault()?.ShopId ?? 0;
            //                storages.Add(new StorageDTO
            //                {
            //                    Items = items,
            //                    ShopId = shopId,
            //                    StoreId = stockId,
            //                    StoreName = $"爱琴嗨购{stockId}号仓",
            //                });
            //            });
            return storages;
        }


        /// <summary>
        /// 拆分订单 2018-07
        /// 2019-01-03
        /// </summary>
        /// <param name="buildTrades"></param>
        /// <returns></returns>
        public async Task<SubmitResult> SplitBuildTrade(List<BuildTrade> buildTrades)
        {
            var userId = await _workContext.GetUserId();
            //            var userType = await _workContext.GetUserType();

            var sellerIds = buildTrades.GroupBy(a => a.SellerId).Select(a => a.Key).ToList();
            var itemSkus = await _commodityService.GetBySkuIds(buildTrades.Select(a => a.SkuId).ToList(), userId, true);
            if (itemSkus.Count < 1) return SubmitResult.Fail("未查询到库存信息");

            var tradeModels = itemSkus.GroupBy(i => i.TradeModel).Select(x => x.Key).ToList();

            var splitBuildTrades = new List<SplitBuildTrade>();
            foreach (var tradeModel in tradeModels)
            {
                foreach (var sellerId in sellerIds)
                {
                    var resultItems = new List<BuildItem>();
                    foreach (var buildTrade in buildTrades)
                    {
                        if (tradeModel == buildTrade.TradeModel && sellerId == buildTrade.SellerId)
                        {
                            var item = itemSkus.FirstOrDefault(x => x.SkuId == buildTrade.SkuId);
                            if (item == null) return SubmitResult.Fail("商品不存在");
                            if (item.Quantity < 1) return SubmitResult.Fail($"商品{item.SkuId}暂无库存");
                            if (item.ApproveStatus != ApproveStatus.Onsale) return SubmitResult.Fail($"商品{item.Title}已下架");
                            if (item.Quantity < buildTrade.Num) return SubmitResult.Fail($"商品{item.Title}库存不足");
                            if (buildTrade.TradeModel == TradeModel.General)
                            {
                                buildTrade.TaxRate = 0;
                            }
                            var buildItem = Mapper.Map<BuildItem>(item);
                            buildItem.Num = buildTrade.Num;
                            buildItem.ItemFirstOrderCommission = 0;
                            buildItem.CashCommission = buildItem.IsFenxiao ? item.Price * JsonConvert.DeserializeObject<Dictionary<string, int>>(item.CommissionRate)["1"] / 100m * JsonConvert.DeserializeObject<Dictionary<string, int>>(_userLvConfig.UserCommissionRate)["1"] / 100m : 0;
                            resultItems.Add(buildItem);
                        }
                    }
                    if (resultItems.Count > 0)
                    {
                        var splitBuildTrade = new SplitBuildTrade { Items = resultItems };
                        var skuIds = new Dictionary<long, int>();
                        foreach (var resultItem in resultItems)
                        {
                            decimal allCommission = 0;
                            splitBuildTrade.TaxFee += resultItem.TaxFreePromise ? 0 : Math.Truncate(resultItem.Price * resultItem.Num * (resultItem.TaxRate / 10000m) * 100) / 100;
                            splitBuildTrade.TotalFee += resultItem.Price * resultItem.Num;
                            splitBuildTrade.FirstOrderCommission += allCommission;
                            skuIds.Add(resultItem.SkuId, resultItem.Num);
                            //                            var items = await _commodityService.GetBySkuIds(skuIds.Keys.ToList(), userId, true);
                        }
                        splitBuildTrade.Commission = resultItems.Sum(x => x.CashCommission * skuIds[x.SkuId]);
                        //todo 获取供应商店铺信息
                        //                        var shopInfo = await _distributionService.GetShopByUser(sellerId);
                        var sellerInfo = await _userService.GetUser(sellerId);
                        splitBuildTrade.GlobalId = Guid.NewGuid().ToString();
                        splitBuildTrade.ShopId = sellerInfo.ShopId;
                        splitBuildTrade.ShopName = sellerInfo.Nick;
                        splitBuildTrade.SellerId = sellerId;
                        splitBuildTrade.SellerNick = resultItems.First(i => i.SellerId == sellerId).SellerNick ?? "";
                        splitBuildTrades.Add(splitBuildTrade);
                    }
                }
            }
            return SubmitResult.Success(splitBuildTrades);
        }
        /// <summary>
        /// 创建交易 2018-07
        /// </summary>
        /// <param name="createTrade"></param>
        /// <returns></returns>
        public async Task<List<Trade.Trade>> CreateTrade(PostCreateTrade createTrade)
        {
            var buyerId = await _workContext.GetUserId();
            var userNick = await _workContext.GetUserNick();
            var buyerUserType = await _workContext.GetUserType();

            var trades = new List<Trade.Trade>();

            foreach (var splitTrade in createTrade.SplitTrades)
            {
                if (await _tradeRepository.GetByGlobalId(buyerId, splitTrade.OuterTradeId).AnyAsync())
                {
                    continue;
                }

                var tradeId = long.Parse((int)DateTime.UtcNow.Subtract(new DateTime(1970, 1, 1)).TotalSeconds + new Random().Next(10, 99).ToString() + (await _workContext.GetUserId()).ToString());

                //                var userInfo = await _userService.GetUser(splitTrade.DistributorId);
                //                if (userInfo == null) throw new ArgumentException("店铺信息不存在");

                var items = await _commodityService.GetBySkuIds(splitTrade.Items.Select(x => x.SkuId).ToList(), splitTrade.DistributorId, true);
                if (items.Count <= 0) throw new ArgumentException("商品信息不存在");

                //获取用户利益链路关系对象
                var userCommission = await _userService.GetUserCommission(buyerId);
                if (string.IsNullOrEmpty(userCommission.InviteInterests)) throw new ArgumentException("用户利益链路不存在");
                var commisionUsers = userCommission.InviteInterests.Split('|').Where(a => !string.IsNullOrEmpty(a.Trim())).ToList();

                var tradeCommissionDetails = new List<CommissionDetail>();
                var orders = new List<Order>();
                foreach (var item in items)
                {
                    var itemDto = splitTrade.Items.FirstOrDefault(x => x.SkuId == item.SkuId);
                    if (itemDto != null)
                    {
                        var orderCommissionDetails = new List<CommissionDetail>();

                        var itemCommissionRate = JsonConvert.DeserializeObject<Dictionary<string, long>>(item.CommissionRate);
                        var userLvCommissionRate = JsonConvert.DeserializeObject<Dictionary<string, long>>(_userLvConfig.UserCommissionRate);
                        var profits = item.Price - item.EventPrice - (item.Price * itemCommissionRate["1"] / 100m);//剩余利润空间
                        for (var i = 0; i < commisionUsers.Count; i++)
                        {
                            var commissionUser = await _userService.GetUser(long.Parse(commisionUsers[i]));
                            orderCommissionDetails.Add(new CommissionDetail(
                                long.Parse(commisionUsers[i]),
                                commissionUser.UserType,
                                itemCommissionRate[(i + 1).ToString()],
                                i == 0
                                ? item.Price * itemCommissionRate["1"] / 100m * itemDto.Num * userLvCommissionRate["1"] / 100m
                                : profits * itemDto.Num * userLvCommissionRate[(i + 1).ToString()] / 100m,
                                i + 1,
                                item.IsFenxiao)
                            );
                            if (tradeCommissionDetails.All(a => a.UserId != long.Parse(commisionUsers[i])))
                            {
                                tradeCommissionDetails.Add(new CommissionDetail(
                                long.Parse(commisionUsers[i]),
                                commissionUser.UserType,
                                itemCommissionRate[(i + 1).ToString()],
                                i == 0
                                ? item.Price * itemCommissionRate["1"] / 100m * itemDto.Num * userLvCommissionRate["1"] / 100m
                                : profits * itemDto.Num * userLvCommissionRate[(i + 1).ToString()] / 100m,
                                i + 1,
                                item.IsFenxiao)
                                );
                            }
                            else
                            {
                                tradeCommissionDetails.FirstOrDefault(a => a.UserId == long.Parse(commisionUsers[i])).Commission += i == 0
                                    ? item.Price * itemCommissionRate["1"] / 100m * itemDto.Num * userLvCommissionRate["1"] / 100m
                                    : profits * itemDto.Num * userLvCommissionRate[(i + 1).ToString()] / 100m;
                            }
                        }
                        var allCommission = 0;
                        var order = new Order(tradeId, item.ItemId, item.SkuId, (int)item.CatId, (int)item.BrandId, item.OuterItemId, item.OuterSkuId, item.SellerId,
                            item.SellerNick, buyerId, userNick, item.Title, item.PicUrl, item.Price, itemDto.Num,
                            item.PropertiesName, item.TaxFreePromise ? 0 : item.TaxRate, item.PostFee, item.ShippingType, item.Price * itemCommissionRate["1"] / 100m * itemDto.Num * userLvCommissionRate["1"] / 100m, 0, 0,
                            item.CommissionRate, JsonConvert.SerializeObject(orderCommissionDetails), allCommission);
                        orders.Add(order);
                    }
                }

                if (items.Any(x => x.TradeModel == TradeModel.Bonded))
                {
                    if (string.IsNullOrWhiteSpace(createTrade.TradeShippingAddress.IdentityId))
                    {
                        throw new ArgumentException("请填写清关信息");
                    }
                    if (orders.Sum(x => x.Price * x.Num + x.PostFee) >= 2000)
                    {
                        throw new ArgumentException("政策规定购买多件的总价不能超¥2000，请您分多次购买。");
                    }
                }

                var shippingAddress = Mapper.Map<TradeShippingAddress>(createTrade.TradeShippingAddress);
                var trade = new Trade.Trade(tradeId, buyerId, userNick, items.FirstOrDefault().TradeModel, orders,
                    shippingAddress, splitTrade.ShopId, splitTrade.ShopName, 0,
                    0, splitTrade.OuterTradeId, splitTrade.DistributorId, 0, createTrade.OwnDelivery,
                    userCommission.InviteInterests, userCommission.InviteInterestType, JsonConvert.SerializeObject(tradeCommissionDetails),
                    splitTrade.Memo);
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
            var executeSequenceSuccess = true;
            var withholdQuantitySequenceErrorMsg = "";
            var withholdQuantitySequence = _busClient.ExecuteSequence(s => s
            .PublishAsync(new ItemInventoryUpdateWithOrderModel
            {
                Skus = skuInventorys,
                InventoryAction = InventoryAction.Lock
            })
            .When<WithholdQuantityFailedModel, MessageContext>(
                (failed, context) =>
                {
                    executeSequenceSuccess = false;
                    withholdQuantitySequenceErrorMsg = failed.ErrorMsg;
                    return Task.FromResult(true);
                }, it => it.AbortsExecution())
            .Complete<WithholdQuantitySuccessedModel>());
            await withholdQuantitySequence.Task;
            if (!executeSequenceSuccess)
            {
                await _busClient.PublishAsync(new OperationLogModel { EntityId = "", CurrentUserId = buyerId, Memo = "预扣商品库存失败（创建交易时）", ErrorMsg = withholdQuantitySequenceErrorMsg });
                throw new ArgumentException("预扣商品库存失败");
            }
            return trades;
        }
    }
}
