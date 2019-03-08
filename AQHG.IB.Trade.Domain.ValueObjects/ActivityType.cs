using System.ComponentModel.DataAnnotations;


namespace AQHG.IB.Trade.Domain.ValueObjects
{
    public enum ActivityType
    {
        [Display(Description = "余额抵扣")]
        CashBalance = 1,

        [Display(Description = "优惠券")]
        CashVoucher = 2
    }
}
