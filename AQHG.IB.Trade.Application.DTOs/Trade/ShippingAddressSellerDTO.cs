using System;
using System.Threading.Tasks;

namespace AQHG.IB.Trade.Application.DTOs
{
    public class ShippingAddressSellerDTO
    {
        public string ReceiverName { get; set; }

        public string Address { get; set; }

        public string DetailAddress { get; set; }

        public long RegionId { get; set; }

        public string Zip { get; set; }

        public string Mobile { get; set; }

        public string Phone { get; set; }
    }
}
