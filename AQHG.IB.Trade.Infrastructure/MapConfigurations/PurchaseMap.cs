using AQHG.IB.Trade.Domain.Purchase;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AQHG.IB.Trade.Infrastructure.MapConfigurations
{
    public class PurchaseMap:EntityMappingConfiguration<Purchase>
    {
        public override void Map(EntityTypeBuilder<Purchase> builder)
        {
            builder.ToTable("purchases");
            builder.HasKey(p => p.PurchaseId);
            builder.Property(p => p.PurchaseId).IsRequired().HasColumnName("purchase_id");
            builder.Property(p => p.SellerId).HasColumnName("seller_id");
            builder.Property(p => p.SellerName).HasColumnName("seller_name");
            builder.Property(p => p.SellerMemo).HasColumnName("seller_memo");
            builder.Property(p => p.PurchaseFee).HasColumnName("purchase_fee");
            builder.Property(p => p.TotalFee).HasColumnName("total_fee");
            builder.Property(p => p.TaxFee).HasColumnName("tax_fee");
            builder.Property(p => p.PostFee).HasColumnName("post_fee");
            builder.Property(p => p.MemoPic).HasColumnName("memo_pic");
            builder.Property(p => p.GmtCreated).HasColumnName("gmt_created");
            builder.Property(p => p.GmtModified).HasColumnName("gmt_modified");
        }
    }
}
