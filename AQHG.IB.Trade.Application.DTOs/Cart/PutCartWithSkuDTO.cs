using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace AQHG.IB.Trade.Application.DTOs
{
    public class PutCartWithSkuDTO
    {
        public long CartId { get; set; }

        public long SkuId { get; set; }

        public int Num { get; set; }
    }
}
