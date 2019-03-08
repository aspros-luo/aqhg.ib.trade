using AQHG.Infrastructure.Interfaces.Core;
using AQHG.WL.Domain.ValueObjects;
using AQHG.IB.Trade.Application.DTOs;
using AQHG.IB.Trade.Domain.ValueObjects;
using AQHG.IB.Trade.Repository.Interfaces;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace AQHG.IB.Trade.Domain.DomainServices
{
    public class ApplyRefundService : IApplyRefundService
    {
        private readonly ITradeRepository _tradeRepository;
        private IEventBus _eventBus;
        private readonly IUnitOfWork _unitOfWork;
        public ApplyRefundService(ITradeRepository tradeRepository,
            IEventBus eventBus, IUnitOfWork unitOfWork)
        {
            _tradeRepository = tradeRepository;
            _eventBus = eventBus;
            _unitOfWork = unitOfWork;
        }

        public async Task<Domain.Refund> Apply(PostRefundDTO refundDTO)
        {
//            if (await _refundRepository.GetAll().Where(x => x.TradeId == refundDTO.TradeId && x.OrderId == refundDTO.OrderId).AnyAsync())
//            {
//                throw new ArgumentException("不能重复申请");
//            }
            var trade = await _tradeRepository.Get(refundDTO.TradeId).Include(x => x.Orders).AsNoTracking().FirstOrDefaultAsync();
            if (trade == null)
            {
                throw new ArgumentException("未获取到交易信息");
            }
            var order = trade.Orders.Find(x => x.OrderId == refundDTO.OrderId);
            if (trade == null)
            {
                throw new ArgumentException("未获取到订单信息");
            }
            var refund = new Refund(refundDTO.TradeId, refundDTO.OrderId, trade.OuterTradeId, trade.PayNo, order.SellerId,
                order.SellerNick, order.BuyerId, order.BuyerNick, order.Status, (RefundType)Enum.Parse(typeof(RefundType), refundDTO.RefundType.Replace("_", ""), true),
                refundDTO.Reason, refundDTO.Description, order.PicUrl, refundDTO.PicUrls, order.ItemId, order.SkuId, order.Title, order.PropertiesName,
                order.Price, order.Num, refundDTO.Num, refundDTO.RefundFee, order.GmtCreated, order.TaxRate, order.TaxFee, trade.TradeModel, order.PostFee, order.Payment, order.TotalFee,
               0,0,0,0, 0);
            return refund;
        }

        public async Task Applyed(long refundId, long tradeId, long orderId, decimal refundFee,int num,OrderRefundStatus orderRefundStatus)
        {
            var trade = await _tradeRepository.Get(tradeId).Include(x => x.Orders).AsNoTracking().FirstOrDefaultAsync();
            var order = trade.Orders.Find(x => x.OrderId == orderId);
            if (orderRefundStatus == OrderRefundStatus.RefundSuccessed)
            {
                var allRefund = false;
                var refundCount = trade.Orders.Count(x => x.RefundStatus == OrderRefundStatus.RefundSuccessed);
                if (refundCount == trade.Orders.Count - 1 && orderRefundStatus == OrderRefundStatus.RefundSuccessed &&
                    num == order.Num)
                {
                    allRefund = true;
                }
                trade.RefundChanged(ref order, refundId, num,
                  refundFee, OrderRefundStatus.RefundSuccessed, allRefund);
            }
            else
            {
                trade.RefundChanged(ref order, refundId, num,
                 refundFee, orderRefundStatus, false);
            }
           
            await _unitOfWork.RegisterDirty(trade);
            await _unitOfWork.RegisterDirty(order);
            await _unitOfWork.CommitAsync();
        }
    }
}
