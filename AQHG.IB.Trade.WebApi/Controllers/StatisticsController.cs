using AQHG.IB.Trade.Application.Interfaces;
using AQHG.Infrastructure.Middleware.Core;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AQHG.IB.Trade.WebApi.Controllers
{
    [Authorize]
    [Route(Program.TradeServiceName + "/" + Program.Version)]
    public class StatisticsController : WebApiController
    {
        private ITradeService _tradeService;
        private IRefundService _refundService;

        public StatisticsController(ITradeService tradeService,
            IRefundService refundService)   
        {
            _tradeService = tradeService;
            _refundService = refundService;
        }
    }
}
