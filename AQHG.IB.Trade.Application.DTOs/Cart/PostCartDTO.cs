using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace AQHG.IB.Trade.Application.DTOs
{
    public class PostCartDTO
    {
        public long ItemId { get; set; }

        public long SkuId { get; set; }

        public long ShopId { get; set; }

        public int Num { get; set; }

        public decimal Price { get; set; }

		public string ItemTittle { get; set; }
	}
}
