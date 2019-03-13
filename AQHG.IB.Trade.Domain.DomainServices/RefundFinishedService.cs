using AQHG.IB.Trade.Repository.Interfaces;
using AQHG.Infrastructure.Interfaces.Core;
using Microsoft.EntityFrameworkCore;
using RawRabbit;
using System;
using System.Threading.Tasks;

namespace AQHG.IB.Trade.Domain.DomainServices
{
    public class RefundFinishedService : IRefundFinishedService
    {
        private ITradeRepository _tradeRepository;
        private IRefundRepository _refundRepository;
        private IEventBus _eventBus;
        private IBusClient _busClient;

        public RefundFinishedService(ITradeRepository tradeRepository,
            IRefundRepository refundRepository,
            IBusClient busClient,
            IEventBus eventBus)
        {
            _refundRepository = refundRepository;
            _tradeRepository = tradeRepository;
            _busClient = busClient;
            _eventBus = eventBus;
        }

        public async Task<Domain.Refund> RefundWithReturnPayment(long refundId)
        {
            var refund = await _refundRepository.Get(refundId).Include(x => x.Messages).FirstOrDefaultAsync();
            if (refund == null)
            {
                throw new ArgumentException("退款申请不存在");
            }
            var trade = await _tradeRepository.Get(refund.TradeId).AsNoTracking().FirstOrDefaultAsync();
            if (trade == null)
            {
                throw new ArgumentException("退款对应交易数据不存在");
            }
            await refund.AgreeRefund();
            return refund;
        }
    }
}
