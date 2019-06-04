using AQHG.IB.Trade.Application.DTOs;
using AQHG.IB.Trade.Application.DTOs.BuildTrade;
using AQHG.IB.Trade.Application.DTOs.Trade;
using AQHG.IB.Trade.Application.Interfaces;
using AQHG.IB.Trade.Domain.DomainServices;
using AQHG.IB.Trade.Domain.ValueObjects;
using AQHG.IB.Trade.Repository.Interfaces;
using AQHG.IB.Trade.ServiceAgent;
using AQHG.IB.ValueObjects;
using AQHG.Infrastructure.Common.Core;
using AQHG.Infrastructure.Interfaces.Core;
using AutoMapper;
using Microsoft.EntityFrameworkCore;
using RawRabbit;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AQHG.IB.DTOs.Trade;
using AQHG.IB.Trade.Application.DTOs.Promotion;
using AQHG.IB.Trade.Application.DTOs.Purchase;
using AQHG.IB.Trade.Domain;
using AQHG.IB.Trade.Domain.Purchase;
using AQHG.IB.Trade.ServiceAgent.Interfaces;
using Newtonsoft.Json;

namespace AQHG.IB.Trade.Application.Services
{
    public class TradeService : ITradeService
    {
        private readonly ICommodityService _commodityService;
        private readonly ITradeRepository _tradeRepository;
        private readonly ICreateTradeService _createTradeService;
        private readonly ITradeOperateService _tradeOperateService;
        private readonly ICartRepository _cartRepository;
        private readonly IBusClient _busClient;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IWorkContext _workContext;
        private readonly ILogisticsService _logisticsService;
        private readonly IPurchaseCartRepository _purchaseCartRepository;
        private readonly IPurchaseRepository _purchaseRepository;
        private readonly IUserService _userService;
        private readonly IPromotionService _promotionService;

        public TradeService(IUnitOfWork unitOfWork,
            ITradeRepository tradeRepository,
            ICommodityService commodityService,
            ICreateTradeService createTradeService,
            ITradeOperateService tradeOperateService,
            ICartRepository cartRepository,
            IBusClient busClient,
            IWorkContext workContext,
            ILogisticsService logisticsService,
            IPurchaseCartRepository purchaseCartRepository,
            IPurchaseRepository purchaseRepository, 
            IUserService userService,
            IPromotionService promotionService)
        {
            _unitOfWork = unitOfWork;
            _commodityService = commodityService;
            _tradeRepository = tradeRepository;
            _createTradeService = createTradeService;
            _tradeOperateService = tradeOperateService;
            _cartRepository = cartRepository;
            _workContext = workContext;
            _logisticsService = logisticsService;
            _purchaseCartRepository = purchaseCartRepository;
            _purchaseRepository = purchaseRepository;
            _userService = userService;
            _promotionService = promotionService;
            _busClient = busClient;
        }

        #region 交易操作

