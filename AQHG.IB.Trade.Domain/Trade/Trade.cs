using AQHG.Framework.Domain.Core;
using AQHG.IB.Trade.Domain.ValueObjects.FirstOrderModel;
using AQHG.Infrastructure.Common.Core;
using AQHG.Infrastructure.Interfaces.Core;
using AQHG.Infrastructure.IoC.Core;
using AQHG.WL.Domain.ValueObjects;
using AQHG.WL.Item.MessageModels;
using AQHG.WL.Log.MessageModels;
using AQHG.WL.Logistics.MessageModels;
using AutoMapper;
using Microsoft.Extensions.DependencyInjection;
using Newtonsoft.Json;
using RawRabbit;
using RawRabbit.Enrichers.MessageContext.Context;
using RawRabbit.Operations.MessageSequence;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AQHG.IB.Trade.Domain.Trade
{
    /// <summary>
    /// 1. 只有在交易成功的状态下才能取到交易佣金，其它状态下取到的都是零或空值 \r\n2. 只有单笔订单的情况下Tr
    /// </summary>
    public class Trade : IAggregateRoot
    {
        private IEventBus _eventBus;
        private IBusClient _busClient;

        public Trade()
        { }

        public Trade(long tradeId, long buyerId, string buyerNick, TradeModel tradeModel, List<Order> orders, TradeShippingAddress shippingAddress,
            long shopId, string shopName, decimal cashBalance, decimal virtualBalance, string globalId, long distributorId, int storeId, bool ownDelivery,
            string commissionUser = "", string commissionType = "", string commissionDetail = "", string memo = "")
        {
            this.TradeId = tradeId;
            var order = orders[0];
            this.Title = order.Title;
            this.PicUrl = order.PicUrl;
            this.ItemId = order.ItemId;
            this.SellerId = order.SellerId;
            this.SellerNick = order.SellerNick;
            this.Price = order.Price;
            this.ShippingType = order.ShippingType;
            this.PayTimeout = DateTime.Now.AddMinutes(60);
            this.ShopId = shopId;
            this.ShopName = shopName;
            this.GlobalId = globalId;
            this.StoreId = storeId;
            this.OwnDelivery = ownDelivery;
            BuyerMemo = memo;
            orders.ForEach(x =>
            {
                this.Num += x.Num;
                this.TaxFee += x.TaxFee;
                this.TotalFee += x.TotalFee;
                this.Payment += x.Payment;
            });

            //添加交易首单特性
            Feature = JsonConvert.SerializeObject(new FirstOrderModel()
            {
                AllCommission =
                    orders.Where(o => !string.IsNullOrEmpty(o.Feature))
                        .Sum(o => JsonConvert.DeserializeObject<FirstOrderModel>(o.Feature).AllCommission),

                FirstOrder = orders.Where(o => !string.IsNullOrEmpty(o.Feature)).Any(t => JsonConvert.DeserializeObject<FirstOrderModel>(t.Feature).FirstOrder)
            });

            this.HasTaxFee = TaxFee != 0;
            this.HasPostFee = true;
            this.PostFee = 0;
            this.Payment += PostFee;
            //this.ReceivedPayment = Payment - VirtualBalanceFee - CashBalanceFee;
            //            if (this.ReceivedPayment == 0)
            //            {
            //                this.ReceivedPayment += (decimal)0.01;
            //                this.VirtualBalanceFee -= (decimal)0.01;
            //            }
            //            orders.ForEach(x => x.SetBlanceFee(TotalFee, CashBalanceFee, VirtualBalanceFee));

            this.BuyerId = buyerId;
            this.BuyerNick = buyerNick;
            this.TradeModel = tradeModel;
            this.IsCrossBondedDeclare = this.TradeModel != TradeModel.General;
            this.Status = TradeStatus.WaitBuyerPay;
            this.Orders = orders;
            this.ShippingAddress = shippingAddress;
            }

        //        public Trade(long tradeId, long buyerId, string buyerNick, TradeModel tradeModel, List<Order> orders, TradeShippingAddress shippingAddress,
        //            int storeId, DateTime createdTime, string remark, string outerTradeId)
        //        {
        //            this.TradeId = tradeId;
        //            var order = orders[0];
        //            this.Title = order.Title;
        //            this.PicUrl = order.Title;
        //            this.ItemId = order.ItemId;
        //            this.SellerId = order.SellerId;
        //            this.SellerNick = order.SellerNick;
        //            this.Price = order.Price;
        //            this.ShippingType = order.ShippingType;
        //            this.PayTimeout = DateTime.Now.AddMinutes(60);
        //            this.StoreId = storeId;
        //            this.OuterTradeId = outerTradeId;
        //
        //            orders.ForEach(x =>
        //            {
        //                this.Num += x.Num;
        //                this.TaxFee += x.TaxFee;
        //                this.TotalFee += x.TotalFee;
        //                this.Payment += x.Payment;
        //                this.CashCommission += x.CashCommission;
        //                this.VirtualCommission += x.VirtualCommission;
        //            });
        //
        //            this.HasTaxFee = this.TaxFee != 0;
        //            this.HasPostFee = true;
        //            this.PostFee = 0;
        //            this.Payment += PostFee;
        //            //this.ReceivedPayment = Payment - VirtualBalanceFee - CashBalanceFee;
        //
        //            this.BuyerId = buyerId;
        //            this.BuyerNick = buyerNick;
        //            this.TradeModel = tradeModel;
        //            if (this.TradeModel != TradeModel.General)
        //            {
        //                this.IsCrossBondedDeclare = true;
        //            }
        //            else
        //            {
        //                this.IsCrossBondedDeclare = false;
        //            }
        //            this.Status = TradeStatus.WaitBuyerPay;
        //            this.Orders = orders;
        //            this.ShippingAddress = shippingAddress;
        //            this.GmtCreated = createdTime;
        //            this.GmtModified = createdTime;
        //            this.MarkDesc = remark;
        //            this.TradeFrom = TradeFrom.Kaola;
        //        }

        #region Properties
        public long Id
        {
            get { return TradeId; }
        }

        /// <summary>
        /// 交易编号 (父订单的交易编号)
        /// </summary>
        public long TradeId { get; protected set; }

        /// <summary>
        /// 
        /// </summary>
        public long ItemId { get; protected set; }

        /// <summary>
        /// 卖家用户Id
        /// </summary>
        public long SellerId { get; protected set; }

        /// <summary>
        /// 卖家昵称
        /// </summary>
        public string SellerNick { get; protected set; }

        /// <summary>
        /// 卖家备注
        /// </summary>
        public string SellerMemo { get; protected set; }

        /// <summary>
        /// 
        /// </summary>
        public bool SellerDeleted { get; protected set; } = false;

        /// <summary>
        /// 买家用户Id
        /// </summary>
        public long BuyerId { get; protected set; }

        /// <summary>
        /// 买家昵称
        /// </summary>
        public string BuyerNick { get; protected set; }

        /// <summary>
        /// 买家备注
        /// </summary>
        public string BuyerMemo { get; protected set; }
        /// <summary>
        /// 
        /// </summary>
        public bool BuyerDeleted { get; protected set; } = false;

        /// <summary>
        /// 交易标题，以首个商品标题作为此标题的值
        /// </summary>
        public string Title { get; protected set; }

        /// <summary>
        /// 当一个trade对应多个order的时候，值为第一个交易明细中的商品的图片地址 
        /// </summary>
        public string PicUrl { get; protected set; }

        /// <summary>
        /// 取值范围：大于零的整数,
        ///  对于一个trade对应多个order的时候（一笔主订单，对应多笔子订单），num=0，
        ///  num是一个跟商品关联的属性，一笔订单对应多比子订单的时候，主订单上的num无意义。
        /// </summary>
        public int Num { get; protected set; }

        /// <summary>
        /// 可选值：
        ///  FIXED(一口价)
        ///  auction(拍卖)
        ///  GIFT （送礼）
        ///  BULK_PURCHASE（来自分销商的采购）
        ///  PRESENT （赠品领取）
        ///  COD （货到付款）
        ///  QRCODE（扫码商家二维码直接支付的交易）
        ///  guarantee_trade(一口价、拍卖)
        ///  step(分阶段付款，万人团，阶梯团订单）
        ///  auto_delivery(自动发货)
        ///  ec(直冲)
        ///  cod(货到付款)
        ///  netcn_trade(万网交易)
        ///  instant_trade (即时到账)
        ///  b2c_cod(大商家货到付款)
        ///  nopaid（即时到帐/趣味猜交易类型）step (万人团) 
        ///  nopaid （无付款交易）
        ///  insurance_plus（保险）
        ///  pre_auth_type(预授权0元购) 
        /// </summary>
        public int TradeType { get; protected set; } = 0;

        /// <summary>
        /// 1:一般贸易 2：跨境保税 3：海外直邮
        /// </summary>
        public TradeModel TradeModel { get; protected set; }

        /// <summary>
        /// 
        /// </summary>
        public int IsPostGateDeclare { get; protected set; } = 0;

        /// <summary>
        /// 
        /// </summary>
        public bool IsCrossBondedDeclare { get; protected set; }

        /// <summary>
        /// 交易内部来源,一笔订单可能同时有以上多个标记，则以逗号分隔
        /// </summary>
        public TradeFrom TradeFrom { get; protected set; } = TradeFrom.Self;

        /// <summary>
        /// 商品价格。精确到2位小数；单位：元。 当一个trade对应多个order的时候，值为第一个交易明细中的商品的价格 
        /// </summary>
        public decimal Price { get; protected set; }

        /// <summary>
        /// 是否包含邮费。与available_confirm_fee同时使用。可选值:true(包含),false(不包含)
        /// </summary>
        public bool HasPostFee { get; protected set; } = true;

        /// <summary>
        /// 
        /// </summary>
        public bool HasTaxFee { get; protected set; }

        /// <summary>
        /// 创建交易时的物流方式
        ///  （交易完成前，物流方式有可能改变，但系统里的这个字段一直不变）。
        ///  可选值：
        ///  free(卖家包邮),
        ///  post(平邮),
        ///  express(快递),
        ///  ems(EMS),
        ///  virtual(虚拟发货)，
        /// </summary>
        public ShippingType ShippingType { get; protected set; } = ShippingType.Express;

        /// <summary>
        /// 支付类型。取值范围：
        ///   WEIXIN (微信支付)
        ///   ALIPAY (支付宝支付)
        ///   BANKCARDPAY (银行卡支付)
        ///   PEERPAY (代付)
        ///   CODPAY (货到付款)
        ///   BAIDUPAY (百度钱包支付)
        ///   PRESENTTAKE (直接领取赠品)
        ///   COUPONPAY（优惠券/码全额抵扣）
        ///   BULKPURCHASE（来自分销商的采购）
        /// </summary>
        public AQHG.Domain.ValueObjects.PayType PayType { get; protected set; }

        /// <summary>
        /// 商品金额（商品价格乘以数量的总金额）。精确到2位小数;单位:元。
        /// </summary>
        public decimal TotalFee { get; protected set; }

        /// <summary>
        /// 主订单关税税费 如果有多笔子订单的时候，这个为0，单笔的话则跟[order].tax_fee一样
        /// </summary>
        public decimal TaxFee { get; protected set; }

        /// <summary>
        /// 
        /// </summary>
        public decimal TaxPromotionFee { get; protected set; } = 0;

        /// <summary>
        /// 邮费。精确到2位小数;单位:元。
        /// </summary>
        public decimal PostFee { get; protected set; } = 0;

        /// <summary>
        /// 使用信用卡支付金额数
        /// </summary>
        public decimal CreditCardFee { get; protected set; }

        /// <summary>
        /// 实付金额。精确到2位小数;单位:元
        /// </summary>
        public decimal Payment { get; protected set; }

        /// <summary>
        /// 卖家实际收到的支付宝打款金额
        ///  （由于子订单可以部分确认收货，这个金额会随着子订单的确认收货而不断增加，
        ///  交易成功后=买家实付款-退款金额-交易佣金）。
        ///  精确到2位小数;单位:元。如:200.07，表示:200元7分
        /// </summary>
        public decimal ReceivedPayment { get; protected set; } = 0;

        /// <summary>
        /// 交易完成后退款的金额。单位：元，精确到分
        /// </summary>
        public decimal RefundFee { get; protected set; }

        /// <summary>
        /// 卖家手工调整金额，精确到2位小数，单位：元。如：200.07，表示：200元7分。来源于订单价格修改，如果有多笔子订单的时候，这个为0，单笔的话则跟[order].adjust_fee一样
        /// </summary>
        public decimal AdjustFee { get; protected set; } = 0;

        /// <summary>
        /// 付款时间。格式:yyyy-MM-dd HH:mm:ss。 订单的付款时间即为物流订单的创建时间。
        /// </summary>
        public Nullable<DateTime> PayTime { get; protected set; }

        public Nullable<DateTime> PayTimeout { get; protected set; }

        /// <summary>
        /// *外部交易编号
        /// </summary>
        public string OuterTradeId { get; protected set; }

        /// <summary>
        /// 支付单号
        /// </summary>
        public string PayNo { get; protected set; }

        /// <summary>
        /// 是否发货 拦截订单
        /// </summary>
        public int IsShip { get; protected set; } = 0;

        /// <summary>
        /// 是否多笔物流单
        /// </summary>
        public int IsPartCosign { get; protected set; } = 0;

        /// <summary>
        /// 卖家发货时间。格式:yyyy-MM-dd HH:mm:ss
        /// </summary>
        public Nullable<DateTime> ConsignTime { get; protected set; }

        public Nullable<DateTime> ConsignTimeout { get; protected set; }

        /// <summary>
        /// 交易结束时间。 交易成功时间(更新交易状态为成功的同时更新) 确认收货时间或者交易关闭时间 。格式:yyyy-MM-dd HH:mm:ss
        /// </summary>
        public Nullable<DateTime> EndTime { get; protected set; }

        public Nullable<DateTime> EndTimeout { get; protected set; }

        /// <summary>
        /// 
        /// </summary>
        public DateTime GmtCreated { get; protected set; } = DateTime.Now;

        /// <summary>
        /// 用户对订单的任何修改都会更新
        /// </summary>
        public DateTime GmtModified { get; protected set; } = DateTime.Now;

        /// <summary>
        /// 店铺ID
        /// </summary>
        public long ShopId { get; protected set; }

        /// <summary>
        /// 店铺名称
        /// </summary>
        public string ShopName { get; protected set; }

        /// <summary>
        /// 仓库id
        /// </summary>
        public int StoreId { get; protected set; }

        /// <summary>
        /// 交易状态。可选值: 
        ///  * TRADE_NO_CREATE_PAY(没有创建支付交易) 
        ///  * WAIT_BUYER_PAY(等待买家付款) 
        ///  * WAIT_PAY_RETURN (等待支付确认) 
        ///  * SELLER_CONSIGNED_PART(卖家部分发货)  拆单
        ///  * WAIT_SELLER_SEND_GOODS(等待卖家发货,即:买家已付款)
        ///  * WAIT_BUYER_CONFIRM_GOODS(等待买家确认收货,即:卖家已发货) 
        ///  * TRADE_BUYER_SIGNED(买家已签收,*货到付款专用) 
        ///  * TRADE_FINISHED(交易成功)
        ///  * TRADE_CLOSED(付款以后用户退款成功，交易自动关闭) 
        ///  * TRADE_CLOSED_BY_USER(付款以前，卖家或买家主动关闭交易)
        ///  * PAY_PENDING(国际信用卡支付付款确认中) 
        ///  * WAIT_GROUP（等待成团，即：买家已付款，等待成团）
        /// </summary>
        public TradeStatus Status { get; protected set; } = TradeStatus.Invalid;
        /// <summary>
        /// 订单异常描述
        /// </summary>
        public string MarkDesc { get; protected set; }

        public string GlobalId { get; protected set; }
        /// <summary>
        /// 是否自提
        /// </summary>
        public bool OwnDelivery { get; protected set; } = false;
        /// <summary>
        /// 特性
        /// </summary>
        public string Feature { get; private set; } = string.Empty;

        public virtual TradeShippingAddress ShippingAddress { get; protected set; }
        public virtual List<Order> Orders { get; protected set; }

        #endregion

        //        /// <summary>
        //        /// 记录订单数据统计
        //        /// </summary>
        //        public void RecordOrderStatistic(IEventBus eventBus = null, StatisticType statisticType = StatisticType.Created)
        //        {
        //            if (eventBus == null)
        //            {
        //                _eventBus = ServiceLocator.Instance.GetService<IEventBus>();
        //            }
        //            //添加创建订单数据统计
        //            Orders.ForEach(x =>
        //            {
        //                var commissionDetails = JsonConvert.DeserializeObject<List<CommissionDetail>>(x.CommissionDetail);
        //                commissionDetails.ForEach(async c =>
        //                {
        //                    // 创建订单，写入买家链路 分校等级佣金，1级记录 订单数量，佣金金额，2、3级写入佣金金额
        //                    var tradeStatisticEvent = new TradeStatisticEvent()
        //                    {
        //                        UserId = c.UserId,
        //                        UserType = c.UserType,
        //                        PayCount = 1d / Orders.Count,
        //                        StatisticType = statisticType,
        //                        Day = DateTime.Today,
        //                        OrderCountDetail = 1,
        //                        SaleAmountDetail = x.TotalFee,
        //                        Grade = c.Grade,
        //                        Commission = c.Commission
        //                    };
        //                    await _eventBus.Publish(tradeStatisticEvent);
        //                });
        //            });
        //        }

        /// <summary>
        /// 支付成功
        /// </summary>
        public async Task PayWithSuccessed(AQHG.Domain.ValueObjects.PayType payType, string payNo, DateTime payTime, decimal totalAmount, TradeFrom tradeFrom = TradeFrom.Self)
        {
            if (this.Status != TradeStatus.WaitBuyerPay)
            {
                throw new ArgumentException("禁止操作");
            }
            this.PayType = payType;
            this.PayTime = payTime;
            this.Status = TradeStatus.WaitSellerSendGoods;
            this.PayNo = payNo;
            this.ConsignTimeout = DateTime.Now.AddDays(3);
            this.GmtModified = DateTime.Now;
            this.PayTimeout = null;
            this.Orders.ForEach(x => x.PayWithSuccessed(payType));
            var inventoryAction = InventoryAction.Reduce;
            ReceivedPayment = totalAmount;
            if (tradeFrom != TradeFrom.Self)
            {
                inventoryAction = InventoryAction.DirectDecre;
            }

            //finish to do 实际扣除商品库存（商品和SKU库存）
            _busClient = ServiceLocator.Instance.GetService<IBusClient>();
            var skuInventorys = new List<SkuInventoryUpdateModel>();
            this.Orders.ForEach(x => skuInventorys.Add(new SkuInventoryUpdateModel { SkuId = x.SkuId, Quantity = x.Num }));
            var executeSequenceSuccess = true;
            var withholdQuantitySequenceErrorMsg = "";
            var withholdQuantitySequence = _busClient.ExecuteSequence(s => s
                .PublishAsync(new ItemInventoryUpdateWithOrderModel
                {
                    Skus = skuInventorys,
                    InventoryAction = inventoryAction
                })
                .When<WithholdQuantityFailedModel, MessageContext>(
                    (failed, context) =>
                    {
                        executeSequenceSuccess = false;
                        withholdQuantitySequenceErrorMsg = failed.ErrorMsg;
                        return Task.FromResult(true);
                    }, it => it.AbortsExecution())
                .Complete<WithholdQuantitySuccessedModel>());
            await withholdQuantitySequence.Task;
            if (!executeSequenceSuccess)
            {
                await _busClient.PublishAsync(new OperationLogModel { EntityId = Id.ToString(), CurrentUserId = BuyerId, Memo = "实际扣商品库存失败（支付成功时）", ErrorMsg = withholdQuantitySequenceErrorMsg });
                throw new ArgumentException("库存不足");
            }

            if (this.TradeModel == TradeModel.Bonded)
            {
                //to do（推送订单信息到海仓）
                //to do（推送订单信息到通联）
                //to do（推送订单信息到电子口岸）
            }
            }

        /// <summary>
        /// 创建物流单（支付完成后）
        /// </summary>
        /// <returns></returns>
        public async Task CreateLogisticsOrder()
        {
            _busClient = ServiceLocator.Instance.GetService<IBusClient>();

            //to do 调用物流服务创建物流单
            await _busClient.PublishAsync(new LogisticsOrderModel
            {
                TradeId = Id,
                SellerId = SellerId,
                SellerNick = SellerNick,
                BuyerId = BuyerId,
                BuyerNick = BuyerNick,
                LogisticsType = OwnDelivery ? LogisticsType.OffLine : LogisticsType.Online,
                ShippingType = this.ShippingType,
                FreightPayer = this.HasPostFee ? FreightType.Seller : FreightType.Buyer,
                ItemTitle = Title,
                StoreId = StoreId,
                TradeFrom = this.TradeFrom,
                OrderIds = this.Orders.Select(x => x.Id).ToList(),

                ReceiverAddress = ShippingAddress?.Address,
                ReceiverCity = ShippingAddress?.City,
                ReceiverCountry = ShippingAddress?.Country,
                ReceiverDistrict = ShippingAddress?.District,
                ReceiverMobile = ShippingAddress?.Mobile,
                ReceiverName = ShippingAddress?.ReceiverName,
                ReceiverPhone = ShippingAddress?.Phone,
                ReceiverRegionId = ShippingAddress?.RegionId ?? 0,
                ReceiverState = ShippingAddress?.State,
                ReceiverTown = ShippingAddress?.Town,
                ReceiverZip = ShippingAddress?.Zip,
            });
        }

        /// <summary>
        /// 支付超时
        /// </summary>
        public void PayWithTimeout()
        {
            if (this.Status != TradeStatus.WaitBuyerPay)
            {
                throw new ArgumentException("禁止操作");
            }
            this.Status = TradeStatus.TradeClosedAutomatical;
            this.MarkDesc = "订单未按时支付";
            this.GmtModified = DateTime.Now;
            this.Orders.ForEach(x => x.ClosedAutomatical());
        }

        /// <summary>
        /// 还原余额和库存
        /// </summary>
        public async Task ReductionBanlanceAndQuantity(bool isRestoreBalance = true)
        {
            _busClient = ServiceLocator.Instance.GetService<IBusClient>();
            var executeSequenceSuccess = true;
            //finish to do 还原临时扣除商品库存（商品和SKU库存）
            var skuInventorys = new List<SkuInventoryUpdateModel>();
            this.Orders.ForEach(x => skuInventorys.Add(new SkuInventoryUpdateModel { SkuId = x.SkuId, Quantity = x.Num }));
            var withholdQuantitySequenceErrorMsg = "";
            var withholdQuantitySequence = _busClient.ExecuteSequence(s => s
                 .PublishAsync(new ItemInventoryUpdateWithOrderModel
                 {
                     Skus = skuInventorys,
                     InventoryAction = InventoryAction.UnLock
                 })
                 .When<WithholdQuantityFailedModel, MessageContext>(
                     (failed, context) =>
                     {
                         executeSequenceSuccess = false;
                         withholdQuantitySequenceErrorMsg = failed.ErrorMsg;
                         return Task.FromResult(true);
                     }, it => it.AbortsExecution())
                 .Complete<WithholdQuantitySuccessedModel>());
            await withholdQuantitySequence.Task;
            if (!executeSequenceSuccess)
            {
                await _busClient.PublishAsync(new OperationLogModel { EntityId = Id.ToString(), Memo = "还原商品库存失败（支付超时时）", ErrorMsg = withholdQuantitySequenceErrorMsg });
                throw new ArgumentException("还原商品库存失败");
            }
        }

        /// <summary>
        /// 取消交易
        /// </summary>
        public async Task Cancel(TradeFrom tradeFrom = TradeFrom.Self)
        {
            if (tradeFrom == TradeFrom.Self)
            {
                if (this.Status != TradeStatus.WaitBuyerPay)
                {
                    throw new ArgumentException("禁止操作");
                }
                await ReductionBanlanceAndQuantity();
            }

            this.Status = TradeStatus.TradeColsedByUser;
            this.GmtModified = DateTime.Now;
            this.EndTime = DateTime.Now;
            this.Orders.ForEach(x => x.Cancel());
        }

        /// <summary>
        /// 删除交易
        /// </summary>
        public bool Delete(long userId)
        {
            if (this.Status == TradeStatus.TradeClosedAutomatical ||
                this.Status == TradeStatus.TradeColsedByUser ||
                this.Status == TradeStatus.TradeFinished)
            {
                if (userId == this.BuyerId )
                {
                    this.BuyerDeleted = true;
                }
                else if (userId == this.SellerId && !this.SellerDeleted)
                {
                    this.SellerDeleted = true;
                }
                else
                {
                    return false;
                }
                return true;
            }
            return false;
        }

        /// <summary>
        /// 确认发货
        /// </summary>
        public void ConfirmDelivery(string orderIds, bool isPartCosign, string shipingNo, string logisticsCompany, ShippingType shippingType)
        {
            if (this.Status != TradeStatus.WaitSellerSendGoods && this.Status != TradeStatus.SellerConsignedPart)
            {
                throw new ArgumentException("禁止操作");
            }
            if (isPartCosign)
            {
                this.Status = TradeStatus.SellerConsignedPart;
            }
            else
            {
                this.Status = TradeStatus.WaitBuyerConfirmGoods;
            }
            this.IsPartCosign = isPartCosign ? 1 : 0;
            this.IsShip = 1;
            this.ConsignTime = DateTime.Now;
            this.GmtModified = DateTime.Now;
            this.Orders.ForEach(async x => await x.ConfirmDelivery(isPartCosign, orderIds, shipingNo, logisticsCompany, shippingType));

            var isAllShip = this.Orders.Where(x => x.RefundStatus != OrderRefundStatus.RefundSuccessed && Status != TradeStatus.TradeClosedAutomatical).All(x => x.IsShip != 0);
            if (isAllShip)
            {
                this.Status = TradeStatus.WaitBuyerConfirmGoods;
            }
            if (this.Status == TradeStatus.WaitBuyerConfirmGoods)
            {
                this.ConsignTimeout = null;
                this.EndTimeout = DateTime.Now.AddDays(10);
                if (this.TradeModel == TradeModel.Post)
                {
                    this.EndTimeout = DateTime.Now.AddDays(20);
                }
            }
        }

        /// <summary>
        /// 确认发货完成
        /// </summary>
        public async Task ConfirmDeliveryed()
        {
            if (this.TradeFrom == TradeFrom.Self)
            {
                var skuInventorys = new List<SkuInventoryUpdateModel>();
                var executeSequenceSuccess = true;
                this.Orders.ForEach(x => skuInventorys.Add(new SkuInventoryUpdateModel { SkuId = x.SkuId, Quantity = x.Num }));
                _busClient = ServiceLocator.Instance.GetService<IBusClient>();
                var withholdQuantitySequenceErrorMsg = "";
                var withholdQuantitySequence = _busClient.ExecuteSequence(s => s
                    .PublishAsync(new ItemInventoryUpdateWithOrderModel
                    {
                        Skus = skuInventorys,
                        InventoryAction = InventoryAction.ReduceOccupy
                    })
                    .When<WithholdQuantityFailedModel, MessageContext>(
                        (failed, context) =>
                        {
                            executeSequenceSuccess = false;
                            withholdQuantitySequenceErrorMsg = "";
                            return Task.FromResult(true);
                        }, it => it.AbortsExecution())
                    .Complete<WithholdQuantitySuccessedModel>());
                await withholdQuantitySequence.Task;
                if (!executeSequenceSuccess)
                {
                    await _busClient.PublishAsync(new OperationLogModel { EntityId = Id.ToString(), Memo = "商品出库失败（确认发货时）", ErrorMsg = withholdQuantitySequenceErrorMsg });
                    throw new ArgumentException("商品出库失败");
                }
            }
        }

        /// <summary>
        /// 确认收货
        /// </summary>
        public void ConfirmGoods()
        {
            if (this.Status != TradeStatus.WaitBuyerConfirmGoods)
            {
                throw new ArgumentException("禁止操作");
            }
            this.Status = TradeStatus.TradeFinished;
            this.GmtModified = DateTime.Now;
            this.EndTime = DateTime.Now;
            this.EndTimeout = null;
            this.Orders.ForEach(x => x.ConfirmGoods());

            //            RecordOrderStatistic(statisticType: StatisticType.CommissionComformed);
        }

        /// <summary>
        /// 交易结算
        /// </summary>
        /// <returns></returns>
        public async Task ConfirmGoodsed()
        {
            //交易结算
            var tradeAmount = Mapper.Map<TradeAmount>(this);
            tradeAmount.OrderAmounts = Mapper.Map<List<OrderAmount>>(this.Orders);
//            tradeAmount.SumTotalCommission(CommissionDetail);
            _eventBus = ServiceLocator.Instance.GetService<IEventBus>();
            await _eventBus.Publish(tradeAmount);

            _busClient = ServiceLocator.Instance.GetService<IBusClient>();
            //finish to do 所属分销商增加销售明细（定时更新店铺业绩统计，每天执行一次昨天的订单）
//            await _busClient.PublishAsync(new DistributionShopSaleModel { ShopId = ShopId, UserId = SellerId, TradeId = Id, TotalFee = TotalFee, RefundFee = RefundFee, EndTime = EndTime.Value, CashCommission = CashCommission, VirtualCommission = VirtualCommission });
        }

        /// <summary>
        /// 资金结算
        /// </summary>
        /// <returns></returns>

        /// <summary>
        /// 调整价格
        /// </summary>
        public void AdjustedAmount(decimal adjustFee, string postFee)
        {
            if (this.Status != TradeStatus.WaitBuyerPay)
            {
                throw new ArgumentException("禁止操作");
            }
            this.AdjustFee = adjustFee - this.TotalFee;
            if (!string.IsNullOrWhiteSpace(postFee))
            {
                this.PostFee = decimal.Parse(postFee);
            }
            this.GmtModified = DateTime.Now;
            this.Orders.ForEach(x => x.AdjustedAmount(Math.Truncate((this.AdjustFee / this.Orders.Count) * 100) / 100));

            this.TaxFee = this.Orders.Sum(x => x.TaxFee);
            this.Payment = this.Orders.Sum(x => x.Payment) + this.PostFee;
            this.ReceivedPayment = Payment;
        }

        /// <summary>
        /// 修改商家（小二）备注
        /// </summary>
        /// <param name="remark"></param>
		public void ModifySellerMemo(string remark)
        {
            SellerMemo = remark;
            GmtModified = DateTime.Now;
        }

        /// <summary>
        /// 退款状态变更
        /// </summary>
        public void RefundChanged(ref Order order, long refundId, int refundNum, decimal refundFee, OrderRefundStatus orderRefundStatus, bool isAllRefund)
        {
            if (order.RefundStatus == orderRefundStatus)
            {
                return;
            }
            switch (orderRefundStatus)
            {
                case OrderRefundStatus.Refunding:
                    if (this.Status == TradeStatus.WaitSellerSendGoods)
                    {
                        ConsignTimeout = DateTime.Now.AddDays(3);
                    }
                    if (this.Status == TradeStatus.SellerConsignedPart || this.Status == TradeStatus.WaitBuyerConfirmGoods)
                    {
                        EndTimeout = DateTime.Now.AddDays(3);
                    }
                    break;
                case OrderRefundStatus.RefundSuccessed:
                    RefundFee += refundFee;
                    order.ClosedAutomatical();
                    break;
                case OrderRefundStatus.RefundClosed:
                    if (Status == TradeStatus.WaitSellerSendGoods)
                    {
                        refundId = 0;
                        orderRefundStatus = OrderRefundStatus.NoRefund;
                    }
                    break;
            }
            if (isAllRefund)
            {
                this.Status = TradeStatus.TradeClosedAutomatical;
                this.MarkDesc = "申请退款并成功";
                this.GmtModified = DateTime.Now;
                this.EndTime = DateTime.Now;
                this.EndTimeout = null;
                this.Orders.ForEach(x => x.ClosedAutomatical());
            }
            order.RefundChanged(refundId, orderRefundStatus);
            this.GmtModified = DateTime.Now;
            return;
        }

        public string GetTradeStatus()
        {
            switch (this.Status)
            {
                //case TradeStatus.SellerConsignedPart:
                //case TradeStatus.WaitBuyerConfirmGoods:
                //    return "待收货";
                case TradeStatus.TradeClosedAutomatical:
                case TradeStatus.TradeColsedByUser:
                    return "交易关闭";
                default:
                    return this.Status.GetDisplayName();
            }
        }
        }
}
