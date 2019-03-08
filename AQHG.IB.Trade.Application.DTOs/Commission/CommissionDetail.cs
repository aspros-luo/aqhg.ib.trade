using System.Collections.Generic;
using AQHG.WL.Domain.ValueObjects;

namespace AQHG.IB.Trade.Application.DTOs.Commission
{
    public class CommissionDetail
    {
        public CommissionDetail(){}
        public CommissionDetail(long userId, UserType userType, long commissionRate, decimal commission, int grade, bool isFenxiao = true)
        {
            UserId = userId;
            UserType = userType;
            Grade = grade;
            if (!isFenxiao)
            {
                Commission = 0;
                CommissionRate = 0;
            }
            else
            {
                Commission = commission;
                CommissionRate = commissionRate;
            }
        }
        public long UserId { get; set; }
        public UserType UserType { get; set; }
        public decimal Commission { get; set; }
        public long CommissionRate { get; set; }
        public int Grade { get; set; }
    }

    public class TotalCommissionDetail
    {
        public decimal TotalCommission { get; set; } = 0;
        public List<CommissionDetail> CommissionDetails { get; set; }
    }
}
