using AQHG.IB.Trade.Application.DTOs;
using AQHG.IB.Trade.Application.DTOs.BuildTrade;
using AQHG.IB.Trade.Application.DTOs.Trade;
using AQHG.IB.Trade.Application.Interfaces;
using AQHG.IB.Trade.Domain.ValueObjects;
using AQHG.Infrastructure.Middleware.Core;
using AQHG.Infrastructure.Swagger.Core;

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AQHG.Domain.ValueObjects;
using AQHG.IB.DTOs.Trade;
using AQHG.IB.MessageModels.Trade;
using AQHG.IB.Trade.Application.DTOs.Purchase;
using AQHG.IB.ValueObjects;
using AQHG.Infrastructure.Common.Core;


namespace AQHG.IB.Trade.WebApi.Controllers
{
    [Route(Program.TradeServiceName + "/" + Program.Version)]
    public class TradesController : WebApiController
    {
        private readonly ITradeService _tradeService;

        public TradesController(ITradeService tradeService)
        {
            _tradeService = tradeService;
        }

        #region 交易操作

        [Authorize]
        [Route("trade.page.trade.build")]
        [HttpPost]
        [CustomSwaggerResponse("result", typeof(BuildTradeDTO), IsSubmit = true)]
        public async Task<IActionResult> SplitBuildTrade([FromBody]List<BuildTrade> buildTrades)
        {
            var result = await _tradeService.BuildTrade(buildTrades);
            return result.IsSuccess ? Ok(new { trade_build = result.Data, is_success = true }) : Fail(result.Message);
        }

        [Authorize]
        [Route("trade.page.trade.create")]
        [HttpPost]
        [CustomSwaggerResponse("trade", typeof(PayTradeDTO), IsSubmit = true)]
        public async Task<IActionResult> CreateTrade([FromBody]PostCreateTrade createTrade)
        {
            var result = await _tradeService.CreateTrade(createTrade);
            return result.IsSuccess ? Ok(new { trade = result.Data, is_success = true }) : Fail(result.Message);
        }

        [Authorize]
        [Route("trade.page.cancel")]
        [HttpPut]
        [CustomSwaggerResponse()]
        public async Task<IActionResult> CancelTrade([FromBody]long tradeId)
        {
            var result = await _tradeService.Cancel(tradeId);
            return result.IsSuccess ? Success() : Fail(result.Message);
        }

        /// <summary>
        /// 取消交易
        /// </summary>
        /// <param name="data"></param>
        /// <returns></returns>
        [Authorize]
        [Route("trade.page.abolish")]
        [HttpPut]
        [CustomSwaggerResponse()]
        public async Task<IActionResult> AbolishTrade([FromBody]PutTradeDTO data)
        {
            var result = await _tradeService.Cancel(data.TradeId);
            return result.IsSuccess ? Success() : Fail(result.Message);
        }

        [Authorize]
        [Route("trade.page.delete")]
        [HttpPut]
        [CustomSwaggerResponse()]
        public async Task<IActionResult> DeleteTrade([FromBody]long tradeId)
        {
            var result = await _tradeService.Delete(tradeId);
            return result.IsSuccess ? Success() : Fail(result.Message);
        }

        /// <summary>
        /// 删除交易
        /// </summary>
        /// <param name="data"></param>
        /// <returns></returns>
        [Authorize]
        [Route("trade.page.remove")]
        [HttpPut]
        [CustomSwaggerResponse()]
        public async Task<IActionResult> RemoveTrade([FromBody]PutTradeDTO data)
        {
            var result = await _tradeService.Delete(data.TradeId);
            return result.IsSuccess ? Success() : Fail(result.Message);
        }
        /// <summary>
        /// 添加交易地址
        /// </summary>
        /// <param name="data"></param>
        /// <returns></returns>
        [Authorize]
        [Route("trade.page.address.add")]
        [HttpPut]
        [CustomSwaggerResponse()]
        public async Task<IActionResult> AddTradeAddress([FromBody]PostTradeShippingAddressDTO data)
        {
            var result = await _tradeService.AddTradeAddress(data.AddressId,data.TradeId, data.ReceiverName, data.State, data.City, data.District, data.Address, data.Zip, data.Mobile, data.Mobile, data.IdentityId);
            return result.IsSuccess ? Success() : Fail(result.Message);
        }

        [Authorize]
        [Route("trade.page.sign.confirm")]
        [HttpPut]
        [CustomSwaggerResponse()]
        public async Task<IActionResult> ConfirmGoods([FromBody]long tradeId)
        {
            var result = await _tradeService.ConfirmGoods(tradeId);
            return result.IsSuccess ? Success() : Fail(result.Message);
        }

        /// <summary>
        /// 确认收货
        /// </summary>
        /// <param name="data"></param>
        /// <returns></returns>
        [Authorize]
        [Route("trade.page.sign.confirm.goods")]
        [HttpPut]
        [CustomSwaggerResponse()]
        public async Task<IActionResult> Confirm([FromBody]PutTradeDTO data)
        {
            var result = await _tradeService.ConfirmGoods(data.TradeId);
            return result.IsSuccess ? Success() : Fail(result.Message);
        }

