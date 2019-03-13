using AQHG.IB.ValueObjects;
using AQHG.Infrastructure.Interfaces.Core;
using Newtonsoft.Json.Linq;

namespace AQHG.IB.Trade.Domain.DomainServices
{
    public class TradeOperateService : ITradeOperateService
    {
        private IWorkContext _workContext;
        public TradeOperateService(IWorkContext workContext)
        {
            _workContext = workContext;
        }

        public string GetTradeOperate(TradeStatus status, long userId, UserType userType, long buyerId, bool isRefunding = false, bool ownDelivery = false, long tradeId = 0)
        {
            if (userId != buyerId)
            {
                return "";
            }
            switch (status)
            {
                case TradeStatus.WaitBuyerPay:
                    return "cancle_order:取消订单,pay:支付";
                case TradeStatus.SellerConsignedPart:
                    if (ownDelivery)
                    {
                        return "";
                    }
                    return "view_logistics:查看物流";
                case TradeStatus.WaitSellerSendGoods:
                    return "";
                case TradeStatus.WaitBuyerConfirmGoods:
                    if (isRefunding)
                    {
                        if (ownDelivery)
                        {
                            return "";
                        }
                        return "view_logistics:查看物流";
                    }
                    if (ownDelivery)
                    {
                        return "confirm_goods:确认收货";
                    }
                    return "view_logistics:查看物流,confirm_goods:确认收货";
                case TradeStatus.TradeFinished:
                    if (ownDelivery)
                    {
                         return "delete_order:删除订单"; 
                    }
                    return  "delete_order:删除订单,view_logistics:查看物流";
                case TradeStatus.TradeClosedAutomatical:
                case TradeStatus.TradeColsedByUser:
                    return "delete_order:删除订单";
                case TradeStatus.Invalid:
                case TradeStatus.WaitCustomDeclare:
                case TradeStatus.WaitPayConfirm:
                    return "";
                default:
                    return "";
            }
        }
    }
}
