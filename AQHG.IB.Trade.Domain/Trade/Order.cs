using AQHG.Framework.Domain.Core;
using AQHG.WL.Domain.ValueObjects;
using AQHG.IB.Trade.Domain.ValueObjects;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using AQHG.Infrastructure.Interfaces.Core;
using AQHG.Infrastructure.IoC.Core;
using AQHG.IB.Trade.Application.DTOs.Commission;
using AQHG.IB.Trade.Domain.Events;
using AQHG.IB.Trade.Domain.ValueObjects.FirstOrderModel;
using Newtonsoft.Json;
using Remotion.Linq.Parsing.Structure.IntermediateModel;

namespace AQHG.IB.Trade.Domain
{
    /// <summary>
    /// orders
    /// </summary>
    public class Order : IEntity
    {
        private IEventBus _eventBus;
        public Order()
        { }

        public Order(long tradeId, long itemId, long skuId, int catId, int brandId, string outerItemId,
            string outerSkuId, long sellerId, string sellerNick, long buyerId, string buyerNick,
            string title, string picUrl, decimal price, int num, string propertiesName,
            int taxRate, decimal postFee, ShippingType shippingType,
            decimal cashCommission, decimal virtualCommission, long inventoryId, string commissionRate = "", string commissionDetail = "", decimal allCommission = 0)
        {
            this.OrderId = long.Parse(((Int32)(DateTime.UtcNow.Subtract(new DateTime(1970, 1, 1))).TotalSeconds).ToString() + new Random().Next(10, 99).ToString() + skuId);
            this.TradeId = tradeId;
            this.ItemId = itemId;
            this.SkuId = skuId;
            this.CatId = catId;
            BrandId = brandId;
            this.OuterItemId = outerItemId;
            this.OuterSkuId = outerSkuId;
            this.SellerId = sellerId;
            this.SellerNick = sellerNick;
            this.BuyerId = buyerId;
            this.BuyerNick = buyerNick;
            this.Title = title;
            this.PicUrl = picUrl;
            this.Price = price;
            this.Num = num;
            this.PropertiesName = propertiesName;
            this.TaxRate = taxRate;
            this.ShippingType = shippingType;
            this.InventoryId = inventoryId;

            //交易首单特性
            Feature =
                JsonConvert.SerializeObject(new FirstOrderModel()
                {
                    FirstOrder = allCommission != 0,
                    AllCommission = allCommission
                });

            this.PostFee = 0;
            this.TotalFee = Price * Num;
            this.TaxFee = Math.Truncate((TotalFee * (TaxRate / 10000m)) * 100) / 100;
            this.Payment = TotalFee + TaxFee + PostFee - allCommission;
            this.DivideOrderFee = Payment;
        }

        #region Properties
        public long Id => OrderId;

        /// <summary>
        /// 子订单编号 该编号并不唯一，只用于区分交易内的多条明细记录
        /// </summary>
        public long OrderId { get; protected set; }

        /// <summary>
        /// 
        /// </summary>
        public long TradeId { get; protected set; }

        /// <summary>
        /// 商品数字ID
        /// </summary>
        public long ItemId { get; protected set; }

        /// <summary>
        /// 商品的最小库存单位Sku的id. sku_id 在系统里并不是唯一的，结合商品ID一起使用才是唯一的。
        /// </summary>
        public long SkuId { get; protected set; }

        /// <summary>
        /// 交易商品对应的类目ID
        /// </summary>
        public int CatId { get; protected set; }

        /// <summary>
        /// 记录商品对应的品牌id
        /// </summary>
        public int BrandId { get; protected set; }

        /// <summary>
        /// 商家外部编码(可与商家外部系统对接)。外部商家自己定义的商品Item的id
        /// </summary>
        public string OuterItemId { get; protected set; }

        /// <summary>
        /// 外部定义的Sku编号
        /// </summary>
        public string OuterSkuId { get; protected set; }

        /// <summary>
        /// 卖家用户Id
        /// </summary>
        public long SellerId { get; protected set; }

        /// <summary>
        /// 卖家昵称
        /// </summary>
        public string SellerNick { get; protected set; }

        /// <summary>
        /// 买家用户Id
        /// </summary>
        public long BuyerId { get; protected set; }

        /// <summary>
        /// 买家昵称
        /// </summary>
        public string BuyerNick { get; protected set; }

        /// <summary>
        /// 商品标题
        /// </summary>
        public string Title { get; protected set; }

        /// <summary>
        /// 商品图片的绝对路径
        /// </summary>
        public string PicUrl { get; protected set; }

        /// <summary>
        /// 商品价格。精确到2位小数;单位:元。如:200.07，表示:200元7分
        /// </summary>
        public decimal Price { get; protected set; }

        /// <summary>
        /// 购买数量。取值范围:大于零的整数
        /// </summary>
        public int Num { get; protected set; }

        /// <summary>
        /// SKU的值。颜色:桔色;尺码:M
        /// </summary>
        public string PropertiesName { get; protected set; }

