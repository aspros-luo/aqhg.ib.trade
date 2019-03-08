namespace AQHG.IB.Trade.Application.DTOs.Trade
{
    public class PutShippingAddressDTO
    {
        public long TradeId { get; set; }
        public string ReceiverName { get; set; }
        public string State { get; set; }
        public string City { get; set; }
        public string District { get; set; }
        public string Address { get; set; }
        public string Zip { get; set; }
        public string Mobile { get; set; }
        public string Phone { get; set; }
        public string IdentityId { get; set; }
    }
}
