using System;
using System.Collections.Generic;
using System.Text;
using AQHG.IB.Trade.Domain.Purchase;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AQHG.IB.Trade.Infrastructure.MapConfigurations
{
    public class PurchaseOrderMap:EntityMappingConfiguration<PurchaseOrder>
    {
        public override void Map(EntityTypeBuilder<PurchaseOrder> builder)
        {
            builder.ToTable("purchase_orders");
            builder.HasKey(p => p.PurchaseOrderId);
            builder.Property(p => p.PurchaseOrderId).IsRequired().HasColumnName("purchase_order_id");
            builder.Property(p => p.PurchaseId).HasColumnName("purchase_id");
            builder.Property(p => p.CatId).HasColumnName("cat_id");
            builder.Property(p => p.BrandId).HasColumnName("brand_id");
            builder.Property(p => p.BrandName).HasColumnName("brand_name");
            builder.Property(p => p.ItemId).HasColumnName("item_id");
            builder.Property(p => p.SkuId).HasColumnName("sku_id");
            builder.Property(p => p.OutSkuId).HasColumnName("out_sku_id");
            builder.Property(p => p.PicUrl).HasColumnName("pic_url");
            builder.Property(p => p.Num).HasColumnName("num");
            builder.Property(p => p.Price).HasColumnName("price");
            builder.Property(p => p.TotalFee).HasColumnName("total_fee");
            builder.Property(p => p.PostFee).HasColumnName("post_fee");
            builder.Property(p => p.TaxRate).HasColumnName("tax_rate");
            builder.Property(p => p.Title).HasColumnName("title");
            builder.Property(p => p.SkuProperties).HasColumnName("sku_properties");
            builder.Property(p => p.GmtCreated).HasColumnName("gmt_created");
            builder.Property(p => p.GmtModified).HasColumnName("gmt_modified");

            builder.HasOne(i => i.Purchase).WithMany(i => i.PurchaseOrders).HasForeignKey(i => i.PurchaseId);
        }
    }
}