        /// <summary>
        /// 交易类型列表，同时查询多种交易类型可用逗号分隔。默认同时查询guarantee_trade, auto_delivery, ec, cod的4种交易类型的数据 可选值 fixed(一口价) auction(拍卖) guarantee_trade(一口价、拍卖) auto_delivery(自动发货) independent_simple_trade(旺店入门版交易) independent_shop_trade(旺店标准版交易) ec(直冲) cod(货到付款) fenxiao(分销) game_equipment(游戏装备) shopex_trade(ShopEX交易) netcn_trade(万网交易) external_trade(统一外部交易)o2o_offlinetrade（O2O交易）step (万人团)nopaid(无付款订单)pre_auth_type(预授权0元购机交易)
        /// </summary>
        public int TradeType { get; protected set; } = 0;

        /// <summary>
        /// 应付金额 （商品价格 * 商品数量 + 手工调整金额 - 子订单级订单优惠金额）。精确到2位小数;单位:元。
        /// </summary>
        public decimal TotalFee { get; protected set; }

        /// <summary>
        /// 手工调整金额.格式为:1.01;单位:元;精确到小数点后两位.
        /// </summary>
        public decimal AdjustFee { get; protected set; } = 0;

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
        public decimal PostFee { get; protected set; } = 0;

        /// <summary>
        /// 订单实付金额。精确到2位小数，单位:元。如:200.07，表示:200元7分。
        ///  对于多子订单的交易，计算公式如下：payment = price * num + adjust_fee - discount_fee ；
        ///  单子订单交易，payment与主订单的payment一致，对于退款成功的子订单，由于主订单的优惠分摊金额，会造成该字段可能不为0.00元。
        ///  建议使用退款前的实付金额减去退款单中的实际退款金额计算。
        /// </summary>
        public decimal Payment { get; protected set; }

        /// <summary>
        /// 分摊之后的实付金额
        /// </summary>
        public decimal DivideOrderFee { get; protected set; }

        /// <summary>
        /// 是否超卖
        /// </summary>
        public int IsOversold { get; protected set; } = 0;

        /// <summary>
        /// 是否发货
        /// </summary>
        public int IsShip { get; protected set; } = 0;

        /// <summary>
        /// 卖家对订单进行多次发货之后，一个主订单下的子订单的运送方式可能不同，用order.shipping_type来区分子订单的运送方式
        ///  可选值：free(卖家包邮),post(平邮),express(快递),ems(EMS),virtual(虚拟发货)，25(次日必达)，26(预约配送)。
        /// </summary>
        public ShippingType ShippingType { get; protected set; }

        /// <summary>
        /// 子订单运单号
        /// </summary>
        public string ShippingNo { get; protected set; }

        /// <summary>
        /// 捆绑的子订单号，表示该子订单要和捆绑的子订单一起发货，用于卖家子订单捆绑发货，多个子订单以半角逗号分隔
        /// </summary>
        public string BindOrderIds { get; protected set; }

        /// <summary>
        /// 子订单发货的快递公司名称
        /// </summary>
        public string LogisticsCompany { get; protected set; }

        /// <summary>
        /// 发货的仓库编码
        /// </summary>
        public string StoreCode { get; protected set; }

        /// <summary>
        /// 1：正常 2：损坏 3：冻结 6：在途 10：质押 11-20:商家自定义
        /// </summary>
        public int InventoryType { get; protected set; } = 0;

        /// <summary>
        /// 子订单发货时间，
        ///  当卖家对订单进行了多次发货，子订单的发货时间和主订单的发货时间可能不一样了，那么就需要以子订单的时间为准。
        ///  注意：（没有进行多次发货的订单，主订单的发货时间和子订单的发货时间都一样）
        /// </summary>
        public Nullable<DateTime> ConsignTime { get; protected set; }

        /// <summary>
        /// 订单超时到期时间。格式:yyyy-MM-dd HH:mm:ss
        /// </summary>
        public Nullable<DateTime> TimeoutActionTime { get; protected set; }

        /// <summary>
        /// 子订单的交易结束时间说明：
        ///  子订单有单独的结束时间，与主订单的结束时间可能有所不同，
        ///  在有退款发起的时候或者是主订单分阶段付款的时候，子订单的结束时间会早于主订单的结束时间，所以开放这个字段便于订单结束状态的判断
        /// </summary>
        public Nullable<DateTime> EndTime { get; protected set; }

        /// <summary>
        /// 最近退款ID
        /// </summary>
        public long RefundId { get; protected set; }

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
        public OrderRefundStatus RefundStatus { get; protected set; } = OrderRefundStatus.NoRefund;

        /// <summary>
        /// 
        /// </summary>
        public DateTime GmtCreated { get; protected set; } = DateTime.Now;

        /// <summary>
        /// 用户对订单的任何修改都会更新
        /// </summary>
        public DateTime GmtModified { get; protected set; } = DateTime.Now;

        public long InventoryId { get; protected set; }
     
