using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using AQHG.IB.Trade.Domain;

namespace AQHG.IB.Trade.Infrastructure.MapConfigurations
{
	public class CartMap : EntityMappingConfiguration<Cart>
	{
		public override void Map(EntityTypeBuilder<Cart> builder)
		{
			builder.ToTable("carts");
			builder.HasKey(p => p.Id);
			builder.Property(p => p.Id).IsRequired().HasColumnName("id").ValueGeneratedOnAdd();
			builder.Property(p => p.BuyerId).HasColumnName("buyer_id");
			builder.Property(p => p.ItemId).HasColumnName("item_id");
			builder.Property(p => p.SkuId).HasColumnName("sku_id");
			builder.Property(p => p.ShopId).HasColumnName("shop_id");
			builder.Property(p => p.PropertiesName).HasColumnName("properties_name");
			builder.Property(p => p.Num).HasColumnName("num");
			builder.Property(p => p.Price).HasColumnName("price");
			builder.Property(p => p.GmtCreated).HasColumnName("gmt_created");
			builder.Property(p => p.GmtModified).HasColumnName("gmt_modified");
			builder.Property(p => p.ItemTittle).HasColumnName("item_tittle");
		}
	}
}
