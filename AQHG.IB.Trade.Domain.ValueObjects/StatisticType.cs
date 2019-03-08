using System.ComponentModel.DataAnnotations;

namespace AQHG.IB.Trade.Domain.ValueObjects
{
    public enum StatisticType
    {
        [Display(Description = "创建交易")]
        Created = 1,
        [Display(Description = "支付成功")]
        PaySucceeded =2,
        [Display(Description = "已到账")]
        CommissionComformed = 3,
        [Display(Description = "交易关闭")]
        Closed =4,
    }
}
