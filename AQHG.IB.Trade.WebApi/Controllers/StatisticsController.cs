using System.Threading.Tasks;
using AQHG.IB.Trade.Application.DTOs;
using AQHG.IB.Trade.Application.Interfaces;
using AQHG.Infrastructure.Middleware.Core;
using AQHG.Infrastructure.Swagger.Core;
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

        [Route("trade.page.statistics.get")]
        [HttpGet]
        [CustomSwaggerResponse("statistics", typeof(TradeStatisticsDTO))]
        public async Task<IActionResult> GetStatistics()
        {
            var statisticsDto = await _tradeService.GetStatistics();
            var refundTupleResult = await _refundService.GetStatistics();
            statisticsDto.RefundCount = refundTupleResult.Item1;
            statisticsDto.RefundingCount = refundTupleResult.Item2;
            return Ok(new { statistics = statisticsDto });
        }
    }
}