        [Authorize]
        [Route("trade.page.price.update")]
        [HttpPut]
        [CustomSwaggerResponse("result", typeof(TradeAdjustedDTO))]
        public async Task<IActionResult> AdjustedAmount([FromBody]PayTradeAdjustFeeDTO data)
        {
            var result = await _tradeService.AdjustedAmount(data.TradeId, data.AdjustFee, data.PostFee);
            if (result.IsSuccess)
            {
                return Ok(new { trade = result.Data, is_success = true });
            }
            return Fail(result.Message);
        }

        [Authorize]
        [HttpPut("trade.page.seller.remark.modify")]
        [CustomSwaggerResponse]
        public async Task<IActionResult> AddOrUpdateRemark([FromBody]PutRemarkDTO data)
        {
            var result = await _tradeService.AddOrUpdateRemark(data.TradeId, data.SellerMemo);
            return result.IsSuccess ? Success() : Fail(result.Message);
        }

        /// <summary>
        /// 小二修改交易地址
        /// </summary>
        /// <param name="data"></param>
        /// <returns></returns>
        [Authorize]
        [Route("trade.page.address.modify")]
        [HttpPut]
        [CustomSwaggerResponse("result", typeof(TradeAdjustedDTO))]
        public async Task<IActionResult> ModifyAddress([FromBody]PutShippingAddressDTO data)
        {
            var result = await _tradeService.ModifyAddress(data.TradeId, data.ReceiverName, data.State, data.City, data.District, data.Address, data.Zip, data.Mobile, data.Phone, data.IdentityId);
            return result.IsSuccess ? Success() : Fail(result.Message);
        }

        #endregion

        [Authorize]
        [Route("trade.page.sameaddress.trade.list")]
        [HttpGet]
        public async Task<IActionResult> GetSameAddressTrades(long tradeId)
        {
            var trades = await _tradeService.GetSameAddressTrades(tradeId);
            return Ok(new {  trades = trades });
        }

        [Authorize]
        [Route("trade.page.list.get")]
        [HttpGet]
        [CustomSwaggerResponse("trades", typeof(TradeDTO), IsPage = true)]
        public async Task<IActionResult> GetTrades(TradeTabCode tabCode, int pageNo, int pageSize)
        {
            var result = await _tradeService.GetTrades(tabCode, pageNo, pageSize);
            return Ok(new { page_no = pageNo, page_size = pageSize, total_count = result.TotalCount, total_page = result.TotalPage, trades = result.Data });
        }

        [Authorize]
        [Route("trade.page.detail.get")]
        [HttpGet]
        [CustomSwaggerResponse("trade", typeof(TradeDetailDTO))]
        public async Task<IActionResult> GetTradeDetail(long tradeId)
        {
            var trade = await _tradeService.GetTradeDetail(tradeId);
            return Ok(new { trade = trade });
        }

        [Authorize]
        [Route("trade.page.order.get")]
        [HttpGet]
        [CustomSwaggerResponse("order", typeof(OrderSimpleDTO))]
        public async Task<IActionResult> GetOrderDetail(long tradeId, long orderId)
        {
            var order = await _tradeService.GetOrderDetail(tradeId, orderId);
            return Ok(new { order = order });
        }

        [Authorize]
        [Route("trade.page.manager.list.get")]
        [HttpGet]
        [CustomSwaggerResponse("trades", typeof(TradeSellerDTO), IsPage = true)]
        public async Task<IActionResult> GetTradesWithManager(long tradeId, string q, string outerTradeId, TradeTabCode tabCode, TradeModel? tradeModel,
            DateTime startConsignTime, DateTime endConsignTime, DateTime startEndtime, DateTime endEndtime, int ownDelivery, int pageNo, int pageSize)
        {
            var result = await _tradeService.GetTradesWithManager(tradeId, q, outerTradeId, tabCode, tradeModel, startConsignTime, endConsignTime, startEndtime, endEndtime, ownDelivery, pageNo, pageSize);
            return Ok(new { page_no = pageNo, page_size = pageSize, total_count = result.TotalCount, total_page = result.TotalPage, trades = result.Data });
        }

        [Authorize]
        [Route("trade.page.manager.detail.get")]
        [HttpGet]
        [CustomSwaggerResponse("trade", typeof(TradeDetailSellerDTO))]
        public async Task<IActionResult> GetTradeDetailWithManager(long tradeId)
        {
            var trade = await _tradeService.GetTradeDetailWithManager(tradeId);
            return Ok(new { trade = trade });
        }

