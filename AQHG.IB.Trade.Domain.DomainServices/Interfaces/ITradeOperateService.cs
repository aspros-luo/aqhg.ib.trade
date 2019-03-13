using AQHG.IB.ValueObjects;

namespace AQHG.IB.Trade.Domain.DomainServices
{
    public interface ITradeOperateService
    {
        string GetTradeOperate(TradeStatus status, long userId, UserType userType, long buyerId, bool isRefunding = false, bool ownDelivery = false, long tradeId = 0);
    }
}
