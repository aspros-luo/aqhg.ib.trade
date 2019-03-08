using AQHG.IB.Trade.Domain.ValueObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace AQHG.IB.Trade.Application.DTOs
{
    public class AgreeWithReturnGoodsDTO
    {
        public long RefundId { get; set; }

        public string ReceiverName { get; set; }

        public string Phone { get; set; }

        public string Address { get; set; }

        public string Zip { get; set; }

        public string Remark { get; set; }
    }
}
