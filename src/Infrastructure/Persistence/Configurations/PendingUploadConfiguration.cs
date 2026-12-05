using Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence.Configurations
{
    internal class PendingUploadConfiguration : IEntityTypeConfiguration<PendingUpload>
    {
        public void Configure(Microsoft.EntityFrameworkCore.Metadata.Builders.EntityTypeBuilder<PendingUpload> builder)
        {
            builder.ToTable("pending_uploads");
            builder.HasKey(x => x.Id);
            builder.Property(x => x.Id).HasColumnName("id");

            builder.Property(x => x.UserId).HasColumnName("user_id").IsRequired();
            builder.Property(x => x.S3Key).HasColumnName("s3_key").HasMaxLength(500).IsRequired();
            builder.Property(x => x.EventId).HasColumnName("event_id");
            builder.Property(x => x.SubSectionId).HasColumnName("sub_section_id");
            builder.Property(x => x.ExpiresAtUtc).HasColumnName("expires_at_utc");
            builder.Property(x => x.CreatedAtUtc).HasColumnName("created_at_utc").IsRequired();
            builder.Property(x => x.UpdatedAtUtc).HasColumnName("updated_at_utc");
            builder.Property(x => x.CreatedBy).HasColumnName("created_by");


            builder.HasOne(upload => upload.User)
                   .WithMany()
                   .HasForeignKey(upload => upload.UserId)
                   .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(x => x.Event)
                   .WithMany()
                   .HasForeignKey(x => x.EventId)
                   .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(x => x.SubSection)
                   .WithMany()
                   .HasForeignKey(x => new { x.SubSectionId, x.EventId })
                   .HasPrincipalKey(s => new { s.Id, s.EventId })
                   .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
