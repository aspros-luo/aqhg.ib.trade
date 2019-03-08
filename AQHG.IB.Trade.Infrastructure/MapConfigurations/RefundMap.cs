using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using AQHG.IB.Trade.Domain;

namespace AQHG.IB.Trade.Infrastructure.MapConfigurations
{
    public class RefundMap:EntityMappingConfiguration<Domain.Refund>
    {
        public override void Map(EntityTypeBuilder<Domain.Refund> builder)
        {
            //表名
            builder.ToTable("refunds");
            //属性
            builder.HasKey(p => p.RefundId); builder.Property(p => p.RefundId).IsRequired().ValueGeneratedOnAdd().HasColumnName("refund_id");
            builder.Property(p => p.TradeId).HasColumnName("trade_id");
            builder.Property(p => p.OrderId).HasColumnName("order_id");
            builder.Property(p => p.OuterTradeId).HasMaxLength(192).HasColumnName("outer_trade_id");
            builder.Property(p => p.PayNo).HasMaxLength(192).HasColumnName("pay_no");
            builder.Property(p => p.CsStatus).HasColumnName("cs_status");
            builder.Property(p => p.SellerId).HasColumnName("seller_id");
            builder.Property(p => p.SellerNick).HasMaxLength(60).HasColumnName("seller_nick");
            builder.Property(p => p.BuyerId).HasColumnName("buyer_id");
            builder.Property(p => p.BuyerNick).HasMaxLength(60).HasColumnName("buyer_nick");
            builder.Property(p => p.PostFee).HasColumnName("post_fee");
            builder.Property(p => p.PicUrl).HasColumnName("pic_url");
            builder.Property(p => p.OrderStatus).HasColumnName("order_status");
            builder.Property(p => p.RefundStatus).HasColumnName("refund_status");
            builder.Property(p => p.GoodStatus).HasColumnName("good_status");
            builder.Property(p => p.RefundType).HasColumnName("refund_type");
            builder.Property(p => p.HasReturnGoods).HasColumnName("has_return_goods");
            builder.Property(p => p.RefundFee).HasColumnName("refund_fee");
            builder.Property(p => p.TotalFee).HasColumnName("total_fee");
            builder.Property(p => p.Payment).HasColumnName("payment");
            builder.Property(p => p.Reason).HasMaxLength(300);
            builder.Property(p => p.Description).HasMaxLength(300);
            builder.Property(p => p.RefundPhase).HasColumnName("refund_phase");
            builder.Property(p => p.RefundVersion).HasMaxLength(60).HasColumnName("refund_version");
            builder.Property(p => p.OuterItemId).HasMaxLength(192).HasColumnName("outer_item_id");
            builder.Property(p => p.ItemId).HasColumnName("item_id");
            builder.Property(p => p.SkuId).HasColumnName("sku_id");
            builder.Property(p => p.Title).HasMaxLength(180);
            builder.Property(p => p.PropertiesName).HasMaxLength(384).HasColumnName("properties_name");
            builder.Property(p => p.Price);
            builder.Property(p => p.Num);
            builder.Property(p => p.RefundNum).HasColumnName("refund_num");
            builder.Property(p => p.ReturnGoodsTime).HasColumnName("return_goods_time");
            builder.Property(p => p.ShippingType).HasColumnName("shipping_type");
            builder.Property(p => p.CompanyName).HasMaxLength(150).HasColumnName("company_name");
            builder.Property(p => p.ShippingNo).HasMaxLength(96).HasColumnName("shipping_no");
            builder.Property(p => p.ReturnGoodsAddress).HasMaxLength(768).HasColumnName("return_goods_address");
            builder.Property(p => p.ReturnGoodsZip).HasMaxLength(6).HasColumnName("return_goods_zip");
            builder.Property(p => p.ReturnGoodsPhone).HasMaxLength(30).HasColumnName("return_goods_phone");
            builder.Property(p => p.ReturnGoodsReceiverName).HasMaxLength(50).HasColumnName("return_goods_receiver_name");
            builder.Property(p => p.GmtCreated).HasColumnName("gmt_created");
            builder.Property(p => p.GmtModified).HasColumnName("gmt_modified");
            builder.Property(p => p.OrderTime).HasColumnName("order_time");
            builder.Property(p => p.TaxRate).HasColumnName("tax_rate");
            builder.Property(p => p.TaxFee).HasColumnName("tax_fee");
            builder.Property(p => p.TradeModel).HasColumnName("trade_model");
            builder.Property(p => p.BuyerTimeout).HasColumnName("buyer_timeout");
            builder.Property(p => p.SellerTimeout).HasColumnName("seller_timeout");
            builder.Property(p => p.CashCommission).HasColumnName("cash_commission");
            builder.Property(p => p.VirtualCommission).HasColumnName("virtual_commission");
            builder.Property(p => p.CashBalanceFee).HasColumnName("cash_balance_fee");
            builder.Property(p => p.VirtualBalanceFee).HasColumnName("virtual_balance_fee");
            builder.Property(p => p.DistributorId).HasColumnName("distributor_id");

            builder.HasMany(i => i.Messages).WithOne(i => i.Refund).HasForeignKey(i => i.RefundId);
        }
    }
}
