using System.Collections.Generic;
using AQHG.WL.Distribution.DTOs;

namespace AQHG.IB.Trade.Application.DTOs
{
    public class CartDTO
    {
        public List<CartItemDTO> Items { get; set; } = new List<CartItemDTO>();

        public List<CartItemDTO> InvalidItems { get; set; } = new List<CartItemDTO>();

        public DistributionShopDTO Shop { get; set; }
    }
}
