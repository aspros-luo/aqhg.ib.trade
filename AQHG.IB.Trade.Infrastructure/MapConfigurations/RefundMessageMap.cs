using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using AQHG.IB.Trade.Domain;

namespace AQHG.IB.Trade.Infrastructure.MapConfigurations
{
    public class RefundMessageMap : EntityMappingConfiguration<RefundMessage>
    {
        public override void Map(EntityTypeBuilder<RefundMessage> builder)
        {
            //表名
            builder.ToTable("refund_messages");
            //属性
            builder.HasKey(p => p.MessageId); builder.Property(p => p.MessageId).IsRequired().ValueGeneratedOnAdd().HasColumnName("message_id");
            builder.Property(p => p.RefundId).HasColumnName("refund_id");
            builder.Property(p => p.OwnerId).HasColumnName("owner_id");
            builder.Property(p => p.OwnerNick).HasMaxLength(60).HasColumnName("owner_nick");
            builder.Property(p => p.Title).HasMaxLength(180);
            builder.Property(p => p.Content).HasColumnType("text");
            builder.Property(p => p.MessageType).HasColumnName("message_type");
            builder.Property(p => p.PicUrls).HasColumnType("text").HasColumnName("pic_urls");
            builder.Property(p => p.RefundPhase).HasColumnName("refund_phase");
            builder.Property(p => p.OwnerRole).HasColumnName("owner_role");
            builder.Property(p => p.GmtCreated).HasColumnName("gmt_created");
        }
    }
}