        [Authorize]
        [Route("trade.page.seller.list.get")]
        [HttpGet]
        [CustomSwaggerResponse("trades", typeof(TradeSellerDTO), IsPage = true)]
        public async Task<IActionResult> GetTradesWithSeller(long tradeId, string q, string outerTradeId, TradeTabCode tabCode, TradeModel? tradeModel,
            DateTime startConsignTime, DateTime endConsignTime, DateTime startEndtime, DateTime endEndtime, int ownDelivery, int pageNo, int pageSize)
        {
            var result = await _tradeService.GetTradesWithSeller(tradeId, q, outerTradeId, tabCode, tradeModel, startConsignTime, endConsignTime, startEndtime, endEndtime, ownDelivery, pageNo, pageSize);
            return Ok(new { page_no = pageNo, page_size = pageSize, total_count = result.TotalCount, total_page = result.TotalPage, trades = result.Data });
        }

        [Authorize]
        [Route("trade.page.seller.detail.get")]
        [HttpGet]
        [CustomSwaggerResponse("trade", typeof(TradeDetailSellerDTO))]
        public async Task<IActionResult> GetTradeDetailWithSeller(long tradeId)
        {
            var trade = await _tradeService.GetTradeDetailWithSeller(tradeId);
            return Ok(new { trade = trade });
        }

        [Route("trade.page.pay.get")]
        [HttpGet]
        [CustomSwaggerResponse("trade", typeof(PayTradeDTO))]
        public async Task<IActionResult> GetPayTrade(string tradeIds)
        {
            var trade = await _tradeService.GetPayTrade(tradeIds);
            return Ok(new { trade = trade });
        }

        [Authorize]
        [Route("trade.page.purchase.create")]
        [HttpPost]
        public async Task<IActionResult> CreatePurchase([FromBody] PostPurchaseSkuDTO data)
        {
            var result = await _tradeService.PurchaseSkus(data);
            return result.IsSuccess ? Success() : Fail(result.Message);
        }

        [Authorize]
        [Route("trade.page.purchase.statistics")]
        [HttpGet]
        public async Task<IActionResult> GetPurchaseCartStatistics()
        {
            var purchaseStatistics = await _tradeService.GetPurchaseCartStatistics();
            return Ok(new { purchase_statistics = purchaseStatistics });
        }

        [Authorize]
        [Route("trade.page.wait.purchase.get")]
        [HttpGet]
        public async Task<IActionResult> GetWaitPurchases(string catIds="", int pageIndex = 1, int pageSize = 10)
        {
            var waitPurchase = await _tradeService.GetWaitPurchases(catIds, pageIndex, pageSize);
            return Ok(new { wait_purchase = waitPurchase });
        }

        [Authorize]
        [Route("trade.page.purchase.get")]
        [HttpGet]
        public async Task<IActionResult> GetPurchases(int pageIndex = 1, int pageSize = 10)
        {
            var purchase = await _tradeService.GetPurchases(pageIndex, pageSize);
            return Ok(new { purchase = purchase });
        }

        #region inside

        //        [AllowAnonymous]
        [Route("trade.inside.exist.processing")]
        [HttpGet]
        public async Task<bool> ExistProcessingTrade(long userId)
        {
            return await _tradeService.ExistProcessingTrade(userId);
        }

        [Route("trade.inside.orders.get")]
        [HttpGet]
        public async Task<List<TradeOrderDTO>> GetTradeOrders(long tradeId)
        {
            return await _tradeService.GetTradeOrders(tradeId);
        }

        [Route("trade.inside.valid.amount")]
        [HttpGet]
        public async Task<bool> ValidAmount(string tradeIds, decimal amount)
        {
            return await _tradeService.ValidAmount(tradeIds, amount);
        }

        [Route("trade.inside.amount.get")]
        [HttpGet]
        public async Task<decimal> GetAmount(string tradeIds)
        {
            return await _tradeService.GetAmount(tradeIds);
        }

        //	    [Route("trade.inside.pay.info.get")]
        //	    [HttpGet]
        //	    public async Task<List<TradePayInfoDTO>> GetTradeInfo(string tradeIds)
        //	    {
        //	        return await _tradeService.GetTradePayInfo(tradeIds);
        //	    }

        [Route("trade.inside.pay")]
        [HttpGet]
        public async Task<SubmitResult> Pay(string tradeIds, string payNo, decimal amount, PayType payType = PayType.None)
        {
            var ids = tradeIds.Split(',').Select(long.Parse).ToList();
            return await _tradeService.PaySuccessed(ids, payType, payNo, DateTime.Now, amount);
        }

        [Route("trade.inside.conform.delivery")]
        [HttpPost]
        public async Task<SubmitResult> ComformDelivery([FromBody] TradeConfirmDeliveryModel data)
        {
            var result = await _tradeService.ConfirmDelivery(data.TradeId, data.OrderIds, data.IsPartCosign, data.ShipingNo, data.LogisticsCompany, data.ShippingType);
            return result;
        }

        [Route("trade.inside.mach.get")]
        [HttpGet]
        public async Task<TradeMachDTO> GetTradeMach(long tradeId, decimal amount)
        {
            return await _tradeService.GetTradeMachInfo(tradeId, amount);
        }

        #endregion
    }
}