        /// <summary>
        /// 构建交易 2018-07
        /// </summary>
        /// <param name="buildTrades"></param>
        /// <returns></returns>
        public async Task<SubmitResult> BuildTrade(List<BuildTrade> buildTrades)
        {
            var splitBuildTrade = new BuildTradeDTO();
            var splitResult = await _createTradeService.SplitBuildTrade(buildTrades);
            if (!splitResult.IsSuccess) return SubmitResult.Fail(splitResult.Message);
            splitBuildTrade.BuildTrades = (List<SplitBuildTrade>)splitResult.Data;

            foreach (var trade in splitBuildTrade.BuildTrades)
            {
                splitBuildTrade.AllTotalFee += trade.TotalFee;
                splitBuildTrade.TotalPostFee += trade.PostFee;
                splitBuildTrade.TotalTaxFee += trade.TaxFee;
            }
            return SubmitResult.Success(splitBuildTrade);
        }
        /// <summary>
        /// 提交订单 2018-07
        /// </summary>
        /// <param name="createTrade"></param>
        /// <returns></returns>
        public async Task<SubmitResult> CreateTrade(PostCreateTrade createTrade)
        {
            var buyerId = await _workContext.GetUserId();
            var shopId = await _workContext.Get<long>("shop_id");
            var tradeIds = new List<long>();
            var result = await _createTradeService.CreateTrade(createTrade);
            if(!result.IsSuccess) return SubmitResult.Fail(result.Message);
            var trades = (List<Domain.Trade.Trade>)result.Data;
            foreach (var trade in trades)
            {
                tradeIds.Add(trade.Id);
                await _unitOfWork.RegisterNew(trade);
            }
            try
            {
                if (await _unitOfWork.CommitAsync())
                {
                    //确认优惠券使用
                    foreach (var trade in trades)
                    {
                        if (trade.Promotions.Count <= 0) continue;
                        var confirmPromotins = trade.Promotions.Select(promotion => new ConfirmPromotionDTO
                        {
                            UserId = trade.BuyerId,
                            ShopId = trade.ShopId,
                            CouponId = promotion.PromotionId.ToString(),
                            UsedTime = trade.GmtCreated,
                            UsedValue = promotion.PromotionAmount,
                            TradeNo = trade.TradeId,
                            PayNo = ""
                        }).ToList();
                        Console.WriteLine(JsonConvert.SerializeObject(confirmPromotins));
                        await _promotionService.ConfirmPromotions(confirmPromotins);
                    }
                    var totalAmount = trades.Sum(trade => trade.Payment);
                    if (createTrade.IsFromCart)
                    {
                        var skuIds = new List<long>();
                        createTrade.SplitTrades.ForEach(splitTrade =>
                        {
                            splitTrade.Items.ForEach(item => skuIds.Add(item.SkuId));
                        });
                        var carts = await _cartRepository.GetBySkuIds(buyerId, skuIds, shopId).ToListAsync();
                        if (carts.Count > 0)
                        {
                            await _unitOfWork.RegisterRangeDeleted(carts);
                            await _unitOfWork.CommitAsync();
                        }
                    }
                    return SubmitResult.Success(new PayTradeDTO { TradeIds = string.Join(",", tradeIds), Title = trades.FirstOrDefault().Title, TotalAmount = totalAmount });
                }
                foreach (var trade in trades)
                {
                    await _commodityService.UpdateInventory(trade.ReductionBanlanceAndQuantity());
                }
                return SubmitResult.Fail("创建交易失败");
            }
            catch (Exception ex)
            {
                trades.ForEach(async x =>
                {
                    await _commodityService.UpdateInventory(x.ReductionBanlanceAndQuantity());
                });
                return SubmitResult.Fail("创建交易异常"+ex.Message);
            }
        }

        public async Task<SubmitResult> Cancel(long tradeId)
        {
            var userId = await _workContext.GetUserId();
            var trade = await _tradeRepository.GetByBuyer(userId, tradeId).Include(x => x.Orders).Include(x=>x.Promotions).FirstOrDefaultAsync();
            if (trade != null)
            {
                try
                {
                    trade.Cancel();
                    //还原库存
                    var result = await _commodityService.UpdateInventory(trade.ReductionBanlanceAndQuantity());
                    if (!result.IsSuccess) return SubmitResult.Fail(result.Message);
//                    //还原优惠券
//                    if (trade.Promotions.Count > 0)
//                    {
//                        var unlockPromotons= trade.Promotions.Select(promotion => new UnlockPromotionDTO() {CouponId = promotion.PromotionId.ToString(), UserId = trade.BuyerId}).ToList();
//                        await _pormotionService.UnlockPromotion(unlockPromotons);
//                    }
                    await _unitOfWork.RegisterDirty(trade);
                    if (!await _unitOfWork.CommitAsync()) return SubmitResult.Fail(result.Message);
                    return SubmitResult.Success();
                }
                catch (Exception ex)
                {
                    return SubmitResult.Fail($"取消交易失败: {ex.Message}");
                }

            }
            return SubmitResult.Fail("交易数据不存在");
        }

        public async Task<SubmitResult> Delete(long tradeId)
        {
            var trade = await _tradeRepository.GetByBuyer(await _workContext.GetUserId(), tradeId).Include(x => x.Orders).FirstOrDefaultAsync();
            if (trade != null)
            {
                if (trade.Delete(await _workContext.GetUserId()))
                {
                    await _unitOfWork.RegisterDirty(trade);
                    return await _unitOfWork.CommitAsync() ? SubmitResult.Success() :
                    SubmitResult.Fail("关闭交易失败");
                }
                return SubmitResult.Fail("交易数据禁止删除");
            }
            return SubmitResult.Fail("交易数据不存在");
        }

