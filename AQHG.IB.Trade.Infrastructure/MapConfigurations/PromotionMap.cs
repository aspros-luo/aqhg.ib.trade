using AQHG.IB.Trade.Domain.Promotion;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AQHG.IB.Trade.Infrastructure.MapConfigurations
{
    public class PromotionMap: EntityMappingConfiguration<Promotion>
    {
        public override void Map(EntityTypeBuilder<Promotion> b)
        {
            b.ToTable("trade_promotions");
            b.HasKey(p => p.Id);
            b.Property(p => p.Id).IsRequired().ValueGeneratedOnAdd();
            b.Property(p => p.TradeId).HasColumnName("trade_id");
            b.Property(p => p.PromotionId).HasColumnName("promotion_id");
            b.Property(p => p.PromotionAmount).HasColumnName("promotion_amount");
            b.Property(p => p.PromotionDescription).HasColumnName("promotion_description");

            b.HasOne(p => p.Trade).WithMany(t => t.Promotions).HasForeignKey(p=>p.TradeId);
        }
    }
}
