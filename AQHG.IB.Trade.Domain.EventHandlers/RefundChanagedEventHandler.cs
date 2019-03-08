using AQHG.Infrastructure.Interfaces.Core;
using AQHG.IB.Trade.Domain.Events;
using AQHG.IB.Trade.Domain.ValueObjects;
using AQHG.IB.Trade.Repository.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Extensions.DependencyInjection;
using AQHG.Infrastructure.IoC.Core;
using AQHG.WL.Domain.ValueObjects;

namespace AQHG.IB.Trade.Domain.DomainEvents
{
    public class RefundChanagedEventHandler :
        IEventHandler<RefundChanagedEvent>
    {
        private IUnitOfWork _unitOfWork;
        private ITradeRepository _tradeRepository;
        private IRefundRepository _refundRepository;
        private bool _isCommit;

        public RefundChanagedEventHandler(ITradeRepository tradeRepository,
           IRefundRepository refundRepository,
           IHttpContextAccessor httpContextAccessor)
        {
            if (httpContextAccessor.HttpContext == null)
            {
                _unitOfWork = ServiceLocator.Instance.GetService<IUnitOfWork>();
                _isCommit = true;
            }
            else
            {
                _unitOfWork = httpContextAccessor.HttpContext.RequestServices.GetService<IUnitOfWork>();
                _isCommit = false;
            }
            _tradeRepository = tradeRepository;
            _refundRepository = refundRepository;
        }

        public async Task Handle(RefundChanagedEvent @event)
        {
            var trade = await _tradeRepository.Get(@event.TradeId).Include(x => x.Orders).FirstOrDefaultAsync();
            var refunds = await _refundRepository.GetByTradeId(@event.TradeId).AsNoTracking().ToListAsync();
            if (trade != null)
            {
                var order = trade.Orders.Find(x => x.OrderId == @event.OrderId);
                if (order != null)
                {
                    var isAllRefund = trade.Orders.All(x=>x.RefundStatus==OrderRefundStatus.RefundSuccessed);
//                    var allRefundCount = 0;
//                    if (refunds.Count > 0)
//                    {
//                        allRefundCount = refunds.Count(x => x.RefundStatus == RefundStatus.Finished && x.RefundId != @event.RefundId && x.RefundNum == x.Num);
//                    }
//                    if (allRefundCount == trade.Orders.Count - 1 && @event.OrderRefundStatus == OrderRefundStatus.RefundSuccessed && @event.RefundNum == order.Num)
//                    {
//                        isAllRefund = true;
//                    }
                    trade.RefundChanged(ref order, @event.RefundId, @event.RefundNum,
                        @event.RefundFee, @event.OrderRefundStatus, isAllRefund);
                    await _unitOfWork.RegisterDirty(trade);
                    await _unitOfWork.RegisterDirty(order);
                    if (_isCommit)
                    {
                        await _unitOfWork.CommitAsync();
                    }
                }
            }
        }
    }
}