        public async Task<SubmitResult> ConfirmDelivery(long tradeId, string orderIds, bool isPartCosign, string shipingNo, string logisticsCompany, ShippingType shippingType)
        {
            var trade = await _tradeRepository.Get(tradeId).Include(x => x.Orders).FirstOrDefaultAsync();
            if (trade != null)
            {
                try
                {
                    trade.ConfirmDelivery(orderIds, isPartCosign, shipingNo, logisticsCompany, shippingType);
                    //await trade.ConfirmDeliveryed();
                    await _unitOfWork.RegisterDirty(trade);
                    await _unitOfWork.CommitAsync();
                }
                catch (Exception ex)
                {
                    //                    await _busClient.PublishAsync(new OperationLogModel { EntityId = trade.Id.ToString(), CurrentUserId = await _workContext.GetUserId(), Memo = "出现异常（确认发货时）", ErrorMsg = ex.Message });
                    return SubmitResult.Fail($"确认发货失败: {ex.Message}");
                }
                return SubmitResult.Success();
            }
            return SubmitResult.Fail("交易数据不存在");
        }

        public async Task<SubmitResult> AddTradeAddress(long addressId, long tradeId, string receiverName, string state, string city, string district,
            string address, string zip, string mobile, string phone, string identityId)
        {
            var sellerId = await _workContext.GetUserId();
            var trade =
                await _tradeRepository.GetBySeller(sellerId, tradeId)
                    .Include(t => t.ShippingAddress)
                    .FirstOrDefaultAsync();
            if (trade == null) return SubmitResult.Fail("订单数据不存在");
            trade.AddAddress(addressId, receiverName, state, city, district, address, zip, mobile, phone, identityId);
            await _unitOfWork.RegisterDirty(trade);
            if (await _unitOfWork.CommitAsync()) return SubmitResult.Success();
            return SubmitResult.Fail("添加地址失败，请稍后再试");
        }
        public async Task<SubmitResult> ConfirmGoods(long tradeId)
        {
            var trade = await _tradeRepository.GetByBuyer(await _workContext.GetUserId(), tradeId).Include(x => x.Orders).FirstOrDefaultAsync();
            if (trade == null) return SubmitResult.Fail("交易数据不存在");
            try
            {
                trade.ConfirmGoods();
                await trade.SettleAmount();
                await _unitOfWork.RegisterDirty(trade);
                if (!await _unitOfWork.CommitAsync()) return SubmitResult.Fail("确认收货失败");
                return SubmitResult.Success();
            }
            catch (Exception ex)
            {
                //                await _busClient.PublishAsync(new OperationLogModel { EntityId = trade.Id.ToString(), CurrentUserId = await _workContext.GetUserId(), Memo = "出现异常（确认收货时）", ErrorMsg = ex.StackTrace });
                return SubmitResult.Fail($"确认收货失败: {ex.Message}");
            }
        }

        public async Task<SubmitResult> AdjustedAmount(long tradeId, decimal adjustFee, string postFee)
        {
            var trade = await _tradeRepository.GetBySeller(await _workContext.GetUserId(), tradeId).Include(x => x.Orders).FirstOrDefaultAsync();
            if (trade != null)
            {
                trade.AdjustedAmount(adjustFee, postFee);
                await _unitOfWork.RegisterDirty(trade);
                return await _unitOfWork.CommitAsync() ? SubmitResult.Success(Mapper.Map<TradeAdjustedDTO>(trade)) :
                    SubmitResult.Fail("调价失败");
            }
            return SubmitResult.Fail("数据不存在");
        }

