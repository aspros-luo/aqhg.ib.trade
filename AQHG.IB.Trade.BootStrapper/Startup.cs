using System.Collections.Generic;
using AQHG.IB.DTOs;
using AQHG.IB.DTOs.Item;
using AQHG.IB.DTOs.Trade;
using AQHG.IB.Trade.Application.DTOs;
using AQHG.IB.Trade.Application.DTOs.BuildTrade;
using AQHG.IB.Trade.Application.DTOs.Cart;
using AQHG.IB.Trade.Application.DTOs.Purchase;
using AQHG.IB.Trade.Application.DTOs.Trade;
using AQHG.IB.Trade.Application.Interfaces;
using AQHG.IB.Trade.Application.Services;
using AQHG.IB.Trade.Domain;
using AQHG.IB.Trade.Domain.DomainEvents;
using AQHG.IB.Trade.Domain.DomainServices;
using AQHG.IB.Trade.Domain.EventHandlers;
using AQHG.IB.Trade.Domain.Events;
using AQHG.IB.Trade.Domain.Promotion;
using AQHG.IB.Trade.Domain.Purchase;
using AQHG.IB.Trade.Domain.Trade;
using AQHG.IB.Trade.Infrastructure;
using AQHG.IB.Trade.Query.Interfaces;
using AQHG.IB.Trade.Query.Sevices;
using AQHG.IB.Trade.Repository;
using AQHG.IB.Trade.Repository.Interfaces;
using AQHG.IB.Trade.ServiceAgent;
using AQHG.IB.Trade.ServiceAgent.Interfaces;
using AQHG.Infrastructure.Common.Core;
using AQHG.Infrastructure.Core;
using AQHG.Infrastructure.Interfaces.Core;
using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using MySql.Data.EntityFrameworkCore.Extensions;

namespace AQHG.IB.Trade.BootStrapper
{
    public static class Startup
    {
        public static void Configure(this IServiceCollection services, string connectionString, bool isScope = true)
        {
            services.AddDbContext<TradeDbContext>(options =>
                options.UseMySQL(connectionString, b => b.MigrationsAssembly("AQHG.IB.Trade.WebApi"))
            );
            if (isScope)
            {
                services.AddScoped<IUnitOfWork, UnitOfWork>();
                services.AddScoped<IDbContext, TradeDbContext>();
                services.AddScoped<IWorkContext, WorkContext>();
            }
            else
            {
                services.AddTransient<IUnitOfWork, UnitOfWork>();
                services.AddTransient<IDbContext, TradeDbContext>();
                services.AddTransient<IWorkContext, WorkContext>();
            }

            services.AddTransient<ICartRepository, CartRepository>();
            services.AddTransient<ITradeRepository, TradeRepository>();
            services.AddTransient<IRefundRepository, RefundRepository>();
            services.AddTransient<IOrderAmountRepository, OrderAmountRepository>();
            services.AddTransient<ITradeAmountRepository, TradeAmountRepository>();
            services.AddTransient<IPurchaseCartRepository, PurchaseCartRepository>();
            services.AddTransient<IPurchaseRepository, PurchaseRepository>();

            services.AddTransient<ICartService, CartService>();
            services.AddTransient<ITradeService, TradeService>();
            services.AddTransient<IRefundService, RefundService>();

            services.AddTransient<ICommodityService, CommodityService>();

            services.AddTransient<IShopService, ShopService>();
            services.AddTransient<IUserService, UserService>();
            services.AddTransient<ILogisticsService, LogisticsService>();
            services.AddTransient<IPromotionService, PromotionService>();

            services.AddTransient<ICartQuerySerivce, CartQuerySerivce>();

            services.AddTransient<ICreateTradeService, CreateTradeService>();
            services.AddTransient<IApplyRefundService, ApplyRefundService>();
            services.AddTransient<ITradeOperateService, TradeOperateService>();
            services.AddTransient<IRefundFinishedService, RefundFinishedService>();

            services.AddTransient<IEventBus, EventBus>();
            services.AddTransient<IEventHandler<TradeAmount>, TradeFinishedEventHandler>();
            services.AddTransient<IEventHandler<RefundChanagedEvent>, RefundChanagedEventHandler>();
            services.AddTransient<IEventHandler<RefundCancelEvent>, RefundCancelEventHandler>();
            services.AddTransient<IEventHandler<PurchaseCartCreateEvent>, PurchaseCartCreateEventHandler>();

            ConfigureMapper();
        }

