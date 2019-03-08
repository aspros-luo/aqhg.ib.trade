using AQHG.IB.Trade.Domain.ValueObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace AQHG.IB.Trade.Application.DTOs
{
    public class PostStorageDTO
    {
        public int StoreId { get; set; }

        public int ShopId { get; set; }

        public List<PostItemTradeDTO> Items { get; set; }
    }
}
