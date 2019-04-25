using AQHG.IB.Trade.Application.DTOs;
using AQHG.IB.Trade.Application.DTOs.BuildTrade;
using AQHG.IB.Trade.Application.DTOs.Trade;
using AQHG.IB.Trade.Domain.ValueObjects;
using AQHG.Infrastructure.Common.Core;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using AQHG.IB.DTOs.Trade;
using AQHG.IB.Trade.Application.DTOs.Purchase;
using AQHG.IB.ValueObjects;

namespace AQHG.IB.Trade.Application.Interfaces
{
    public interface ITradeService
    {

        #region 交易

        #region 交易操作

        Task<SubmitResult> BuildTrade(List<BuildTrade> buildTrades);

        Task<SubmitResult> CreateTrade(PostCreateTrade createTrade);

        Task<SubmitResult> Cancel(long tradeId);

        Task<SubmitResult> Delete(long tradeId);

        Task<SubmitResult> ConfirmDelivery(long tradeId, string orderIds, bool isPartCosign, string shipingNo, string logisticsCompany, ShippingType shippingType);

        Task<SubmitResult> AddTradeAddress(long addressId, long tradeId, string receiverName, string state, string city, string district,
            string address, string zip, string mobile, string phone, string identityId);

        Task<SubmitResult> ConfirmGoods(long tradeId);

        Task<SubmitResult> AdjustedAmount(long tradeId, decimal adjustFee, string postFee);

        Task<SubmitResult> PaySuccessed(List<long> tradeIds, AQHG.Domain.ValueObjects.PayType payType, string payNo, DateTime payTime, decimal totalAmount);


        Task<SubmitResult> ModifyAddress(long tradeId, string receiverName, string state, string city, string district,
            string address, string zip, string mobile, string phone, string identityId);
        #endregion

        #region 交易展示

        Task<PagingResult<TradeDTO>> GetTrades(TradeTabCode tradeTabCode, int pageIndex, int pageSize);
        Task<TradeDetailDTO> GetTradeDetail(long tradeId);
        Task<PagingResult<TradeSellerDTO>> GetTradesWithManager(long tradeId, string title, string outerTradeId, TradeTabCode tradeTabCode, TradeModel? tradeModel,
            DateTime startConsignTime, DateTime endConsignTime, DateTime startEndtime, DateTime endEndtime, int ownDelivery, int pageIndex, int pageSize);
        Task<PagingResult<TradeSellerDTO>> GetTradesWithSeller(long tradeId, string title, string outerTradeId,
            TradeTabCode tradeTabCode, TradeModel? tradeModel, DateTime startConsignTime, DateTime endConsignTime,
            DateTime startEndtime, DateTime endEndtime, int ownDelivery, int pageIndex, int pageSize);
        Task<TradeDetailSellerDTO> GetTradeDetailWithManager(long tradeId);
        Task<TradeDetailSellerDTO> GetTradeDetailWithSeller(long tradeId);
        Task<OrderSimpleDTO> GetOrderDetail(long tradeId, long orderId);
        Task<PayTradeDTO> GetPayTrade(string tradeIds);
        Task<SubmitResult> AddOrUpdateRemark(long tradeId, string text);
        Task<TradeStatisticsDTO> GetStatistics();

        Task<List<TradeSellerDTO>> GetSameAddressTrades(long tradeId);

        #endregion

        #endregion

        #region 采购单

        #region 采购单操作

        Task<SubmitResult> PurchaseSkus(PostPurchaseSkuDTO data);

        #endregion

        #region 采购单清单展示

        Task<PurchaseCartStatisticsDTO> GetPurchaseCartStatistics();

        Task<PagingResult<PurchaseCartDTO>> GetWaitPurchases(string catIds, int pageIndex = 1, int pageSize = 10);

        Task<PagingResult<PurchaseDTO>> GetPurchases(int pageIndex = 1, int pageSize = 10);

        #endregion

        #endregion

        #region inside

        Task<bool> ExistProcessingTrade(long userId);
        Task<List<TradeOrderDTO>> GetTradeOrders(long tradeId);
        Task<bool> ValidAmount(string tradeIds, decimal amount);
        Task<decimal> GetAmount(string tradeIds);

        Task<TradeMachDTO> GetTradeMachInfo(long tradeId, decimal amount);

        #endregion
    }
}
