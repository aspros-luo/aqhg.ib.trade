using AQHG.IB.Trade.Domain.ValueObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace AQHG.IB.Trade.Application.DTOs
{
    public class PostRefundDTO
    {
        public long TradeId { get; set; }

        public long OrderId { get; set; }

        public RefundType RefundType { get; set; }

        public string Reason { get; set; }

        public string Description { get; set; }

        public string PicUrls { get; set; }

        public int Num { get; set; }

        public decimal RefundFee { get; set; }
    }
}
