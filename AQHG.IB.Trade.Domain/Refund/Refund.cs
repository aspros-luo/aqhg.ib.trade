using AQHG.Framework.Domain.Core;
using AQHG.Infrastructure.Interfaces.Core;
using AQHG.Infrastructure.IoC.Core;
using AQHG.WL.Account.MessageModels;
using AQHG.WL.Domain.ValueObjects;
using AQHG.WL.Fund.MessageModels;
using AQHG.WL.Log.MessageModels;
using AQHG.WL.Refund.MessageModels;
using AQHG.IB.Trade.Domain.Events;
using AQHG.IB.Trade.Domain.ValueObjects;
using Microsoft.Extensions.DependencyInjection;
using RawRabbit.Enrichers.MessageContext.Context;
using RawRabbit.Operations.MessageSequence;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AQHG.IB.Trade.Domain
{
    /// <summary>
    /// refunds
    /// </summary>
    public class Refund : IAggregateRoot
    {
        private IEventBus _eventBus;

        public Refund()
        { }

        public Refund(long tradeId, long orderId, string outerTradeId, string payNo,
            long sellerId, string sellerNick, long buyerId, string buyerNick, TradeStatus orderStatus,
            RefundType refundType, string reason, string description, string picUrl, string refundPicUrls,
            long itemId, long skuId, string title, string propertiesName, decimal price, int num, int refundNum,
            decimal refundFee, DateTime orderTime, int taxRate, decimal taxFee, TradeModel tradeModel, decimal postFee,
            decimal payment, decimal totalFee, decimal cashBalanceFee, decimal virtualBalanceFee, decimal cashCommission, decimal virtualCommission,
            long distributorId)
        {

            var operateStatus = new List<TradeStatus>(){TradeStatus.Invalid,TradeStatus.WaitBuyerPay,TradeStatus.TradeFinished,TradeStatus.TradeClosedAutomatical,TradeStatus.TradeColsedByUser};
            if (operateStatus.Contains(orderStatus))
            {
                throw new ArgumentException("禁止操作");
            }
            this.GoodStatus = GoodStatus.Unreceived;
            if (refundNum > num)
            {
                throw new ArgumentException("退款数量不能大于购买数量");
            }
            if (refundFee > price * refundNum + taxFee / refundNum)
            {
                throw new ArgumentException("退款金额有误");
            }
            if (refundType == RefundType.ReturnGoods)
            {
                this.HasReturnGoods = true;
            }

            this.TradeId = tradeId;
            this.OrderId = orderId;
            this.OuterTradeId = outerTradeId;
            this.PayNo = payNo;
            this.SellerId = sellerId;
            this.SellerNick = sellerNick;
            this.BuyerId = buyerId;
            this.BuyerNick = buyerNick;
            this.OrderStatus = orderStatus;
            this.RefundType = refundType;
            this.Reason = reason;
            this.Description = description;
            this.PicUrl = picUrl;
            this.ItemId = itemId;
            this.SkuId = skuId;
            this.Title = title;
            this.PropertiesName = propertiesName;
            this.Price = price;
            this.Num = num;
            this.RefundNum = refundNum;
            this.RefundFee = refundFee;
            this.OrderTime = orderTime;
            this.TaxFee = taxFee;
            this.TaxRate = taxRate;
            this.TradeModel = tradeModel;
            this.PostFee = postFee;
            this.Payment = payment;
            this.TotalFee = totalFee;
            this.SellerTimeout = DateTime.Now.AddDays(1);

            this.CashBalanceFee = cashBalanceFee;
            this.VirtualBalanceFee = virtualBalanceFee;
            this.CashCommission = cashCommission;
            this.VirtualCommission = virtualCommission;
            this.DistributorId = distributorId;

            this.RefundVersion = ((Int32)(this.GmtCreated.Subtract(new DateTime(1970, 1, 1))).TotalSeconds).ToString();

            var refundMessage = new RefundMessage(this.RefundId, this.BuyerId, this.BuyerNick, "提交退款申请", this.Reason, 1, refundPicUrls, RefundMessageType.Certificate);
            this.Messages = new List<RefundMessage>();
            this.Messages.Add(refundMessage);
        }

        #region Properties
        public long Id
        {
            get { return RefundId; }
        }

        /// <summary>
        /// 退款单号
        /// </summary>
        public long RefundId { get; protected set; }

        /// <summary>
        /// 交易单号
        /// </summary>
        public long TradeId { get; protected set; }

        /// <summary>
        /// 订单编号
        /// </summary>
        public long OrderId { get; protected set; }

        /// <summary>
        /// 外部交易编号
        /// </summary>
        public string OuterTradeId { get; protected set; }

        /// <summary>
        /// 交易支付号
        /// </summary>
        public string PayNo { get; protected set; }

        /// <summary>
        /// 不需客服介入1;需要客服介入2;客服已经介入3;客服初审完成 4;客服主管复审失败5;客服处理完成6;
        /// </summary>
        public int CsStatus { get; protected set; } = 1;

        /// <summary>
        /// 卖家
        /// </summary>
        public long SellerId { get; protected set; }

        /// <summary>
        /// 卖家昵称
        /// </summary>
        public string SellerNick { get; protected set; }

        /// <summary>
        /// 买家
        /// </summary>
        public long BuyerId { get; protected set; }

        /// <summary>
        /// 买家昵称
        /// </summary>
        public string BuyerNick { get; protected set; }

        /// <summary>
        /// 退款对应的订单交易状态。可选值TRADE_NO_CREATE_PAY(没有创建支付宝交易) WAIT_BUYER_PAY(等待买家付款) WAIT_SELLER_SEND_GOODS(等待卖家发货,即:买家已付款) WAIT_BUYER_CONFIRM_GOODS(等待买家确认收货,即:卖家已发货) TRADE_BUYER_SIGNED(买家已签收,货到付款专用) TRADE_FINISHED(交易成功) TRADE_CLOSED(交易关闭) TRADE_CLOSED_BY_TAOBAO(交易被淘宝关闭) ALL_WAIT_PAY(包含：WAIT_BUYER_PAY、TRADE_NO_CREATE_PAY) ALL_CLOSED(包含：TRADE_CLOSED、TRADE_CLOSED_BY_TAOBAO)
        /// </summary>
        public TradeStatus OrderStatus { get; protected set; }

        /// <summary>
        /// 退款状态。可选值
        ///  WAIT_SELLER_AGREE(买家已经申请退款，等待卖家同意)
        ///  WAIT_BUYER_RETURN_GOODS(卖家已经同意退款，等待买家退货)
        ///  WAIT_SELLER_CONFIRM_GOODS(买家已经退货，等待卖家确认收货)
        ///  SELLER_REFUSE_BUYER(卖家拒绝退款)
        ///  SELLER_CANCEL_BUYER(卖家取消退款申请)
        ///  CLOSED(退款关闭)
        ///  SUCCESS(退款成功)
        ///  WAIT_SELLER_REFUND 同意退款，待打款
        /// </summary>
        public RefundStatus RefundStatus { get; protected set; } = RefundStatus.Applyed;

        /// <summary>
        /// 货物状态。可选值BUYER_NOT_RECEIVED (买家未收到货) BUYER_RECEIVED (买家已收到货) BUYER_RETURNED_GOODS (买家已退货)
        /// </summary>
        public GoodStatus GoodStatus { get; protected set; }

        /// <summary>
        /// 买家是否需要退货。
        /// </summary>
        public RefundType RefundType { get; protected set; }

        /// <summary>
        /// 买家是否需要退货。
        /// </summary>
        public bool HasReturnGoods { get; protected set; } = false;

        /// <summary>
        /// 退还金额(退还给买家的金额)。精确到2位小数;单位:元。
        /// </summary>
        public decimal RefundFee { get; protected set; }

        /// <summary>
        /// 退款原因
        /// </summary>
        public string Reason { get; protected set; }

        /// <summary>
        /// 退款说明
        /// </summary>
        public string Description { get; protected set; }

        /// <summary>
        /// 商品主图
        /// </summary>
        public string PicUrl { get; protected set; }

        /// <summary>
        /// 退款阶段，可选值： 1 售中：onsale，2 售后：aftersale
        /// </summary>
        public int RefundPhase { get; protected set; } = 1;

        /// <summary>
        /// 退款版本号（时间戳）
        /// </summary>
        public string RefundVersion { get; protected set; }

        /// <summary>
        /// 商品外部商家编码
        /// </summary>
        public string OuterItemId { get; protected set; }

        /// <summary>
        /// 申请退款的商品数字编号
        /// </summary>
        public long ItemId { get; protected set; }

        /// <summary>
        /// 商品SKU信息
        /// </summary>
        public long SkuId { get; protected set; }

        /// <summary>
        /// 商品标题
        /// </summary>
        public string Title { get; protected set; }

        /// <summary>
        /// sku值
        /// </summary>
        public string PropertiesName { get; protected set; }

        /// <summary>
        /// 商品价格
        /// </summary>
        public decimal Price { get; protected set; }

        /// <summary>
        /// 商品购买数量
        /// </summary>
        public int Num { get; protected set; }

        /// <summary>
        /// 退款数量
        /// </summary>
        public int RefundNum { get; protected set; }

        /// <summary>
        /// 退货时间。格式:yyyy-MM-dd HH:mm:ss
        /// </summary>
        public Nullable<DateTime> ReturnGoodsTime { get; protected set; }

        /// <summary>
        /// 物流方式.可选值:free(卖家包邮),post(平邮),express(快递),ems(EMS).
        /// </summary>
        public ShippingType ShippingType { get; protected set; }

        /// <summary>
        /// 物流公司名称
        /// </summary>
        public string CompanyName { get; protected set; }

        /// <summary>
        /// 退货运单号
        /// </summary>
        public string ShippingNo { get; protected set; }

        /// <summary>
        /// 卖家收货地址
        /// </summary>
        public string ReturnGoodsAddress { get; protected set; }

        public string ReturnGoodsZip { get; protected set; }

        public string ReturnGoodsPhone { get; protected set; }

        public string ReturnGoodsReceiverName { get; protected set; }

        /// <summary>
        /// 退款申请时间。格式:yyyy-MM-dd HH:mm:ss
        /// </summary>
        public DateTime GmtCreated { get; protected set; } = DateTime.Now;

        /// <summary>
        /// 更新时间。格式:yyyy-MM-dd HH:mm:ss
        /// </summary>
        public DateTime GmtModified { get; protected set; } = DateTime.Now;

        /// <summary>
        /// 下单时间
        /// </summary>
        public Nullable<DateTime> OrderTime { get; protected set; }

        /// <summary>
        /// 税率
        /// </summary>
        public int TaxRate { get; protected set; }

        /// <summary>
        /// 税费
        /// </summary>
        public decimal TaxFee { get; protected set; }

        /// <summary>
        /// 邮费
        /// </summary>
        public decimal PostFee { get; protected set; }

        /// <summary>
        /// 支付金额
        /// </summary>
        public decimal Payment { get; protected set; }

        /// <summary>
        /// 商品金额
        /// </summary>
        public decimal TotalFee { get; protected set; }

        /// <summary>
        /// 贸易类型
        /// </summary>
        public TradeModel TradeModel { get; protected set; }

        /// <summary>
        /// 买家处理超时
        /// </summary>
        public Nullable<DateTime> BuyerTimeout { get; protected set; }

        /// <summary>
        /// 卖家处理超时
        /// </summary>
        public Nullable<DateTime> SellerTimeout { get; protected set; }

        /// <summary>
        /// 产生现金佣金（原订单）
        /// </summary>
        public decimal CashCommission { get; protected set; }

        /// <summary>
        /// 产生现金佣金（原订单）
        /// </summary>
        public decimal VirtualCommission { get; protected set; }

        /// <summary>
        /// 现金余额抵扣（原订单）
        /// </summary>
        public decimal CashBalanceFee { get; protected set; }

        /// <summary>
        /// 虚拟余额抵扣（原订单）
        /// </summary>
        public decimal VirtualBalanceFee { get; protected set; }

        /// <summary>
        /// 分销商ID
        /// </summary>
        public long DistributorId { get; protected set; }

        public virtual List<RefundMessage> Messages { get; protected set; }
        #endregion

        /// <summary>
        /// 更新退款申请
        /// </summary>
        public void Update(decimal refundFee, int refundNum, RefundType refundType, string reason, string description, string refundPicUrls)
        {
            if (!(this.RefundStatus == RefundStatus.Rejected || this.RefundStatus == RefundStatus.Applyed))
            {
                throw new ArgumentException("禁止操作");
            }
            if (refundNum > this.Num)
            {
                throw new ArgumentException("退款数量不能大于购买数量");
            }
            if (refundFee > this.Price * refundNum)
            {
                throw new ArgumentException("退款金额有误");
            }
            if (refundType == RefundType.ReturnGoods)
            {
                this.HasReturnGoods = true;
            }
            else
            {
                this.HasReturnGoods = false; ;
            }
            if (this.RefundStatus == RefundStatus.Rejected)
            {
                this.RefundStatus = RefundStatus.Recreated;
            }
            this.RefundNum = refundNum;
            this.RefundType = refundType;
            this.Reason = reason;
            this.Description = description;
            this.RefundFee = refundFee;
            this.GmtModified = DateTime.Now;
            this.SellerTimeout = DateTime.Now.AddDays(1);
            this.BuyerTimeout = null;

            var refundMessage = new RefundMessage(this.RefundId, this.BuyerId, this.BuyerNick, "修改并提交退款申请", this.Reason, 1, refundPicUrls, RefundMessageType.Certificate);
            this.Messages.Add(refundMessage);
        }

        /// <summary>
        /// 取消退款申请
        /// </summary>
        public async Task Cancel()
        {
            if (!(this.RefundStatus == RefundStatus.Applyed ||
                this.RefundStatus == RefundStatus.Recreated ||
                this.RefundStatus == RefundStatus.WaitBuyerReturnGoods ||
                this.RefundStatus == RefundStatus.Rejected))
            {
                throw new ArgumentException("禁止操作");
            }
            this.RefundStatus = RefundStatus.Closed;
            this.GmtModified = DateTime.Now;
            this.SellerTimeout = null;
            this.BuyerTimeout = null;

            var refundMessage = new RefundMessage(this.RefundId, this.BuyerId, this.BuyerNick, "取消退款申请", "", 1);
            this.Messages.Add(refundMessage);

//            _eventBus = ServiceLocator.Instance.GetService<IEventBus>();
//            await _eventBus.Publish(new RefundChanagedEvent { RefundId = this.RefundId, TradeId = this.TradeId, OrderId = this.OrderId, RefundFee = this.RefundFee, OrderRefundStatus = OrderRefundStatus.RefundClosed });
          }

        /// <summary>
        /// 同意退货退款申请
        /// </summary>
        public  void AgreeWithReturnGoods(string returnGoodsReceiverName, string returnGoodsPhone, string returnGoodsAddress, string returnGoodsZip, string remark)
        {
            if (!(this.RefundType == RefundType.ReturnGoods &&
                (this.RefundStatus == RefundStatus.Applyed ||
                this.RefundStatus == RefundStatus.Recreated)))
            {
                throw new ArgumentException("禁止操作");
            }
            this.ReturnGoodsAddress = returnGoodsAddress;
            this.ReturnGoodsReceiverName = returnGoodsReceiverName;
            this.ReturnGoodsZip = returnGoodsZip;
            this.ReturnGoodsPhone = returnGoodsPhone;
            this.RefundStatus = RefundStatus.WaitBuyerReturnGoods;
            this.GmtModified = DateTime.Now;
            this.BuyerTimeout = DateTime.Now.AddDays(7);
            this.SellerTimeout = null;

            var refundMessage = new RefundMessage(this.RefundId, this.SellerId, this.SellerNick, "同意退货退款申请，填写退货地址", remark, 2);
            this.Messages.Add(refundMessage);
        }

        /// <summary>
        /// 拒绝退货退款申请
        /// </summary>
        public async Task RefuseWithReturnGoods(string remark)
        {
            if (!(this.RefundType == RefundType.ReturnGoods &&
                (this.RefundStatus == RefundStatus.Applyed ||
                this.RefundStatus == RefundStatus.ReturningGoods ||
                this.RefundStatus == RefundStatus.Recreated)))
            {
                throw new ArgumentException("禁止操作");
            }
            if (this.RefundStatus == RefundStatus.Applyed)
                this.RefundStatus = RefundStatus.Rejected;
            else
                this.RefundStatus = RefundStatus.Closed;
            this.GmtModified = DateTime.Now;

            var refundMessage = new RefundMessage(this.RefundId, this.SellerId, this.SellerNick, "拒绝退货退款申请", remark, 2);
            this.Messages.Add(refundMessage);

            if (this.RefundStatus == RefundStatus.Closed)
            {
                this.SellerTimeout = null;
                this.BuyerTimeout = null;

//                _eventBus = ServiceLocator.Instance.GetService<IEventBus>();
//                await _eventBus.Publish(new RefundChanagedEvent { RefundId = this.RefundId, TradeId = this.TradeId, OrderId = this.OrderId, RefundFee = this.RefundFee, OrderRefundStatus = OrderRefundStatus.RefundClosed });
            }
            else
            {
                this.SellerTimeout = null;
                this.BuyerTimeout = DateTime.Now.AddDays(7);
            }
        }

        /// <summary>
        /// 拒绝退款申请
        /// </summary>
        public async Task Refuse(string remark)
        {
            if (!(this.RefundType != RefundType.ReturnGoods &&
                (this.RefundStatus == RefundStatus.Applyed ||
                this.RefundStatus == RefundStatus.Recreated)))
            {
                throw new ArgumentException("禁止操作");
            }
            if (this.RefundStatus == RefundStatus.Applyed)
                this.RefundStatus = RefundStatus.Rejected;
            else
                this.RefundStatus = RefundStatus.Closed;
            this.GmtModified = DateTime.Now;

            var refundMessage = new RefundMessage(this.RefundId, this.SellerId, this.SellerNick, "拒绝退款申请", remark, 2);
            this.Messages.Add(refundMessage);

            if (this.RefundStatus == RefundStatus.Closed)
            {
                this.SellerTimeout = null;
                this.BuyerTimeout = null;

//                _eventBus = ServiceLocator.Instance.GetService<IEventBus>();
//                await _eventBus.Publish(new RefundChanagedEvent { RefundId = this.RefundId, TradeId = this.TradeId, OrderId = this.OrderId, RefundFee = this.RefundFee, OrderRefundStatus = OrderRefundStatus.RefundClosed });
            }
            else
            {
                this.SellerTimeout = null;
                this.BuyerTimeout = DateTime.Now.AddDays(7);
            }
        }

        /// <summary>
        /// 寄回商品
        /// </summary>
        public void ReturnGoods(string shippingNo, string companyName, string shippingPicUrls)
        {
            if (!(this.RefundType == RefundType.ReturnGoods && this.RefundStatus == RefundStatus.WaitBuyerReturnGoods))
            {
                throw new ArgumentException("禁止操作");
            }

            this.RefundStatus = RefundStatus.ReturningGoods;
            this.ShippingNo = shippingNo;
            this.CompanyName = companyName;
            this.ShippingType = ShippingType.Express;
            this.ReturnGoodsTime = DateTime.Now;
            this.GmtModified = DateTime.Now;
            this.SellerTimeout = DateTime.Now.AddDays(1);
            this.BuyerTimeout = null;

            var refundMessage = new RefundMessage(this.RefundId, this.BuyerId, this.BuyerNick, "已寄出退货商品", "", 1, shippingPicUrls, RefundMessageType.ReturnGoodsApproved);
            this.Messages.Add(refundMessage);
        }

        /// <summary>
        /// 同意退款申请
        /// </summary>
        public async Task AgreeRefund()
        {
            var title = "同意退款申请";
            if (this.RefundType != RefundType.ReturnGoods)
            {
                if (!(this.RefundStatus == RefundStatus.Applyed ||
                    this.RefundStatus == RefundStatus.Recreated))
                {
                    throw new ArgumentException("禁止操作");
                }
            }
            else
            {
                title = "同意退货退款申请";
                if (this.RefundStatus != RefundStatus.ReturningGoods)
                {
                    throw new ArgumentException("禁止操作");
                }
            }
            this.RefundStatus = RefundStatus.Finished;
            this.GmtModified = DateTime.Now;
            this.SellerTimeout = null;
            this.BuyerTimeout = null;

            var refundMessage = new RefundMessage(this.RefundId, this.SellerId, this.SellerNick, title, "", 2);
            this.Messages.Add(refundMessage);

//            _eventBus = ServiceLocator.Instance.GetService<IEventBus>();
//            await _eventBus.Publish(new RefundChanagedEvent { RefundId = this.RefundId, RefundNum = this.RefundNum, TradeId = this.TradeId, OrderId = this.OrderId, RefundFee = this.RefundFee, OrderRefundStatus = OrderRefundStatus.RefundSuccessed });
        }

        /// <summary>
        /// 买家处理超时
        /// </summary>
        public async Task BuyerDealWithTimeout()
        {
            this.RefundStatus = RefundStatus.Closed;
            this.GmtModified = DateTime.Now;
            this.SellerTimeout = null;
            this.BuyerTimeout = null;

            var refundMessage = new RefundMessage(this.RefundId, this.SellerId, this.SellerNick, "买家处理超时", "退款申请自动关闭", 1);
            this.Messages.Add(refundMessage);

//            _eventBus = ServiceLocator.Instance.GetService<IEventBus>();
//            await _eventBus.Publish(new RefundChanagedEvent { RefundId = this.RefundId, TradeId = this.TradeId, OrderId = this.OrderId, RefundFee = this.RefundFee, OrderRefundStatus = OrderRefundStatus.RefundClosed });
        }

        public string GetRefundPicUrls()
        {
            return this.Messages.Where(x => x.MessageType == RefundMessageType.Certificate).OrderByDescending(x => x.Id).Select(x => x.PicUrls).FirstOrDefault();
        }

        public string GetShippingPicUrls()
        {
            return this.Messages.Where(x => x.MessageType == RefundMessageType.ReturnGoodsApproved).OrderByDescending(x => x.Id).Select(x => x.PicUrls).FirstOrDefault();
        }

        public string GetRefundOperate()
        {
            switch (this.RefundStatus)
            {
                case RefundStatus.Recreated:
                    return "refund_cancle:撤销申请";
                case RefundStatus.Rejected:
                case RefundStatus.Applyed:
                    return "refund_edit:修改申请,refund_cancle:撤销申请";
                case RefundStatus.Canclelled:
                case RefundStatus.WaitSellerRefund:
                case RefundStatus.Refunding:
                case RefundStatus.AgreedReturnGoods:
                case RefundStatus.Closed:
                    return "";
                case RefundStatus.Finished:
                case RefundStatus.ReturningGoods:
                    if (this.HasReturnGoods)
                    {
                        return "view_logistics:查看物流";
                    }
                    return "";
                case RefundStatus.WaitBuyerReturnGoods:
                    return "return_goods:寄回商品,refund_cancle:撤销申请";
                default:
                    return "";
            }
        }

        public string GetManageRefundOperate()
        {
            if (RefundStatus == RefundStatus.Applyed && RefundType == RefundType.Refund )
            {
                if (OrderStatus == TradeStatus.WaitSellerSendGoods)
                {
                    return "refund_agree:同意退款申请";
                }
                if (OrderStatus == TradeStatus.WaitBuyerConfirmGoods)
                {
                    return "refund_agree:同意退款申请,refund_refuse:拒绝退款申请";
                }
            }
            if (RefundStatus == RefundStatus.Applyed && RefundType == RefundType.ReturnGoods)
            {
                return "returngoods_agree:同意退货申请,returngoods_refuse:拒绝退货申请";
            }
            if (RefundStatus == RefundStatus.Recreated)
            {
                if (RefundType == RefundType.Refund)
                {
                    return "refund_agree:同意退款申请,refund_refuse:拒绝退款申请";
                }
                if (RefundType == RefundType.ReturnGoods)
                {
                    return "returngoods_agree:同意退货申请,returngoods_refuse:拒绝退货申请";
                }
            }
            if (RefundStatus == RefundStatus.ReturningGoods)
            {
                return "refund_agree:同意退款申请,returngoods_refuse:拒绝退货申请";
            }
            return "";

//            switch (this.RefundStatus)
//            {
//                case RefundStatus.Applyed:
//                case RefundStatus.Recreated:
//                    if (this.HasReturnGoods)
//                    {
//                        return "returngoods_agree:同意退货申请,returngoods_refuse:拒绝退货申请";
//                    }
//                    else
//                    {
//                        return "refund_agree:同意退款申请,refund_refuse:拒绝退款申请";
//                    }
//                case RefundStatus.ReturningGoods:
//                    return "refund_agree:同意退款申请,returngoods_refuse:拒绝退货申请";
//                case RefundStatus.Canclelled:
//                case RefundStatus.WaitSellerRefund:
//                case RefundStatus.Rejected:
//                case RefundStatus.Refunding:
//                case RefundStatus.WaitBuyerReturnGoods:
//                case RefundStatus.AgreedReturnGoods:
//                case RefundStatus.Closed:
//                case RefundStatus.Finished:
//                    return "";
//                default:
//                    return "";
//            }
        }
    }
}
