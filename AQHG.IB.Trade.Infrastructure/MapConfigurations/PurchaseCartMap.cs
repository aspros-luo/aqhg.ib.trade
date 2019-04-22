using AQHG.IB.Trade.Domain.Purchase;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AQHG.IB.Trade.Infrastructure.MapConfigurations
{
    public class PurchaseCartMap : EntityMappingConfiguration<PurchaseCart>
    {
        public override void Map(EntityTypeBuilder<PurchaseCart> builder)
        {
            builder.ToTable("purchase_carts");
            builder.HasKey(p => p.Id);
            builder.Property(p => p.Id).IsRequired().HasColumnName("id").ValueGeneratedOnAdd();
            builder.Property(p => p.SellerId).HasColumnName("seller_id");
            builder.Property(p => p.CatId).HasColumnName("cat_id");
            builder.Property(p => p.BrandId).HasColumnName("brand_id");
            builder.Property(p => p.BrandName).HasColumnName("brand_name");
            builder.Property(p => p.SkuId).HasColumnName("sku_id");
            builder.Property(p => p.PicUrl).HasColumnName("pic_url");
            builder.Property(p => p.Title).HasColumnName("title");
            builder.Property(p => p.PropName).HasColumnName("prop_name");
            builder.Property(p => p.Num).HasColumnName("num");
            builder.Property(p => p.Price).HasColumnName("price");
            builder.Property(p => p.GmtCreated).HasColumnName("gmt_created");
            builder.Property(p => p.GmtModified).HasColumnName("gmt_modified");
        }
    }
}
