using AQHG.IB.Trade.Domain.ValueObjects;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace AQHG.IB.Trade.Application.DTOs
{
    public class RefundSellerDTO
    {
        public long RefundId { get; set; }

        public long OrderId { get; set; }

        public long BuyerId { get; set; }

        public string BuyerNick { get; set; }

        public long SellerId { get; set; }

        public string SellerNick { get; set; }

        public object OrderStatus { get; set; }

        public object RefundStatus { get; set; }

        public object RefundType { get; set; }

        public long ItemId { get; set; }

        public string Title { get; set; }

        public string PropertiesName { get; set; }

        public decimal Price { get; set; }

        public string PicUrl { get; set; }

        public DateTime Created { get; set; }
    }
}
