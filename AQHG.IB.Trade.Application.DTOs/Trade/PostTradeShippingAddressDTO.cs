namespace AQHG.IB.Trade.Application.DTOs
{
    public class PostTradeShippingAddressDTO
    {
        public long AddressId { get; set; }
        public long TradeId { get; set; }
        public string ReceiverName { get; set; }

        public int RegionId { get; set; }

        public string Country { get; set; }

        public string State { get; set; }

        public string City { get; set; }

        public string District { get; set; }

        public string Town { get; set; }

        public string Address { get; set; }

        public string Zip { get; set; }

        public string Mobile { get; set; }

        public string IdentityId { get; set; }

        public string IdentityPicFront { get; set; }

        public string IdentityPicBack { get; set; }
    }
}
