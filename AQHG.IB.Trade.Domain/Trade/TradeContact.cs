using AQHG.Framework.Domain.Core;

namespace AQHG.IB.Trade.Domain.Trade
{
    public class TradeContact : IEntity
    {
        public TradeContact(){}

        public TradeContact(string contactName, string mobile)
        {
            ContactName = contactName;
            Mobile = mobile;
        }
        public long Id { get; set; }
        public long TradeId { get;  set; }
        public string ContactName { get; protected set; }
        public string Mobile { get; protected set; }

        public virtual Trade Trade { get; protected set; }
    }
}
