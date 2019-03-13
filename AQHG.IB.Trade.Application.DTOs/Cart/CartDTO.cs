using AQHG.IB.DTOs;
using System.Collections.Generic;

namespace AQHG.IB.Trade.Application.DTOs
{
    public class CartDTO
    {
        public List<CartItemDTO> Items { get; set; } = new List<CartItemDTO>();

        public List<CartItemDTO> InvalidItems { get; set; } = new List<CartItemDTO>();

        public ShopDTO Shop { get; set; }
    }
}
