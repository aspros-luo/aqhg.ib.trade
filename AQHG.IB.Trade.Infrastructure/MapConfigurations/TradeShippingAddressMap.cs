using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using AQHG.IB.Trade.Domain;

namespace AQHG.IB.Trade.Infrastructure.MapConfigurations
{
    public class TradeShippingAddressMap:EntityMappingConfiguration<TradeShippingAddress>
    {
        public override void Map(EntityTypeBuilder<TradeShippingAddress> builder)
        {
            //表名
            builder.ToTable("trade_shipping_addresses");
            //属性
            builder.HasKey(p => p.Id); builder.Property(p => p.Id).IsRequired().HasColumnName("id");
            builder.Property(p => p.TradeId).HasColumnName("trade_id");
            builder.Property(p => p.AddressId).HasColumnName("address_id");
            builder.Property(p => p.ReceiverName).HasMaxLength(150).HasColumnName("receiver_name");
            builder.Property(p => p.RegionId).HasColumnName("region_id");
            builder.Property(p => p.Country).HasMaxLength(150);
            builder.Property(p => p.State).HasMaxLength(150);
            builder.Property(p => p.City).HasMaxLength(150);
            builder.Property(p => p.District).HasMaxLength(150);
            builder.Property(p => p.Town).HasMaxLength(150);
            builder.Property(p => p.Address).HasMaxLength(768);
            builder.Property(p => p.Zip).HasMaxLength(18);
            builder.Property(p => p.Mobile).HasMaxLength(45);
            builder.Property(p => p.Phone).HasMaxLength(90);
            builder.Property(p => p.IdentityId).HasMaxLength(54).HasColumnName("identity_id");
            builder.Property(p => p.IdentityPicFront).HasMaxLength(384).HasColumnName("identity_pic_front");
            builder.Property(p => p.IdentityPicBack).HasMaxLength(384).HasColumnName("identity_pic_back");

            builder.HasOne(i => i.Trade).WithOne(i => i.ShippingAddress).HasForeignKey<TradeShippingAddress>(x => x.TradeId);
        }
    }
}
