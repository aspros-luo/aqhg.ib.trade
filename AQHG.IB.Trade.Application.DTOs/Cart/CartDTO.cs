using AQHG.IB.DTOs;
using System.Collections.Generic;
using AQHG.IB.Trade.Application.DTOs.Cart;

namespace AQHG.IB.Trade.Application.DTOs
{
    public class CartDTO
    {
        public List<SplitCartDTO> SplitCarts { get; set; }
    }

    public class SplitCartDTO
    {
        public List<ItemInCartModel> Items { get; set; } = new List<ItemInCartModel>();

        public List<ItemInCartModel> InvalidItems { get; set; } = new List<ItemInCartModel>();

        public long ShopId { get; set; }

        public string ShopName { get; set; }
    }
}
