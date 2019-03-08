using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using AQHG.IB.Trade.Application.DTOs;
using AutoMapper;
using AQHG.IB.Trade.ServiceAgent;
using AQHG.IB.Trade.Domain.ValueObjects;
using AQHG.Infrastructure.Interfaces.Core;
using AQHG.IB.Trade.Repository.Interfaces;
using Microsoft.EntityFrameworkCore;
using AQHG.WL.Domain.ValueObjects;
using RawRabbit;
using AQHG.WL.Fund.DTOs;
using AQHG.WL.Fund.MessageModels;
using RawRabbit.Operations.MessageSequence;
using RawRabbit.Enrichers.MessageContext.Context;
using AQHG.WL.Log.MessageModels;
using AQHG.WL.Item.MessageModels;
using AQHG.WL.Distribution.DTOs;
using System.Linq;
using AQHG.IB.Trade.ServiceAgent.Interfaces;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace AQHG.IB.Trade.Domain.DomainServices
{
    public class TradeOperateService : ITradeOperateService
    {
        private IWorkContext _workContext;
        private readonly ITradeRateService _tradeRateService;
        public TradeOperateService(IWorkContext workContext, ITradeRateService tradeRateService)
        {
            _workContext = workContext;
            _tradeRateService = tradeRateService;
        }

        public string GetTradeOperate(TradeStatus status, long userId, UserType userType, long buyerId, bool isRefunding = false, bool ownDelivery = false, long tradeId = 0)
        {
            if (userId != buyerId)
            {
                return "";
            }
            switch (status)
            {
                case TradeStatus.WaitBuyerPay:
                    return "cancle_order:取消订单,pay:支付";
                case TradeStatus.SellerConsignedPart:
                    if (ownDelivery)
                    {
                        return "";
                    }
                    return "view_logistics:查看物流";
                case TradeStatus.WaitSellerSendGoods:
                    return "";
                case TradeStatus.WaitBuyerConfirmGoods:
                    if (isRefunding)
                    {
                        if (ownDelivery)
                        {
                            return "";
                        }
                        return "view_logistics:查看物流";
                    }
                    if (ownDelivery)
                    {
                        return "confirm_goods:确认收货";
                    }
                    return "view_logistics:查看物流,confirm_goods:确认收货";
                case TradeStatus.TradeFinished:
                    var result = _tradeRateService.GetTradeRateByTradeId(tradeId, userId).Result;
                    var json = JObject.Parse(result);
                    var haveComment = json["haveComment"].ToObject<bool>();
                    var haveAppendComment = json["haveAppendComment"].ToObject<bool>();
                    if (userType == UserType.Distributor || userType == UserType.Mentor)
                    {
                        if (ownDelivery)
                        {
                            if (!haveComment) { return "comment_trade:立即评价"; }
                            return !haveAppendComment ? "append_trade:追加评价" : "";
                        }
                        if (!haveComment) { return "view_logistics:查看物流,comment_trade:立即评价"; }
                        return !haveAppendComment ? "view_logistics:查看物流,append_trade:追加评价" : "view_logistics:查看物流";
                    }
                    if (ownDelivery)
                    {
                        if (!haveComment) { return "delete_order:删除订单,comment_trade:立即评价"; }
                        return !haveAppendComment ? "delete_order:删除订单,append_trade:追加评价" : "delete_order:删除订单";
                    }
                    if (!haveComment) { return "delete_order:删除订单,view_logistics:查看物流,comment_trade:立即评价"; }
                    return !haveAppendComment ? "delete_order:删除订单,view_logistics:查看物流,append_trade:追加评价" : "delete_order:删除订单,view_logistics:查看物流";
                case TradeStatus.TradeClosedAutomatical:
                case TradeStatus.TradeColsedByUser:
                    if (userType == UserType.Distributor || userType == UserType.Mentor)
                    {
                        return "";
                    }
                    return "delete_order:删除订单";
                case TradeStatus.Invalid:
                case TradeStatus.WaitCustomDeclare:
                case TradeStatus.WaitPayConfirm:
                    return "";
                default:
                    return "";
            }
        }
    }
}
