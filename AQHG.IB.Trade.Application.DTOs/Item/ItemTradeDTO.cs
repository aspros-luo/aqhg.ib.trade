using AQHG.WL.Domain.ValueObjects;
using AQHG.IB.Trade.Domain.ValueObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace AQHG.IB.Trade.Application.DTOs
{
    public class ItemTradeDTO
    {
        public long ItemId { get; set; }

        public long SkuId { get; set; }

        public int Num { get; set; }

        public int ShopId { get; set; }

        public decimal TaxRate { get; set; }

        public string Title { get; set; }

        public decimal Price { get; set; }

        public string PropertiesName { get; set; }

        public string PicUrl { get; set; }  

        public object TradeModel { get; set; }


        public int StoreId { get; set; }

        public long InventoryId { get; set; }
    }
}
