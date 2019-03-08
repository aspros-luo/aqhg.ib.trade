using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AQHG.Infrastructure.Common.Core;
using AQHG.Infrastructure.Swagger.Core;
using AQHG.IB.Trade.Application.DTOs;
using AQHG.IB.Trade.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace AQHG.IB.Trade.WebApi.Controllers
{
	[Route(Program.TradeServiceName + "/" + Program.Version)]
	public class ShopController : Controller
	{
		private readonly ITradeService _tradeService;

		public ShopController(ITradeService tradeService)
		{
			_tradeService = tradeService;
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="userId"></param>
		/// <param name="shopId"></param>
		/// <returns></returns>
		[Authorize(Roles = "distributor")]
		[HttpGet("trade.page.shop.statistics.get")]
		[CustomSwaggerResponse]
		public async Task<IActionResult> GetShopStatistics(long shopId)
		{
			var shopStatistics = await Task.FromResult(new ShopStatisticsDTO());
			return Ok(new { IsSuccess = true, Statistics = shopStatistics });
		}

		[Authorize(Roles = "distributor")]
		[HttpGet("trade.page.shop.deal.detail.get")]
		[CustomSwaggerResponse]
		public async Task<IActionResult> GetDealDetail(long shopId, int pageNo, int pageSize)
		{
			var result = await Task.FromResult(new PagingResult<DealDetailDTO>(new List<DealDetailDTO>()
			{
				new DealDetailDTO()
			}, 0, pageSize));
			return Ok(new { page_no = pageNo, page_size = pageSize, total_count = result.TotalCount, total_page = result.TotalPage, dealDetail = result.Data });
		}
	}
}
