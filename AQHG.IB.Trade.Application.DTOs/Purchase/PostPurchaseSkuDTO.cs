using System;
using System.Collections.Generic;
using System.Text;

namespace AQHG.IB.Trade.Application.DTOs.Purchase
{
   public class PostPurchaseSkuDTO
    {
        public List<PurchaseSku> Skus { get; set; }
        public decimal TotalFee { get; set; }
        public string Memo { get; set; }
        public List<string> MenoPics { get; set; }
    }

    public class PurchaseSku
    {
        public long SkuId { get; set; }
        public int Num { get; set; }
    }
}
