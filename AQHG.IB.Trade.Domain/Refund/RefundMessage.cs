using AQHG.Framework.Domain.Core;
using AQHG.IB.Trade.Domain.ValueObjects;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Threading.Tasks;

namespace AQHG.IB.Trade.Domain
{
	/// <summary>
    /// refund_messages
    /// </summary>
    public class RefundMessage:IEntity
    {
        public RefundMessage()
        { }

        public RefundMessage(long refundId, long ownerId, string ownerNick, string title, string content, int ownerRole)
        {
            this.RefundId = refundId;
            this.OwnerId = ownerId;
            this.OwnerNick = ownerNick;
            this.Title = title;
            this.Content = content;
            this.OwnerRole = ownerRole;
            this.MessageType = RefundMessageType.Normal;
        }

        public RefundMessage(long refundId, long ownerId, string ownerNick, string title, string content, int ownerRole, string picUrls, RefundMessageType messageType)
        {
            this.RefundId = refundId;
            this.OwnerId = ownerId;
            this.OwnerNick = ownerNick;
            this.Title = title;
            this.Content = content;
            this.OwnerRole = ownerRole;
            this.MessageType = messageType;
            this.PicUrls = picUrls;
        }

        #region Properties
        public long Id
        {
            get { return MessageId; }
        }
       
        /// <summary>
        /// 留言编号
        /// </summary>
        public long MessageId  { get; protected set; }
            
        /// <summary>
        /// 退款编号。
        /// </summary>
        public long RefundId  { get; protected set; }
            
        /// <summary>
        /// 留言者编号
        /// </summary>
        public long OwnerId  { get; protected set; }
            
        /// <summary>
        /// 留言者昵称
        /// </summary>
        public string OwnerNick  { get; protected set; }
            
        /// <summary>
        /// 留言标题
        /// </summary>
        public string Title  { get; protected set; }
            
        /// <summary>
        /// 留言内容。最大长度: 400个字节
        /// </summary>
        public string Content  { get; protected set; }
            
        /// <summary>
        /// 退款阶段，可选值： 1 onsale（售中）, 2  aftersale（售后）
        /// </summary>
        public int RefundPhase { get; protected set; } = 1;
            
        /// <summary>
        /// 留言者身份 1代表买家， 2代表卖家， 3代表小二
        /// </summary>
        public int OwnerRole  { get; protected set; }

        /// <summary>
        /// 留言凭证
        /// </summary>
        public string PicUrls { get; protected set; }

        /// <summary>
        /// 留言类型
        /// </summary>
        public RefundMessageType MessageType { get; protected set; } = RefundMessageType.Normal;

        /// <summary>
        /// 创建时间
        /// </summary>
        public DateTime GmtCreated { get; protected set; } = DateTime.Now;

        public virtual Refund Refund { get; protected set; }
        #endregion
    }
}