        private static void ConfigureMapper()
        {
            Mapper.Initialize(cfg =>
            {
                cfg.CreateMap<ItemDTO, ItemInCartModel>()
                    .ForMember(dest => dest.ApproveStatus, opt => opt.MapFrom(src => src.ApproveStatus))
                    .ForMember(dest => dest.TradeModel, opt => opt.MapFrom(src => src.TradeModel.GetKeyValue()));

                cfg.CreateMap<ShopDTO, ShopInfo>()
                    .ForMember(dest => dest.ShopUserId, opt => opt.MapFrom(src => src.UserId))
                    .ForMember(dest => dest.ShopUserName, opt => opt.MapFrom(src => src.UserName));

                cfg.CreateMap<ItemDTO, BuildItem>()
                    .ForMember(dest => dest.TradeModel, opt => opt.MapFrom(src => src.TradeModel.GetKeyValue()));

                cfg.CreateMap<PostItemTradeWithSplitDTO, ItemTradeDTO>()
                    .ForMember(dest => dest.TradeModel, opt => opt.MapFrom(src => src.TradeModel.GetKeyValue()));

                cfg.CreateMap<ItemDTO, CartItemDTO>()
                    .ForMember(dest => dest.ApproveStatus, opt => opt.MapFrom(src => src.ApproveStatus))
                    .ForMember(dest => dest.TradeModel, opt => opt.MapFrom(src => src.TradeModel.GetKeyValue()));

                cfg.CreateMap<Domain.Trade.Trade, TradeSellerDTO>()
                    .ForMember(dest => dest.Created, opt => opt.MapFrom(src => src.GmtCreated))
                    .ForMember(dest => dest.TradeModel, opt => opt.MapFrom(src => src.TradeModel.GetKeyValue()))
                    .ForMember(dest => dest.Status, opt => opt.MapFrom(src => src.Status.GetKeyValue()))
                    .ForMember(dest => dest.Memo, opt => opt.MapFrom(src => src.BuyerMemo))
                    .ForMember(dest => dest.Remark, opt => opt.MapFrom(src => src.SellerMemo))
                    ;

                cfg.CreateMap<Domain.Trade.Trade, TradeDetailSellerDTO>()
                    .ForMember(dest => dest.PayTimeoutMs, opt => opt.MapFrom(src => src.PayTimeout.HasValue ? src.PayTimeout.Value.GetTotalMilliseconds() : 0))
                    .ForMember(dest => dest.ConsignTimeoutMs, opt => opt.MapFrom(src => src.ConsignTimeout.HasValue ? src.ConsignTimeout.Value.GetTotalMilliseconds() : 0))
                    .ForMember(dest => dest.EndTimeoutMs, opt => opt.MapFrom(src => src.EndTimeout.HasValue ? src.EndTimeout.Value.GetTotalMilliseconds() : 0))
                    .ForMember(dest => dest.Created, opt => opt.MapFrom(src => src.GmtCreated))
                    .ForMember(dest => dest.PayType, opt => opt.MapFrom(src => src.PayType.GetKeyValue()))
                    .ForMember(dest => dest.TradeModel, opt => opt.MapFrom(src => src.TradeModel.GetKeyValue()))
                    .ForMember(dest => dest.Status, opt => opt.MapFrom(src => src.Status.GetKeyValue()))
                    .ForMember(dest => dest.Memo, opt => opt.MapFrom(src => src.BuyerMemo))
                    .ForMember(dest => dest.Remark, opt => opt.MapFrom(src => src.SellerMemo))
                    ;

                cfg.CreateMap<Domain.Order, OrderSellerDTO>()
                    .ForMember(dest => dest.RefundStatus, opt => opt.MapFrom(src => src.RefundStatus.GetKeyValue()))
                    .ForMember(dest => dest.Status, opt => opt.MapFrom(src => src.Status.GetKeyValue()))
                    ;

                cfg.CreateMap<Domain.Order, OrderDetailSellerDTO>()
                    .ForMember(dest => dest.OrderId, opt => opt.MapFrom(src => src.OrderId.ToString()))
                    .ForMember(dest => dest.RefundStatus, opt => opt.MapFrom(src => src.RefundStatus.GetKeyValue()))
                    .ForMember(dest => dest.Status, opt => opt.MapFrom(src => src.Status.GetKeyValue()))
                    ;

                cfg.CreateMap<Domain.Trade.Trade, TradeDTO>()
                    .ForMember(dest => dest.Created, opt => opt.MapFrom(src => src.GmtCreated))
                    .ForMember(dest => dest.TradeModel, opt => opt.MapFrom(src => src.TradeModel.GetKeyValue()))
                    .ForMember(dest => dest.TradeStatus, opt => opt.MapFrom(src => src.Status))
                    .AfterMap((src, dest) => dest.Status = src.GetTradeStatus());

                cfg.CreateMap<Domain.Trade.Trade, TradeDetailDTO>()
                    .ForMember(dest => dest.TradeStatus, opt => opt.MapFrom(src => src.Status))
                    .ForMember(dest => dest.PayTimeoutMs, opt => opt.MapFrom(src => src.PayTimeout.HasValue ? src.PayTimeout.Value.GetTotalMilliseconds() : 0))
                    .ForMember(dest => dest.PayNo, opt => opt.MapFrom(src => src.PayNo))
                    .ForMember(dest => dest.Created, opt => opt.MapFrom(src => src.GmtCreated))
                    .ForMember(dest => dest.PayType, opt => opt.MapFrom(src => src.PayType.GetKeyValue()))
                    .ForMember(dest => dest.TradeModel, opt => opt.MapFrom(src => src.TradeModel.GetKeyValue()))
                    .ForMember(dest => dest.Status, opt => opt.MapFrom(src => src.Status.GetKeyValue()))
                    .ForMember(dest => dest.Memo, opt => opt.MapFrom(src => src.BuyerMemo))
                    ;

                cfg.CreateMap<Domain.Order, OrderDTO>()
                    .ForMember(dest => dest.OrderId, opt => opt.MapFrom(src => src.OrderId.ToString()))
                    .ForMember(dest => dest.RefundStatus, opt => opt.MapFrom(src => src.RefundStatus.GetKeyValue()))
                    .ForMember(dest => dest.OrderRefundStatus, opt => opt.MapFrom(src => src.RefundStatus))

                    .AfterMap((src, dest) => dest.OrderOperate = src.GetOrderOperate());

                cfg.CreateMap<Domain.Order, OrderDetailDTO>()
                    .ForMember(dest => dest.RefundStatus, opt => opt.MapFrom(src => src.RefundStatus.GetKeyValue()))
                    .ForMember(dest => dest.OrderId, opt => opt.MapFrom(src => src.OrderId.ToString()))
                    .AfterMap((src, dest) => dest.OrderOperate = src.GetOrderOperate());

                cfg.CreateMap<Domain.Order, OrderSimpleDTO>()
                    .ForMember(dest => dest.OrderId, opt => opt.MapFrom(src => src.OrderId.ToString()))
                    .ForMember(dest => dest.Status, opt => opt.MapFrom(src => src.Status.GetKeyValue()))
                    ;

                cfg.CreateMap<PostTradeContactDTO, TradeContact>();

                cfg.CreateMap<TradeContact, PostTradeContactDTO>();


                cfg.CreateMap<PostTradeShippingAddressDTO, TradeShippingAddress>();

                cfg.CreateMap<TradeShippingAddress, ShippingAddressDTO>()
                    .AfterMap((src, dest) => dest.Address = src.GetDetailAddress())
                    .AfterMap((src, dest) => dest.Post = src.Zip)
                    .ForMember(dest => dest.Phone, opt => opt.MapFrom(src => src.Mobile));

                cfg.CreateMap<TradeShippingAddress, ShippingAddressSellerDTO>()
                    .AfterMap((src, dest) => dest.DetailAddress = src.GetDetailAddress());

                cfg.CreateMap<PromotionDTO, Promotion>()
                    .ForMember(dest => dest.PromotionAmount, opt => opt.MapFrom(src => src.PaidPromotionFee))
                    .ForMember(dest => dest.PromotionDescription, opt => opt.MapFrom(src => src.Description))
                    ;

                cfg.CreateMap<Promotion,PromotionDTO>()
                    .ForMember(dest => dest.PaidPromotionFee, opt => opt.MapFrom(src => src.PromotionAmount))
                    .ForMember(dest => dest.Description, opt => opt.MapFrom(src => src.PromotionDescription))
                    ;

                cfg.CreateMap<Domain.Order, TradeOrderDTO>()
                      .ForMember(dest => dest.OrderRefundStatus, opt => opt.MapFrom(src => src.RefundStatus))
                    ;

                cfg.CreateMap<Domain.Order, TradeOrdersDTO>()
                    .ForMember(dest => dest.OrderId, opt => opt.MapFrom(src => src.OrderId.ToString()))
                   .ForMember(dest => dest.Status, opt => opt.MapFrom(src => src.Status.GetKeyValue()))
                 ;

                cfg.CreateMap<Domain.Trade.Trade, TradeAmount>();

                cfg.CreateMap<Domain.Order, OrderAmount>();

                cfg.CreateMap<Domain.Trade.Trade, TradeAdjustedDTO>()
                    .ForMember(dest => dest.Status, opt => opt.MapFrom(src => src.Status.GetKeyValue()));

                cfg.CreateMap<Domain.Refund, RefundDTO>()
                    .ForMember(dest => dest.TradeModel, opt => opt.MapFrom(src => src.TradeModel.GetKeyValue()))
                    .ForMember(dest => dest.RefundStatus, opt => opt.MapFrom(src => src.RefundStatus.GetKeyValue()))
                    .ForMember(dest => dest.Created, opt => opt.MapFrom(src => src.GmtCreated))
                    .ForMember(dest => dest.RefundType, opt => opt.MapFrom(src => src.RefundType.GetKeyValue()))
                    .ForMember(dest => dest.CommissionFee, opt => opt.MapFrom(src => src.CashCommission + src.VirtualCommission));

                cfg.CreateMap<Domain.Refund, RefundDeatilDTO>()
                    .AfterMap((src, dest) => dest.RefundPicUrls = src.GetRefundPicUrls())
                    .AfterMap((src, dest) => dest.ShippingPicUrls = src.GetShippingPicUrls())
                    .AfterMap((src, dest) => dest.RefundOperate = src.GetRefundOperate())
                    .ForMember(dest => dest.SellerTimeoutMs, opt => opt.MapFrom(src => src.SellerTimeout.HasValue ? src.SellerTimeout.Value.GetTotalMilliseconds() : 0))
                    .ForMember(dest => dest.TradeModel, opt => opt.MapFrom(src => src.TradeModel.GetKeyValue()))
                    .ForMember(dest => dest.RefundStatus, opt => opt.MapFrom(src => src.RefundStatus.GetKeyValue()))
                    .ForMember(dest => dest.Created, opt => opt.MapFrom(src => src.GmtCreated))
                    .ForMember(dest => dest.GoodStatus, opt => opt.MapFrom(src => src.GoodStatus.GetKeyValue()))
                    .ForMember(dest => dest.ShippingType, opt => opt.MapFrom(src => src.ShippingType.GetKeyValue()))
                    .ForMember(dest => dest.RefundType, opt => opt.MapFrom(src => src.RefundType.GetKeyValue()))
                    .ForMember(dest => dest.CommissionFee, opt => opt.MapFrom(src => src.CashCommission + src.VirtualCommission));

                cfg.CreateMap<Domain.Refund, RefundSellerDTO>()
                    .ForMember(dest => dest.Created, opt => opt.MapFrom(src => src.GmtCreated))
                    .ForMember(dest => dest.OrderStatus, opt => opt.MapFrom(src => src.OrderStatus.GetKeyValue()))
                   .ForMember(dest => dest.RefundStatus, opt => opt.MapFrom(src => src.RefundStatus.GetKeyValue()))
                   .ForMember(dest => dest.RefundType, opt => opt.MapFrom(src => src.RefundType.GetKeyValue()));

                cfg.CreateMap<Domain.Refund, RefundDetailSellerDTO>()
                    .AfterMap((src, dest) => dest.RefundPicUrls = src.GetRefundPicUrls())
                    .AfterMap((src, dest) => dest.ShippingPicUrls = src.GetShippingPicUrls())
                    .AfterMap((src, dest) => dest.RefundOperate = src.GetManageRefundOperate())
                    .ForMember(dest => dest.SellerTimeoutMs, opt => opt.MapFrom(src => src.SellerTimeout.HasValue ? src.SellerTimeout.Value.GetTotalMilliseconds() : 0))
                    .ForMember(dest => dest.Created, opt => opt.MapFrom(src => src.GmtCreated))
                    .ForMember(dest => dest.ShippingType, opt => opt.MapFrom(src => src.ShippingType.GetKeyValue()))
                    .ForMember(dest => dest.TradeModel, opt => opt.MapFrom(src => src.TradeModel.GetKeyValue()))
                    .ForMember(dest => dest.GoodStatus, opt => opt.MapFrom(src => src.GoodStatus.GetKeyValue()))
                    .ForMember(dest => dest.RefundStatus, opt => opt.MapFrom(src => src.RefundStatus.GetKeyValue()))
                    .ForMember(dest => dest.RefundType, opt => opt.MapFrom(src => src.RefundType.GetKeyValue()));

                cfg.CreateMap<Domain.RefundMessage, RefundMessageDTO>()
                    .ForMember(dest => dest.Created, opt => opt.MapFrom(src => src.GmtCreated));

                cfg.CreateMap<Domain.Trade.Trade, TradeInfoDTO>()
                   .ForMember(dest => dest.Created, opt => opt.MapFrom(src => src.GmtCreated))
                   ;

                cfg.CreateMap<Order, PurchaseCartCreateEvent>()
                   .ForMember(dest => dest.PropName, opt => opt.MapFrom(src => src.PropertiesName))
                   ;

                cfg.CreateMap<PurchaseCart, PurchaseCartDTO>();

                cfg.CreateMap<PurchaseOrder, PurchaseOrderDTO>()
                  .ForMember(dest => dest.PropName, opt => opt.MapFrom(src => src.SkuProperties))
                  ;

                cfg.CreateMap<Purchase, PurchaseDTO>()
                    .ForMember(dest => dest.Orders, opt => opt.MapFrom(src => Mapper.Map<List<PurchaseOrderDTO>>(src.PurchaseOrders)))
                    .ForMember(dest => dest.OrderCount, opt => opt.MapFrom(src => src.PurchaseOrders.Count))
                    .ForMember(dest => dest.Created, opt => opt.MapFrom(src => src.GmtCreated))
                    ;
            });
        }
    }
}
