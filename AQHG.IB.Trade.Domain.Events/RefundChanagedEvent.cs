using AQHG.Infrastructure.Interfaces.Core;
using AQHG.IB.Trade.Domain.ValueObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AQHG.WL.Domain.ValueObjects;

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