        public async Task<SubmitResult> PaySuccessed(List<long> tradeIds, AQHG.Domain.ValueObjects.PayType payType, string payNo, DateTime payTime, decimal totalAmount)
        {
            var trades = await _tradeRepository.Get(tradeIds).Include(x => x.Orders).Include(x => x.ShippingAddress).Include(x=>x.Promotions).ToListAsync();
            if (trades.Count > 0)
            {
                foreach (var trade in trades)
                {
                    trade.PayWithSuccessed(payType, payNo, payTime, totalAmount);
                    //扣减库存
                    await _commodityService.UpdateInventory(trade.ReductionBanlanceAndQuantity(InventoryAction.Reduce));
                    //创建商家采购清单
                    await trade.CreatePurcharesCart();
                    //增加商品销售量
                    trade.Orders.ForEach(async o =>
                    {
                        await _commodityService.UpdateSoldQuantity(o.ItemId, o.Num);
                    });
//                    if (trade.Promotions.Count > 0)
//                    {
//                        var confirmPromotins= trade.Promotions.Select(promotion => new ConfirmPromotionDTO
//                        {
//                            UserId = trade.BuyerId, ShopId = trade.ShopId, CouponId = promotion.PromotionId.ToString(), UsedTime = trade.GmtCreated, UsedValue = promotion.PromotionAmount, TradeNo = trade.TradeId, PayNo = trade.PayNo
//                        }).ToList();
//                        //确认优惠券使用
//                        await _pormotionService.ConfirmPromotions(confirmPromotins);
//                    }

                    await _unitOfWork.RegisterDirty(trade);
                }
                if (await _unitOfWork.CommitAsync())
                {
                    foreach (var trade in trades)
                    {
                        //                        await trade.CreateLogisticsOrder();
                        await _logisticsService.CreateLogisticsOrder(trade.CreateLogisticsOrderData());
                    }
                    return SubmitResult.Success();
                }
                else
                {
                    SubmitResult.Fail("支付成功回调交易失败：保存数据失败");
                }
            }
            return SubmitResult.Fail("交易数据不存在");
        }

        public async Task<SubmitResult> ModifyAddress(long tradeId, string receiverName, string state, string city, string district,
            string address, string zip, string mobile, string phone, string identityId)
        {
            try
            {
                var trade = await _tradeRepository.Get(tradeId).Where(t => t.Status == TradeStatus.WaitSellerSendGoods).Include(t => t.ShippingAddress).FirstOrDefaultAsync();
                if (trade == null) return SubmitResult.Fail("订单信息不存在!");
                trade.ShippingAddress.ModifyAddress(receiverName, state, city, district, address, zip, mobile, phone, identityId);
                await _unitOfWork.RegisterDirty(trade);
                return await _unitOfWork.CommitAsync() ? SubmitResult.Success() : SubmitResult.Fail("修改地址失败");
            }
            catch (Exception e)
            {
                return SubmitResult.Fail(e.Message);
            }
        }

        #endregion

        #region 交易显示

        public async Task<PagingResult<TradeDTO>> GetTrades(TradeTabCode tradeTabCode, int pageIndex, int pageSize)
        {
            var pagingParams = new PagingParams(pageIndex, pageSize);
            var userId = await _workContext.GetUserId();
            var userType = await _workContext.Get<UserType>("role");
            var query = _tradeRepository.GetByBuyer(userId, tradeTabCode);
            var trades = await query.Include(x => x.Orders).OrderByDescending(x => x.GmtCreated).Skip(pagingParams.Skip).Take(pagingParams.PageSize).ToListAsync();
            var totalCount = await query.CountAsync();

            var tradeDTOs = Mapper.Map<List<TradeDTO>>(trades);
            tradeDTOs.ForEach(x =>
            {
                x.IsBought = userId == x.BuyerId;
                var isRefunding = x.Orders.Any(o => o.OrderRefundStatus == OrderRefundStatus.Refunding);
                x.TradeOperate = _tradeOperateService.GetTradeOperate(x.TradeStatus, userId, userType, x.BuyerId, isRefunding, x.OwnDelivery, x.TradeId);
            });
            return new PagingResult<TradeDTO>(tradeDTOs, totalCount, pagingParams.PageSize);
        }