        //2018-09-17 添加首单特性
        public string Feature { get; private set; } = string.Empty;
        /// <summary>
        /// 订单状态（请关注此状态，如果为TRADE_CLOSED_BY_USER状态，则不要对此订单进行发货，切记啊！）。
        /// 可选值: TRADE_NO_CREATE_PAY(没有创建支付宝交易) 
        ///    WAIT_BUYER_PAY(等待买家付款) 
        ///    WAIT_SELLER_SEND_GOODS(等待卖家发货,即:买家已付款) 
        ///    WAIT_BUYER_CONFIRM_GOODS(等待买家确认收货,即:卖家已发货) 
        ///    TRADE_BUYER_SIGNED(买家已签收,货到付款专用) 
        ///    TRADE_FINISHED(交易成功) 
        ///    TRADE_CLOSED(付款以后用户退款成功，交易自动关闭) 
        ///    TRADE_CLOSED_BY_USER(付款以前，卖家或买家主动关闭交易)
        ///    PAY_PENDING(国际信用卡支付付款确认中)
        /// </summary>
        public TradeStatus Status { get; protected set; } = TradeStatus.WaitBuyerPay;
        public virtual Trade.Trade Trade { get; protected set; }

        #endregion

        /// <summary>
        /// 支付成功
        /// </summary>
        public void PayWithSuccessed(AQHG.Domain.ValueObjects.PayType payType)
        {
            if (Status == TradeStatus.WaitBuyerPay)
            {
                this.Status = TradeStatus.WaitSellerSendGoods;
                this.GmtModified = DateTime.Now;
                //记录订单数据统计（支付成功）
            }
        }

        /// <summary>
        /// 自动关闭
        /// </summary>
        public void ClosedAutomatical()
        {
            if (Status != TradeStatus.TradeClosedAutomatical)
            {
                this.Status = TradeStatus.TradeClosedAutomatical;
                this.GmtModified = DateTime.Now;
                //记录订单数据统计（支付超时）
            }
        }

        /// <summary>
        /// 取消订单
        /// </summary>
        public void Cancel()
        {
            if (Status != TradeStatus.TradeColsedByUser)
            {
                this.Status = TradeStatus.TradeColsedByUser;
                this.GmtModified = DateTime.Now;
                this.EndTime = DateTime.Now;
                //记录订单数据统计（取消订单）
            }
        }

        /// <summary>
        /// 确认收货
        /// </summary>
        public void ConfirmGoods()
        {
            if (Status != TradeStatus.TradeFinished && RefundStatus == 0)
            {
                this.Status = TradeStatus.TradeFinished;
                this.GmtModified = DateTime.Now;
                this.EndTime = DateTime.Now;
            }
        }

        /// <summary>
        /// 调整价格
        /// </summary>
        public void AdjustedAmount(decimal adjustFee)
        {
            this.AdjustFee = adjustFee;
            this.TaxFee = Math.Truncate(((TotalFee + adjustFee) * (TaxRate / 10000m)) * 100) / 100;
            this.Payment = TotalFee + TaxFee + PostFee + AdjustFee;
            this.DivideOrderFee = Payment;
            this.GmtModified = DateTime.Now;
        }

        /// <summary>
        /// 确认发货
        /// </summary>
        public async Task ConfirmDelivery(bool isPartCosign, string orderIds, string shipingNo, string logisticsCompany, ShippingType shippingType)
        {
            if (Status == TradeStatus.TradeClosedAutomatical && RefundStatus == OrderRefundStatus.RefundSuccessed)
            {
                return;
            }
            if (isPartCosign)
            {
                if (!orderIds.Contains(this.Id.ToString()))
                {
                    return;
                }
            }
            this.IsShip = 1;
            this.ShippingNo = shipingNo;
            this.LogisticsCompany = logisticsCompany;
            this.ShippingType = shippingType;
            this.BindOrderIds = orderIds;
            this.Status = TradeStatus.WaitBuyerConfirmGoods;
            this.ConsignTime = DateTime.Now;
            this.GmtModified = DateTime.Now;

            //发货操作取消退款申请
            if (RefundStatus == OrderRefundStatus.Refunding)
            {
                _eventBus = ServiceLocator.Instance.GetService<IEventBus>();
                var refundCancel = new RefundCancelEvent()
                {
                    RefundId = RefundId
                };
                await _eventBus.Publish(refundCancel);
                RefundChanged(0,OrderRefundStatus.NoRefund);
            }
        }

        /// <summary>
        /// 退款状态变更
        /// </summary>
        public void RefundChanged(long refundId, OrderRefundStatus orderRefundStatus)
        {
            if (this.RefundStatus == orderRefundStatus)
            {
                return;
            }
            this.RefundId = refundId;
            this.RefundStatus = orderRefundStatus;
            this.GmtModified = DateTime.Now;
        }

        public string GetOrderOperate()
        {
            if (this.RefundStatus == OrderRefundStatus.NoRefund && (this.Status == TradeStatus.WaitBuyerConfirmGoods || this.Status == TradeStatus.WaitSellerSendGoods))
            {
                return "apply_refund:申请退款";
            }
//            if (RefundStatus == OrderRefundStatus.RefundClosed && Status == TradeStatus.WaitBuyerConfirmGoods)
//            {
//                return "apply_refund:申请退款";
//            }
            return "";
        }
    }
}
