using AQHG.IB.Trade.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AQHG.IB.Trade.Infrastructure.MapConfigurations
{
    public class OrderAmountMap:EntityMappingConfiguration<OrderAmount>
    {
        public  override void Map(EntityTypeBuilder<OrderAmount> builder)
        {
           //表名
           builder.ToTable("order_amounts");
           //属性
            builder.HasKey(p=>p.OrderAmountId);builder.Property(p=>p.OrderAmountId).IsRequired().HasColumnName("order_amount_id");
            builder.Property(p=>p.TradeAmountId).HasColumnName("trade_amount_id");
            builder.Property(p=>p.TradeId).HasColumnName("trade_id");
            builder.Property(p=>p.OrderId).HasColumnName("order_id");
            builder.Property(p=>p.Title).HasMaxLength(180);
            builder.Property(p=>p.PropertiesName).HasMaxLength(765).HasColumnName("properties_name");
            builder.Property(p=>p.Num);
            builder.Property(p=>p.Price);
            builder.Property(p=>p.DiscountFee).HasColumnName("discount_fee");
            builder.Property(p=>p.AdjustFee).HasColumnName("adjust_fee");
            builder.Property(p=>p.ItemId).HasColumnName("item_id");
            builder.Property(p=>p.SkuId).HasColumnName("sku_id");
            builder.Property(p=>p.Payment);
            builder.Property(p=>p.DivideOrderFee).HasColumnName("divide_order_fee");
            builder.Property(p=>p.PartMjzDiscount).HasColumnName("part_mjz_discount");
            builder.Property(p=>p.TaxFee).HasColumnName("tax_fee");
            builder.Property(p=>p.TotalCommissionDetail).HasColumnType("text").HasColumnName("total_commission_detail");
            builder.Property(p => p.CommissionStatus).HasColumnName("commission_status");
        }
    }
}
