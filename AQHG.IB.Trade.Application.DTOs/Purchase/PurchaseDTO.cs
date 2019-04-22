using System;
using System.Collections.Generic;

namespace AQHG.IB.Trade.Application.DTOs.Purchase
{
    public class PurchaseDTO
    {
        public long PurchaseId { get; set; }
        public int OrderCount { get; set; }
        public decimal TotalFee { get; set; }
        public DateTime Created { get; set; }
        public List<PurchaseOrderDTO> Orders { get; set; }
    }

    public class PurchaseOrderDTO
    {
        public string PicUrl { get; set; }
        public string PropName { get; set; }
        public int Num { get; set; }
        public decimal Price { get; set; }
    }
}
