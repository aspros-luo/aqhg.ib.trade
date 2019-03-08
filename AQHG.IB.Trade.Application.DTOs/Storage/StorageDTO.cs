using AQHG.IB.Trade.Domain.ValueObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace AQHG.IB.Trade.Application.DTOs
{
    public class StorageDTO
    {
        public int StoreId { get; set; }

        public int ShopId { get; set; }

        public string StoreName { get; set; }

        public List<ItemTradeDTO> Items { get; set; }
    }
}
