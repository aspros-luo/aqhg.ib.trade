using AQHG.IB.Trade.Domain.ValueObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace AQHG.IB.Trade.Application.DTOs
{
    public class PostRefundFillAddressDTO
    {
        public long RefundId { get; set; }

        public string ShippingNo { get; set; }

        public string CompanyName { get; set; }

        public string ShippingPicUrls { get; set; }
    }
}
