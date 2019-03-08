using AQHG.Framework.Domain.Core;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Threading.Tasks;

namespace AQHG.IB.Trade.Domain
{
    /// <summary>
    /// trade_shipping_addresses
    /// </summary>
    public class TradeShippingAddress : IEntity
    {
        public TradeShippingAddress()
        { }

        public TradeShippingAddress(long tradeId, string receiverName, string state, string city, string district,
            string address, string zip, string mobile, string phone, string identityId)
        {
            this.TradeId = tradeId;
            this.ReceiverName = receiverName;
            this.State = state;
            this.City = city;
            this.District = district;
            this.Address = address;
            this.Zip = zip;
            this.Mobile = mobile;
            this.Phone = phone;
            this.IdentityId = identityId;
        }

        #region Properties
        public long Id { get; protected set; }

        /// <summary>
        /// 
        /// </summary>
        public long TradeId { get; protected set; }

        /// <summary>
        /// 收货人的姓名
        /// </summary>
        public string ReceiverName { get; protected set; }

        /// <summary>
        /// 
        /// </summary>
        public int RegionId { get; protected set; }

        /// <summary>
        /// 
        /// </summary>
        public string Country { get; protected set; }

        /// <summary>
        /// 
        /// </summary>
        public string State { get; protected set; }

        /// <summary>
        /// 
        /// </summary>
        public string City { get; protected set; }

        /// <summary>
        /// 
        /// </summary>
        public string District { get; protected set; }

        /// <summary>
        /// 
        /// </summary>
        public string Town { get; protected set; }

        /// <summary>
        /// 收货人的详细地址
        /// </summary>
        public string Address { get; protected set; }

        /// <summary>
        /// 收货人的邮编
        /// </summary>
        public string Zip { get; protected set; }

        /// <summary>
        /// 收货人的手机号码
        /// </summary>
        public string Mobile { get; protected set; }

        /// <summary>
        /// 收货人的电话号码
        /// </summary>
        public string Phone { get; protected set; }

        /// <summary>
        /// 
        /// </summary>
        public string IdentityId { get; protected set; }

        /// <summary>
        /// 
        /// </summary>
        public string IdentityPicFront { get; protected set; }

        /// <summary>
        /// 
        /// </summary>
        public string IdentityPicBack { get; protected set; }

        public virtual Trade.Trade Trade { get; protected set; }
        #endregion

        public string GetDetailAddress()
        {
            return $"{(string.IsNullOrWhiteSpace(Country) ? "" :Country + " ")}{(string.IsNullOrWhiteSpace(State) ? "" : State + " ")}{(string.IsNullOrWhiteSpace(City) ? "" : City + " ")}{(string.IsNullOrWhiteSpace(District) ? "" : District + " ")}{(string.IsNullOrWhiteSpace(Town) ? "" : Town + " ")}{(string.IsNullOrWhiteSpace(Country) ? "" : Country + " ")}{this.Address}";
        }

        public void ModifyAddress(string receiverName, string state, string city, string district,
            string address, string zip, string mobile, string phone, string identityId)
        {
            this.ReceiverName = receiverName;
            this.State = state;
            this.City = city;
            this.District = district;
            this.Address = address;
            this.Zip = zip;
            this.Mobile = mobile;
            this.Phone = phone;
            this.IdentityId = identityId;
        }
    }
}
