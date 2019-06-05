using System;
using System.Threading.Tasks;

namespace AQHG.IB.Trade.Application.DTOs
{
    public class RefundMessageDTO 
    {
        public long MessageId { get; set; }

        public string Title  { get; set; }
            
        public string Content  { get; set; }

        public string OwnerNick { get; set; }

        public DateTime Created { get; set; }

        public int MessageType { get; set; }
    }
}
