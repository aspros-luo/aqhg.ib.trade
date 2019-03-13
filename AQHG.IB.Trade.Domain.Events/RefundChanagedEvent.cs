using AQHG.IB.ValueObjects;
using AQHG.Infrastructure.Interfaces.Core;

namespace AQHG.IB.Trade.Domain.Events
{
    public class RefundChanagedEvent : IEvent
    {
        public long RefundId { get; set; }

        public int RefundNum { get; set; }

        public long TradeId { get; set; }

        public long OrderId { get; set; }

        public decimal RefundFee { get; set; }

        public OrderRefundStatus OrderRefundStatus { get; set; }
    }
}
