using AQHG.Infrastructure.Interfaces.Core;

namespace AQHG.IB.Trade.Domain.Events
{
    public class RefundCancelEvent : IEvent
    {
        public long RefundId { get; set; }
    }
}
