using System.ComponentModel.DataAnnotations;

namespace AQHG.IB.Trade.Domain.ValueObjects
{
    public enum CommissionType
    {
        [Display(Description = "交易佣金")]
        TradeSale = 0,
        [Display(Description = "小组奖励")]
        TeamSale = 1
    }
}
