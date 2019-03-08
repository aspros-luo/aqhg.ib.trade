using AQHG.WL.Domain.ValueObjects;
using AQHG.IB.Trade.Application.DTOs;
using AQHG.IB.Trade.Domain.ValueObjects;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace AQHG.IB.Trade.Domain.DomainServices
{
    public interface ITradeOperateService
    {
        string GetTradeOperate(TradeStatus status, long userId, UserType userType, long buyerId, bool isRefunding = false, bool ownDelivery = false, long tradeId = 0);
    }
}
