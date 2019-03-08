using System.Collections.Generic;

namespace AQHG.IB.Trade.Application.DTOs.Cart
{
    public class CartModel
    {
        public List<SpiltCarts> Carts { get; set; }=new List<SpiltCarts>();
        public List<ItemInCartModel> InvaliedItems { get; set; }=new List<ItemInCartModel>();
        public decimal TotalCashCommission { get; set; }
    }

    public class SpiltCarts
    {
        /// <summary>
        /// 店铺信息
        /// </summary>
        public ShopInfo ShopInfo { get; set; }
        /// <summary>
        /// 商品信息
        /// </summary>
        public List<ItemInCartModel> Items { get; set; }
    }

    public class ShopInfo
    {
        public long ShopId { get; set; }
        public string ShopName { get; set; }
        public long ShopUserId { get; set; }
        public string ShopUserName { get; set; }
    }
}

