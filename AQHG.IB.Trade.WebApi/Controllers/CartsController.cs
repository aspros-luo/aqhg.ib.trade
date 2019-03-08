using System.Collections.Generic;
using AQHG.Infrastructure.Middleware.Core;
using AQHG.Infrastructure.Swagger.Core;
using AQHG.IB.Trade.Application.DTOs;
using AQHG.IB.Trade.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Linq;
using System.Threading.Tasks;
using AQHG.IB.Trade.Application.DTOs.Cart;

namespace AQHG.IB.Trade.WebApi.Controllers
{
	[Authorize]
	[Route(Program.TradeServiceName + "/" + Program.Version)]
	public class CartsController : WebApiController
	{
		private readonly ICartService _cartService;

		public CartsController(ICartService cartService)
		{
			_cartService = cartService;
		}

		[Route("trade.page.cart.add")]
		[HttpPost]
		[CustomSwaggerResponse("cart_num", typeof(int))]
		public async Task<IActionResult> PostCart([FromBody]PostCartDTO cart)
		{
			var result = await _cartService.PostCart(cart.ItemId, cart.SkuId, cart.ShopId, cart.Num, cart.Price, cart.ItemTittle);
			if (result.IsSuccess)
			{
				return Ok(new { cart_num = result.Data, is_success = true });
			}
			return Fail(result.Message);
		}

		[Route("trade.page.cart.delete")]
		[HttpDelete]
		[CustomSwaggerResponse()]
		public async Task<IActionResult> DeleteItem(string cartIds)
		{
			var result = await _cartService.DeleteItem(cartIds.Split(',').Select(long.Parse).ToList());
			if (result.IsSuccess)
			{
				return Success();
			}
			return Fail(result.Message);
		}

		[Route("trade.page.cart.num.update")]
		[HttpPut]
		[CustomSwaggerResponse("item", typeof(CartItemDTO))]
		public async Task<IActionResult> UpdateCartItemNum([FromBody]PutCartWithNumDTO cart)
		{
			var result = await _cartService.UpdateCartItemNum(cart.CartId, cart.Num);
			if (result.IsSuccess)
			{
				return Ok(new { item = result.Data, is_success = true });
			}
			return Fail(result.Message);
		}

		[Route("trade.page.cart.sku.update")]
		[HttpPut]
		[CustomSwaggerResponse("item", typeof(CartItemDTO))]
		public async Task<IActionResult> UpdateCartItemSku([FromBody]PutCartWithSkuDTO cart)
		{
			var result = await _cartService.UpdateCartItemSku(cart.CartId, cart.SkuId, cart.Num);
			if (result.IsSuccess)
			{
				return Ok(new { item = result.Data, is_success = true });
			}
			return Fail(result.Message);
		}

		[Route("trade.page.cart.list.get")]
		[HttpGet]
		[CustomSwaggerResponse("invalid_items", "items", typeof(CartItemDTO), IsList = true)]
		public async Task<IActionResult> GetItemList()
		{
			var cartDto = await _cartService.GetItemList();
			return Ok(cartDto);
		}
		[Route("trade.page.cart.list")]
		[HttpGet]
		[CustomSwaggerResponse("cartDto", typeof(CartModel), IsList = true)]
		public async Task<IActionResult> GetCarts()
		{
			var cartDto = await _cartService.GetSpliteCarts();
			return Ok(cartDto);
		}

		[Route("trade.page.cart.count")]
		[HttpGet]
		[CustomSwaggerResponse("cart_num", typeof(int))]
		public async Task<IActionResult> GetItemCount()
		{
			var t = HttpContext.Request.Headers;
			return Ok(new { cart_num = await _cartService.GetItemCount() });
		}
	}
}
