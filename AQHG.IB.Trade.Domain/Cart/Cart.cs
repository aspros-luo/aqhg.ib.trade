using AQHG.IB.Trade.Domain.ValueObjects;
using AQHG.Framework.Domain.Core;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Threading.Tasks;
using AQHG.IB.Trade.ServiceAgent;
using AQHG.Infrastructure.IoC.Core;

namespace AQHG.IB.Trade.Domain
{
	public class Cart : IAggregateRoot
	{
		public Cart()
		{ }

		public Cart(long buyerId, long itemId, long skuId, long shopId, int num, string itemTittle, decimal price = 0)
		{
			if (skuId < 1)
			{
				throw new ArgumentException("无效的SkuId");
			}
			if (buyerId < 1)
			{
				throw new ArgumentException("无效的买家Id");
			}
			if (num < 1)
			{
				throw new ArgumentException("商品数量必须大于0");
			}
			this.BuyerId = buyerId;
			this.ItemId = itemId;
			this.SkuId = skuId;
			this.ShopId = shopId;
			this.Num = num;
			Price = price;
			ItemTittle = itemTittle;
		}

		public long Id { get; protected set; }

		public long BuyerId { get; protected set; }

		public long ItemId { get; protected set; }

		public long SkuId { get; protected set; }

		public long ShopId { get; protected set; }

		public string PropertiesName { get; protected set; } = "";

		public int Num { get; protected set; }

		public decimal Price { get; protected set; }

		public DateTime GmtCreated { get; protected set; } = DateTime.Now;

		public DateTime GmtModified { get; protected set; } = DateTime.Now;

		public string ItemTittle { get; set; }

		public async Task UpdateNum(int num)
		{
			this.Num += num;
			if (num > 0)
			{
				var quantity = await ServiceLocator.Instance.GetService<ICommodityService>().GetStock(this.SkuId);
				if (this.Num > quantity)
				{
					throw new Exception("商品库存不足");
				}
			}
			else
			{
				if (this.Num < 1)
				{
					throw new Exception("商品数量至少为1");
				}
			}
			this.GmtModified = DateTime.Now;
		}

		public void UpdateSku(long skuId, int num)
		{
			this.SkuId = skuId;
			this.Num = num;
			this.GmtModified = DateTime.Now;
		}
	}
}