        public async Task<TradeDetailDTO> GetTradeDetail(long tradeId)
        {
            var userId = await _workContext.GetUserId();
            var userType = await _workContext.Get<UserType>("role");
            var query = _tradeRepository.GetByBuyer(userId, tradeId);
            //            if (userType == UserType.Distributor || userType == UserType.Mentor)
            //            {
            //                query = _tradeRepository.GetByDistributor(userId, tradeId);
            //            }
            var trade = await query.Include(x => x.Orders).Include(x => x.ShippingAddress).Include(x => x.Contact).Include(x=>x.Promotions).FirstOrDefaultAsync();
            var dto = Mapper.Map<TradeDetailDTO>(trade);
            if (dto != null)
            {
                dto.IsBought = userId == dto.BuyerId;
                var isRefunding = trade.Orders.Any(o => o.RefundStatus == OrderRefundStatus.Refunding);
                dto.TradeOperate = _tradeOperateService.GetTradeOperate(dto.TradeStatus, userId, userType, dto.BuyerId, isRefunding, trade.OwnDelivery, dto.TradeId);
            }
            return dto;
        }

        public async Task<PagingResult<TradeSellerDTO>> GetTradesWithManager(long tradeId, string title, string outerTradeId, TradeTabCode tradeTabCode, TradeModel? tradeModel, DateTime startConsignTime, DateTime endConsignTime, DateTime startEndtime, DateTime endEndtime, int ownDelivery, int pageIndex, int pageSize)
        {
            var pagingParams = new PagingParams(pageIndex, pageSize);
            var query = _tradeRepository.GetByQuery(tradeTabCode, tradeId, title, outerTradeId, tradeModel, startConsignTime, endConsignTime, startEndtime, endEndtime, ownDelivery);
            var trades = await query.OrderByDescending(x => x.GmtCreated).Skip(pagingParams.Skip).Take(pagingParams.PageSize).ToListAsync();
            var totalCount = await query.CountAsync();

            var tradeDTOs = Mapper.Map<List<TradeSellerDTO>>(trades);
            return new PagingResult<TradeSellerDTO>(tradeDTOs, totalCount, pagingParams.PageSize);
        }

        public async Task<PagingResult<TradeSellerDTO>> GetTradesWithSeller(long tradeId, string title, string outerTradeId, TradeTabCode tradeTabCode, TradeModel? tradeModel, DateTime startConsignTime, DateTime endConsignTime, DateTime startEndtime, DateTime endEndtime, int ownDelivery, int pageIndex, int pageSize)
        {
            var pagingParams = new PagingParams(pageIndex, pageSize);
            var query = _tradeRepository.GetByQuery(tradeTabCode, tradeId, title, outerTradeId, tradeModel, startConsignTime, endConsignTime, startEndtime, endEndtime, ownDelivery, sellerId: await _workContext.GetUserId());
            var totalCount = await query.CountAsync();
            var trades = await query.Include(x => x.Orders).OrderByDescending(x => x.GmtCreated).Skip(pagingParams.Skip).Take(pagingParams.PageSize).ToListAsync();
            var tradeDTOs = Mapper.Map<List<TradeSellerDTO>>(trades);
            foreach (var tradeDto in tradeDTOs)
            {
                if (tradeTabCode == TradeTabCode.wait_sign || tradeTabCode == TradeTabCode.trade_successed)
                {
                    //                    tradeDto.Trace = await _logisticsService.GetTrace(tradeDto.TradeId);
                }
            }
            return new PagingResult<TradeSellerDTO>(tradeDTOs, totalCount, pagingParams.PageSize);
        }

        public async Task<TradeDetailSellerDTO> GetTradeDetailWithManager(long tradeId)
        {
            var trade = await _tradeRepository.Get(tradeId).Include(x => x.Orders).Include(x => x.ShippingAddress).FirstOrDefaultAsync();
            var tradeDTO = Mapper.Map<TradeDetailSellerDTO>(trade);
            if (trade.Status == TradeStatus.WaitBuyerConfirmGoods ||
                trade.Status == TradeStatus.SellerConsignedPart ||
                trade.Status == TradeStatus.TradeFinished)
            {
                //                tradeDTO.Trace=await _logisticsService.GetTrace(tradeId);
            }
            return tradeDTO;
        }

