using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using AQHG.IB.Trade.Domain;
using AQHG.IB.Trade.Domain.Trade;

namespace AQHG.IB.Trade.Infrastructure.MapConfigurations
{
    public class TradeMap:EntityMappingConfiguration<Domain.Trade.Trade>
    {
        public override void Map(EntityTypeBuilder<Domain.Trade.Trade> builder)
        {
            //表名
            builder.ToTable("trades");
            //属性
            builder.HasKey(p => p.TradeId); builder.Property(p => p.TradeId).IsRequired().HasColumnName("trade_id");
            builder.Property(p => p.ItemId).HasColumnName("item_id");
            builder.Property(p => p.SellerId).HasColumnName("seller_id");
            builder.Property(p => p.SellerNick).HasMaxLength(60).HasColumnName("seller_nick");
            builder.Property(p => p.SellerMemo).HasColumnName("seller_memo");
            builder.Property(p => p.SellerDeleted).HasColumnName("seller_deleted");
            builder.Property(p => p.BuyerId).HasColumnName("buyer_id");
            builder.Property(p => p.BuyerNick).HasMaxLength(300).HasColumnName("buyer_nick");
            builder.Property(p => p.BuyerMemo).HasColumnName("buyer_momo");
            builder.Property(p => p.BuyerDeleted).HasColumnName("buyer_deleted");
            builder.Property(p => p.Title).HasMaxLength(180);
            builder.Property(p => p.PicUrl).HasMaxLength(384).HasColumnName("pic_url");
            builder.Property(p => p.Num);
            builder.Property(p => p.TradeType).HasColumnName("trade_type");
            builder.Property(p => p.TradeModel).HasColumnName("trade_model");
            builder.Property(p => p.IsPostGateDeclare).HasColumnName("is_post_gate_declare");
            builder.Property(p => p.IsCrossBondedDeclare).HasColumnName("is_cross_bonded_declare");
            builder.Property(p => p.TradeFrom).HasColumnName("trade_from");
            builder.Property(p => p.Price);
            builder.Property(p => p.HasPostFee).HasColumnName("has_post_fee");
            builder.Property(p => p.HasTaxFee).HasColumnName("has_tax_fee");
            builder.Property(p => p.ShippingType).HasColumnName("shipping_type");
            builder.Property(p => p.PayType).HasColumnName("pay_type");
            builder.Property(p => p.TotalFee).HasColumnName("total_fee");
            builder.Property(p => p.TaxFee).HasColumnName("tax_fee");
            builder.Property(p => p.TaxPromotionFee).HasColumnName("tax_promotion_fee");
            builder.Property(p => p.PostFee).HasColumnName("post_fee");
            builder.Property(p => p.CreditCardFee).HasColumnName("credit_card_fee");
            builder.Property(p => p.Payment);
            builder.Property(p => p.ReceivedPayment).HasColumnName("received_payment");
            builder.Property(p => p.RefundFee).HasColumnName("refund_fee");
            builder.Property(p => p.AdjustFee).HasColumnName("adjust_fee");
            builder.Property(p => p.PayTime).HasColumnName("pay_time");
            builder.Property(p => p.PayTimeout).HasColumnName("pay_timeout");
            builder.Property(p => p.OuterTradeId).HasMaxLength(192).HasColumnName("outer_trade_id");
            builder.Property(p => p.PayNo).HasMaxLength(192).HasColumnName("pay_no");
            builder.Property(p => p.IsShip).HasColumnName("is_ship");
            builder.Property(p => p.IsPartCosign).HasColumnName("is_part_cosign");
            builder.Property(p => p.ConsignTime).HasColumnName("consign_time");
            builder.Property(p => p.ConsignTimeout).HasColumnName("consign_timeout");
            builder.Property(p => p.EndTime).HasColumnName("end_time");
            builder.Property(p => p.EndTimeout).HasColumnName("end_timeout");
            builder.Property(p => p.GmtCreated).HasColumnName("gmt_created");
            builder.Property(p => p.GmtModified).HasColumnName("gmt_modified");
            builder.Property(p => p.ShopId).HasColumnName("shop_id");
            builder.Property(p => p.ShopName).HasMaxLength(50).HasColumnName("shop_name");
            builder.Property(p => p.StoreId).HasColumnName("store_id");
            builder.Property(p => p.MarkDesc).HasColumnName("mark_desc");
            builder.Property(p => p.GlobalId).HasColumnName("global_id");
            builder.Property(p => p.OwnDelivery).HasColumnName("own_delivery");          
            builder.Property(p => p.Status);
            builder.Property(p => p.Feature).HasColumnName("feature");
            builder.HasMany(i => i.Orders).WithOne(i => i.Trade).HasForeignKey(i => i.TradeId);
            builder.HasOne(i => i.ShippingAddress).WithOne(i => i.Trade).HasForeignKey<TradeShippingAddress>(x => x.TradeId);
            builder.HasOne(i => i.Contact).WithOne(i => i.Trade).HasForeignKey<TradeContact>(x => x.TradeId);
        }
    }
}
