using System;
using System.Threading.Tasks;

namespace AQHG.IB.Trade.Application.DTOs
{
    public class ShippingAddressDTO
    {
        public string ReceiverName { get; set; }

        public string Address { get; set; }

        public string Post { get; set; }

        public string Phone { get; set; }
    }
}
