using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations;

public sealed class SubSectionConfiguration : IEntityTypeConfiguration<SubSection>
{
    public void Configure(EntityTypeBuilder<SubSection> builder)
    {
        builder.ToTable("sub_sections");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).HasColumnName("id").ValueGeneratedNever();
        builder.Property(x => x.EventId).HasColumnName("event_id").IsRequired();
        builder.Property(x => x.Name).HasColumnName("name").HasMaxLength(250).IsRequired();
        builder.Property(x => x.Description).HasColumnName("description");
        builder.Property(x => x.IsRequired).HasColumnName("is_required").IsRequired();
        builder.Property(x => x.DisplayOrder).HasColumnName("display_order").IsRequired();
        builder.Property(x => x.CreatedAtUtc).HasColumnName("created_at_utc").IsRequired();
        builder.HasOne(x => x.Event).WithMany(e => e.SubSections).HasForeignKey(x => x.EventId).OnDelete(DeleteBehavior.Cascade);
        builder.HasAlternateKey(x => new { x.Id, x.EventId });
    }
}
