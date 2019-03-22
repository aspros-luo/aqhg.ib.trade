using AQHG.IB.Trade.Domain.Trade;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AQHG.IB.Trade.Infrastructure.MapConfigurations
{
    public class TradeContactMap: EntityMappingConfiguration<TradeContact>
    {
        public override void Map(EntityTypeBuilder<TradeContact> builder)
        {
            builder.ToTable("trade_contacts");
            builder.HasKey(p => p.Id);
            builder.Property(p => p.Id).IsRequired().HasColumnName("id").ValueGeneratedOnAdd();
            builder.Property(p => p.TradeId).HasColumnName("trade_id");
            builder.Property(p => p.ContactName).HasColumnName("contact_name");
            builder.Property(p => p.Mobile);


            builder.HasOne(i => i.Trade).WithOne(i => i.Contact).HasForeignKey<TradeContact>(x => x.TradeId);
        }
    }
}