        public async Task<TradeDetailSellerDTO> GetTradeDetailWithSeller(long tradeId)
        {
            var trade = await _tradeRepository.GetBySeller(await _workContext.GetUserId(), tradeId).Include(x => x.Orders).Include(x => x.ShippingAddress).Include(x => x.Contact).FirstOrDefaultAsync();
            var tradeDTO = Mapper.Map<TradeDetailSellerDTO>(trade);
            return tradeDTO;
        }

        public async Task<OrderSimpleDTO> GetOrderDetail(long tradeId, long orderId)
        {
            var orderDTO = new OrderSimpleDTO();
            var trade = await _tradeRepository.Get(tradeId).Include(x => x.Orders).FirstOrDefaultAsync();
            if (trade != null)
            {
                var order = trade.Orders.FirstOrDefault(x => x.Id == orderId);

                if (order != null)
                {
                    orderDTO = Mapper.Map<OrderSimpleDTO>(order);
                    orderDTO.IsBought = await _workContext.GetUserId() == trade.BuyerId;
                    orderDTO.TradeModel = trade.TradeModel.GetKeyValue();
                }
            }
            return orderDTO;
        }

        public async Task<PayTradeDTO> GetPayTrade(string tradeIds)
        {
            var tradeDTO = new PayTradeDTO();
            var ids = tradeIds.Split(',').Select(long.Parse).ToList();
            tradeDTO.TradeIds = tradeIds;
            tradeDTO.TotalAmount = await _tradeRepository.GetAll().Where(x => ids.Contains(x.Id)).SumAsync(x => x.Payment);
            tradeDTO.Title = await _tradeRepository.Get(ids.FirstOrDefault()).Select(x => x.Title).FirstOrDefaultAsync();
            return tradeDTO;
        }

        public async Task<SubmitResult> AddOrUpdateRemark(long tradeId, string remark)
        {
            //todo 商家接入后使用
            //		    var seller = await _workContext.GetUserId();
            //         var trade = await _tradeRepository.GetBySeller(seller, tradeId).FirstOrDefaultAsync();
            var trade = await _tradeRepository.Get(tradeId).FirstOrDefaultAsync();
            if (trade == null)
            {
                return SubmitResult.Fail("交易不存在！");
            }
            trade.ModifySellerMemo(remark);
            await _unitOfWork.RegisterDirty(trade);
            return await _unitOfWork.CommitAsync() ? SubmitResult.Success() : SubmitResult.Fail("修改商家备注失败!");
        }

        public async Task<TradeStatisticsDTO> GetStatistics()
        {
            var statisticsDto = new TradeStatisticsDTO();
            var startDateTime = DateTime.Today; //Today at 00:00:00
            var endDateTime = DateTime.Today.AddDays(1).AddTicks(-1); //Today at 23:59:59
            var query = _tradeRepository.GetAll().Where(x => !x.BuyerDeleted && !x.SellerDeleted);
            var userType = await _workContext.Get<UserType>("role");
            var userId = await _workContext.GetUserId();

            if (userType == UserType.Buyer)
            {
                query = query.Where(x => x.BuyerId == userId);
            }
            else if (userType == UserType.Seller)
            {
                query = query.Where(x => x.SellerId == userId);
            }

            statisticsDto.WaitPayCount = await query.Where(x => x.Status == TradeStatus.WaitBuyerPay).CountAsync();
            statisticsDto.WaitSendCount = await query.Where(x => x.Status == TradeStatus.WaitSellerSendGoods || x.Status == TradeStatus.SellerConsignedPart).CountAsync();
            statisticsDto.WaitConfirmCount = await query.Where(x => x.Status == TradeStatus.WaitBuyerConfirmGoods).CountAsync();
            statisticsDto.TodayCount = await query.Where(x => x.Status != TradeStatus.TradeColsedByUser && x.GmtCreated >= startDateTime && x.GmtCreated <= endDateTime).CountAsync();
            statisticsDto.TodayPayment = await query.Where(x => x.Status != TradeStatus.TradeColsedByUser && x.GmtCreated >= startDateTime && x.GmtCreated <= endDateTime).SumAsync(x => x.Payment);
            return statisticsDto;
        }

