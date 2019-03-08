using AQHG.IB.Trade.BaseTests;
using AQHG.Infrastructure.Interfaces.Core;
using System;
using Xunit;
using Microsoft.Extensions.DependencyInjection;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using AQHG.IB.Trade.Repository.Interfaces;
using AQHG.Infrastructure.IoC.Core;
using AQHG.IB.Trade.Application.DTOs;
using System.Collections.Generic;
using System.Linq;
using AQHG.IB.Trade.Domain.ValueObjects;

namespace AQHG.IB.Trade.Domain.Tests
{
	public class CartTest : BaseTest
	{
		private ICartRepository _cartRepository;

		public CartTest()
		{
			_cartRepository = ServiceLocator.Instance.GetService<ICartRepository>();
		}

		[Fact]
		public async Task PostCart()
		{
			var cartDTO = new PostCartDTO
			{
				ItemId = 111,
				SkuId = 22222,
				ShopId = 1,
				Num = 2,
				ItemTittle = "ÒÂ·þ"
			};

			var cart = await _cartRepository.Get(buyerId, cartDTO.ItemId, cartDTO.SkuId).FirstOrDefaultAsync();
			if (cart != null)
			{
				await cart.UpdateNum(cartDTO.Num);
				await _unitOfWork.RegisterDirty(cart);
			}
			else
			{
				cart = new Cart(buyerId, cartDTO.ItemId, cartDTO.SkuId, cartDTO.ShopId, cartDTO.Num, cartDTO.ItemTittle);
				await _unitOfWork.RegisterNew(cart);
			}
			Assert.True(await _unitOfWork.CommitAsync());
		}

		[Fact]
		public async Task DeleteCart()
		{
			var cartIds = new List<long>
			{
				1,2
			};

			var carts = await _cartRepository.Get(buyerId, cartIds).ToListAsync();
			Assert.NotNull(carts);
			await _unitOfWork.RegisterRangeDeleted(carts);
			Assert.True(await _unitOfWork.CommitAsync());
		}

		[Fact]
		public async Task UpdateCartItemNum()
		{
			var cartDTO = new PutCartWithNumDTO
			{
				CartId = 1,
				Num = 2
			};

			var cart = await _cartRepository.Get(buyerId, cartDTO.CartId).FirstOrDefaultAsync();
			Assert.NotNull(cart);
			await cart.UpdateNum(cartDTO.Num);
			await _unitOfWork.RegisterDirty(cart);
			Assert.True(await _unitOfWork.CommitAsync());
		}

		[Fact]
		public async Task UpdateCartItemSku()
		{
			var cartDTO = new PutCartWithSkuDTO
			{
				CartId = 1,
				SkuId = 5,
				Num = 1
			};

			var destCart = await _cartRepository.GetBySkuId(buyerId, cartDTO.SkuId).FirstOrDefaultAsync();
			var cart = await _cartRepository.Get(buyerId, cartDTO.CartId).FirstOrDefaultAsync();
			Assert.NotNull(cart);
			if (destCart != null)
			{
				await _unitOfWork.RegisterDeleted(cart);
			}
			cart.UpdateSku(cartDTO.SkuId, cartDTO.Num);
			await _unitOfWork.RegisterDirty(cart);
			Assert.True(await _unitOfWork.CommitAsync());
		}

		[Fact]
		public async Task ClearCart()
		{
			var carts = await _cartRepository.GetByBuyerId(buyerId).ToListAsync();
			Assert.NotNull(carts);
			await _unitOfWork.RegisterRangeDeleted(carts);
			Assert.True(await _unitOfWork.CommitAsync());
		}
	}
}
