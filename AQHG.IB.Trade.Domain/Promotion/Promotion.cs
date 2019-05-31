using System;
using System.Collections.Generic;
using System.Text;
using AQHG.Framework.Domain.Core;

namespace AQHG.IB.Trade.Domain.Promotion
{
    public class Promotion :IEntity
    {

        public Promotion() { }

        public Promotion(long tradeId, long promotionId, decimal promotionAmount, string promotionDescription)
        {
            TradeId = tradeId;
            PromotionId = promotionId;
            PromotionAmount = promotionAmount;
            PromotionDescription = promotionDescription;
        }

        public long Id { get; protected set; }

        public long TradeId { get; protected set; }

        public long PromotionId { get; protected set; }

        public decimal PromotionAmount { get; protected set; }

        public string PromotionDescription { get; protected set; }

        public virtual Trade.Trade Trade { get;protected set; }
    }
}