        public async Task<List<TradeSellerDTO>> GetSameAddressTrades(long tradeId)
        {
            var sellerId = await _workContext.GetUserId();
            var trade = await _tradeRepository.GetBySeller(sellerId, tradeId).Include(x => x.ShippingAddress).FirstOrDefaultAsync();
            var addressId = trade.ShippingAddress.AddressId;
            var trades =
                await _tradeRepository.GetBySeller(sellerId, TradeTabCode.wait_consign)
                    .Include(x => x.Orders)
                    .Include(x => x.ShippingAddress)
                    .Where(x=>x.ShippingAddress.AddressId==addressId)
                    .ToListAsync();
            return Mapper.Map<List<TradeSellerDTO>>(trades);
        }

        #endregion

        #region 采购单操作

        public async Task<SubmitResult> PurchaseSkus(PostPurchaseSkuDTO data)
        {
            try
            {
                var sellerId = await _workContext.GetUserId();
                var sellerName = await _workContext.GetUserName();
                var items = await _commodityService.GetBySkuIds(data.Skus.Select(s => s.SkuId).ToList());
                var purchaseId = long.Parse((int)DateTime.UtcNow.Subtract(new DateTime(1970, 1, 1)).TotalSeconds + new Random().Next(10, 99).ToString() + sellerId);
                var purchaseOrders = new List<PurchaseOrder>();
                foreach (var item in items)
                {
                    var purchaseOrderNum = data.Skus.FirstOrDefault(s => s.SkuId == item.SkuId).Num;
                    var purchaseOrder = new PurchaseOrder(purchaseId, item.CatId, item.BrandId, item.BrandName, item.ItemId, item.SkuId, item.OuterSkuId,
                       purchaseOrderNum, item.Price, item.Price * purchaseOrderNum, item.PicUrl, item.TaxRate, item.PostFee, item.Title, item.PropertiesName);
                    purchaseOrders.Add(purchaseOrder);
                }
                var puchase = new Purchase(purchaseId, sellerId, sellerName, data.TotalFee, data.Memo, string.Join(",", data.MenoPics), purchaseOrders);

                await _unitOfWork.RegisterNew(puchase);
                if (await _unitOfWork.CommitAsync())
                {
                    foreach (var sku in data.Skus)
                    {
                        var purchaseCarts = await
                            _purchaseCartRepository.GetBySellerAndSkuId(sellerId, sku.SkuId).FirstOrDefaultAsync();
                        if (purchaseCarts.Num == sku.Num)
                        {
                            await _unitOfWork.RegisterDeleted(purchaseCarts);
                        }
                        else
                        {
                            purchaseCarts.AddOrUpdateNum(-sku.Num);
                            await _unitOfWork.RegisterDirty(purchaseCarts);
                        }
                    }
                    await _unitOfWork.CommitAsync();

                    return SubmitResult.Success();
                }
                return SubmitResult.Fail("创建采购单失败");
            }
            catch (Exception e)
            {
                return SubmitResult.Fail(e.Message);
            }
        }

        #endregion

        #region 采购单清单展示

        public async Task<PurchaseCartStatisticsDTO> GetPurchaseCartStatistics()
        {
            var sellerId = await _workContext.GetUserId();
            var purchaseCarts = await _purchaseCartRepository.GetBySeller(sellerId).ToListAsync();
            var cartNums = purchaseCarts.Sum(c => c.Num);
            var cartTotalFee = purchaseCarts.Sum(c => c.Price * c.Num);
            var purchases = await _purchaseRepository.GetPurchaseBySellerId(sellerId).Include(p => p.PurchaseOrders).ToListAsync();
            var purchaseNums = 0;
            var purchaseTotalFee = 0m;
            purchases.ForEach(p =>
            {
                purchaseNums += p.PurchaseOrders.Sum(o => o.Num);
                purchaseTotalFee += p.PurchaseOrders.Sum(o => o.TotalFee);
            });
            return new PurchaseCartStatisticsDTO
            {
                Num = cartNums + purchaseNums,
                TotalFee = cartTotalFee + purchaseTotalFee
            };
        }

