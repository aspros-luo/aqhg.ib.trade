using AQHG.IB.Trade.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AQHG.IB.Trade.Infrastructure.MapConfigurations
{
    public class TradeAmountMap:EntityMappingConfiguration<TradeAmount>
    {
        public  override void Map(EntityTypeBuilder<TradeAmount> builder)
        {
           //表名
           builder.ToTable("trade_amounts");
           //属性
            builder.HasKey(p=>p.TradeAmountId);builder.Property(p=>p.TradeAmountId).IsRequired().HasColumnName("trade_amount_id");
            builder.Property(p=>p.TradeId).HasColumnName("trade_id");
            builder.Property(p=>p.OuterTradeId).HasMaxLength(192).HasColumnName("outer_trade_id");
            builder.Property(p=>p.GmtCreated).HasColumnName("gmt_created");
            builder.Property(p=>p.GmtModified).HasColumnName("gmt_modified");
            builder.Property(p=>p.PayTime).HasColumnName("pay_time");
            builder.Property(p=>p.EndTime).HasColumnName("end_time");
            builder.Property(p=>p.TotalFee).HasColumnName("total_fee");
            builder.Property(p=>p.PostFee).HasColumnName("post_fee");
            builder.Property(p=>p.TaxFee).HasColumnName("tax_fee");
            builder.Property(p=>p.Payment);
            builder.Property(p=>p.CommissionFee).HasColumnName("commission_fee");
            builder.Property(p => p.TotalCommissionDetail).HasColumnType("text").HasColumnName("total_commission_detail");
            builder.Property(p => p.CommissionStatus).HasColumnName("commission_status");
            builder.HasMany(i => i.OrderAmounts).WithOne(i => i.TradeAmount).HasForeignKey(i => i.TradeAmountId);
        }
    }
}
