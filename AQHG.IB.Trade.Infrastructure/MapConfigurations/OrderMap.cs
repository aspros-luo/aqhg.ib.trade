using AQHG.IB.Trade.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AQHG.IB.Trade.Infrastructure.MapConfigurations
{
    public class OrderMap : EntityMappingConfiguration<Order>
    {
        public override void Map(EntityTypeBuilder<Order> builder)
        {
            //表名
            builder.ToTable("orders");
            //属性
            builder.HasKey(p => p.OrderId);
            builder.Property(p => p.OrderId).IsRequired().ValueGeneratedOnAdd().HasColumnName("order_id");
            builder.Property(p => p.TradeId).HasColumnName("trade_id");
            builder.Property(p => p.ItemId).HasColumnName("item_id");
            builder.Property(p => p.SkuId).HasColumnName("sku_id");
            builder.Property(p => p.CatId).HasColumnName("cat_id");
            builder.Property(p => p.BrandId).HasColumnName("brand_id");
            builder.Property(p => p.BrandName).HasColumnName("brand_name");
            builder.Property(p => p.OuterItemId).HasMaxLength(192).HasColumnName("outer_item_id");
            builder.Property(p => p.OuterSkuId).HasMaxLength(192).HasColumnName("outer_sku_id");
            builder.Property(p => p.SellerId).HasColumnName("seller_id");
            builder.Property(p => p.SellerNick).HasMaxLength(60).HasColumnName("seller_nick");
            builder.Property(p => p.BuyerId).HasColumnName("buyer_id");
            builder.Property(p => p.BuyerNick).HasMaxLength(300).HasColumnName("buyer_nick");
            builder.Property(p => p.Title).HasMaxLength(180);
            builder.Property(p => p.PicUrl).HasMaxLength(384).HasColumnName("pic_url");
            builder.Property(p => p.Price);
            builder.Property(p => p.Num);
            builder.Property(p => p.PropertiesName).HasMaxLength(1536).HasColumnName("properties_name");
            builder.Property(p => p.TradeType).HasColumnName("trade_type");
            builder.Property(p => p.TotalFee).HasColumnName("total_fee");
            builder.Property(p => p.AdjustFee).HasColumnName("adjust_fee");
            builder.Property(p => p.TaxRate).HasColumnName("tax_rate");
            builder.Property(p => p.TaxFee).HasColumnName("tax_fee");
            builder.Property(p => p.PostFee).HasColumnName("post_fee");
            builder.Property(p => p.DiscountFee).HasColumnName("discount_fee");
            builder.Property(p => p.Payment);
            builder.Property(p => p.DivideOrderFee).HasColumnName("divide_order_fee");
            builder.Property(p => p.IsOversold).HasColumnName("is_oversold");
            builder.Property(p => p.IsShip).HasColumnName("is_ship");
            builder.Property(p => p.ShippingType).HasColumnName("shipping_type");
            builder.Property(p => p.ShippingNo).HasColumnName("shipping_no");
            builder.Property(p => p.BindOrderIds).HasMaxLength(765).HasColumnName("bind_order_ids");
            builder.Property(p => p.LogisticsCompany).HasMaxLength(150).HasColumnName("logistics_company");
            builder.Property(p => p.StoreCode).HasMaxLength(60).HasColumnName("store_code");
            builder.Property(p => p.InventoryType).HasColumnName("inventory_type");
            builder.Property(p => p.ConsignTime).HasColumnName("consign_time");
            builder.Property(p => p.TimeoutActionTime).HasColumnName("timeout_action_time");
            builder.Property(p => p.EndTime).HasColumnName("end_time");
            builder.Property(p => p.RefundId).HasColumnName("refund_id");
            builder.Property(p => p.RefundStatus).HasColumnName("refund_status");
            builder.Property(p => p.GmtCreated).HasColumnName("gmt_created");
            builder.Property(p => p.GmtModified).HasColumnName("gmt_modified");          
            builder.Property(p => p.InventoryId).HasColumnName("inventory_id");
            builder.Property(p => p.Status);

            builder.HasOne(i => i.Trade).WithMany(i => i.Orders).HasForeignKey(i => i.TradeId);
     
        }
    }
}
