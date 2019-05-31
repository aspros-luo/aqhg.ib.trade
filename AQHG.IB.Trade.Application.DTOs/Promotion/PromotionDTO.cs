using System;
using System.Collections.Generic;
using System.Text;

namespace AQHG.IB.Trade.Application.DTOs
{
    public class PromotionDTO
    {
        public bool Success { get; set; }
        public long PromotionId { get; set; }
        public decimal PaidPromotionFee { get; set; }
        public string Description { get; set; }
    }
}