        public async Task<PagingResult<PurchaseCartDTO>> GetWaitPurchases(string catIds, int pageIndex = 1, int pageSize = 10)
        {
            var pagingParams = new PagingParams(pageIndex, pageSize);
            var sellerId = await _workContext.GetUserId();
            var query = _purchaseCartRepository.SearchPurchaseCarts(string.IsNullOrEmpty(catIds) ? new List<long>() : catIds.Split(',').Select(long.Parse).ToList(), sellerId);
            var purchaseCarts = await query.OrderByDescending(x => x.GmtModified).Skip(pagingParams.Skip).Take(pagingParams.PageSize).ToListAsync();
            var totalCount = await query.CountAsync();
            var purchaseCartDtos = Mapper.Map<List<PurchaseCartDTO>>(purchaseCarts);
            return new PagingResult<PurchaseCartDTO>(purchaseCartDtos, totalCount, pagingParams.PageSize);
        }

        public async Task<PagingResult<PurchaseDTO>> GetPurchases(int pageIndex = 1, int pageSize = 10)
        {
            var pagingParams = new PagingParams(pageIndex, pageSize);
            var sellerId = await _workContext.GetUserId();
            var query = _purchaseRepository.GetPurchaseBySellerId(sellerId);
            var purchases = await query.Include(p => p.PurchaseOrders).OrderByDescending(x => x.GmtModified).Skip(pagingParams.Skip).Take(pagingParams.PageSize).ToListAsync();
            var totalCount = await query.CountAsync();
            var purchaseDtos = Mapper.Map<List<PurchaseDTO>>(purchases);
            return new PagingResult<PurchaseDTO>(purchaseDtos, totalCount, pagingParams.PageSize);
        }

        #endregion

        #region inside

        public async Task<bool> ExistProcessingTrade(long userId)
        {
            return await _tradeRepository.GetByBuyer(userId).Where(x => x.Status != TradeStatus.TradeFinished && x.Status != TradeStatus.TradeColsedByUser && x.Status != TradeStatus.TradeClosedAutomatical).AnyAsync();
        }

        public async Task<List<TradeOrderDTO>> GetTradeOrders(long tradeId)
        {
            var trade = await _tradeRepository.Get(tradeId).Include(x => x.Orders).FirstOrDefaultAsync();
            if (trade != null)
            {
                return Mapper.Map<List<TradeOrderDTO>>(trade.Orders);
            }
            return new List<TradeOrderDTO>();
        }

        public async Task<bool> ValidAmount(string tradeIds, decimal amount)
        {
            var trades = await _tradeRepository.Get(tradeIds.Split(',').Select(long.Parse).ToList()).ToListAsync();
            return amount == trades.Sum(trade => trade.Payment);
        }

        public async Task<decimal> GetAmount(string tradeIds)
        {
            var trades = await _tradeRepository.Get(tradeIds.Split(',').Select(long.Parse).ToList()).ToListAsync();
            return trades.Sum(trade => trade.Payment);
        }

        public async Task<TradeMachDTO> GetTradeMachInfo(long tradeId, decimal amount)
        {
            var trade = await _tradeRepository.Get(tradeId).FirstOrDefaultAsync();
            var validAmount = amount.Equals(trade.Payment);
            const string msg = "";
            if (!validAmount)return new TradeMachDTO() { ValidAmount = false, Mach = "", CredentialCode = "", Msg = "订单金额不一致" };
            var machInfo = await _userService.GetUserMachCode(trade.SellerId);
            if (string.IsNullOrEmpty(machInfo))return new TradeMachDTO { ValidAmount = true, Mach = "", CredentialCode = "", Msg = "商户号为空" };
            var machCode = machInfo.Split(',')[0];
            var credentialCode = machInfo.Split(',')[1];
            return new TradeMachDTO { ValidAmount = true, Mach = machCode, CredentialCode = credentialCode, Msg = msg };
        }

        //        public async Task<List<TradePayInfoDTO>> GetTradePayInfo(string tradeIds)
        //        {
        //            var ids = tradeIds.Split(',').Select(long.Parse).ToList();
        //            var trades = await _tradeRepository.GetAll().Where(t => ids.Contains(t.TradeId)).ToListAsync();
        //            var tradeDtos = Mapper.Map<List<TradePayInfoDTO>>(trades);
        //            return tradeDtos;
        //        }

        #endregion
    }
}

