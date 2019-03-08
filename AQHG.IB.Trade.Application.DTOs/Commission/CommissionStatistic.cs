namespace AQHG.IB.Trade.Application.DTOs.Commission
{
    public class CommissionStatistic
    {
        public WaitCommission WaitCommission { get; set; }
        public Commissioned Commissioned { get; set; }
//        public WaitFund WaitFund { get; set; }
    }

    public class WaitCommission
    {
        /// <summary>
        /// 待结算销售业绩数量
        /// </summary>
        public int SelfWaitCommissionCount { get; set; }
        /// <summary>
        /// 待结算销售业绩金额
        /// </summary>
        public decimal SelfWaitCommissionBalnce { get; set; }
        /// <summary>
        /// 待结算团队业绩数量
        /// </summary>
        public int TeamWaitCommissionCount { get; set; }
        /// <summary>
        /// 待结算团队业绩金额
        /// </summary>
        public decimal TeamWaitCommissionBalnce { get; set; }
    }

    public class Commissioned
    {
        /// <summary>
        /// 已结算销售业绩数量
        /// </summary>
        public int SelfCommissionedCount { get; set; }
        /// <summary>
        /// 已结算销售业绩金额
        /// </summary>
        public decimal SelfCommissionBalnced { get; set; }
        /// <summary>
        /// 已结算团队业绩数量
        /// </summary>
        public int TeamCommissionedCount { get; set; }
        /// <summary>
        /// 已结算团队业绩金额
        /// </summary>
        public decimal TeamCommissionBalnced { get; set; }
    }

//    public class WaitFund
//    {
//        public decimal WaitSelfFund { get; set; }
//
//        public decimal WaitTeamFund { get; set; }
//
//        public decimal WaitOtherFund { get; set; }
//    }
}
