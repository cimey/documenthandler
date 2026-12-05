using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations;

public sealed class EventDocumentsLookupConfiguration : IEntityTypeConfiguration<EventDocumentsLookup>
{
    public void Configure(EntityTypeBuilder<EventDocumentsLookup> builder)
    {
        builder.ToTable("document_events");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).HasColumnName("id");
        builder.Property(x => x.DocumentId).HasColumnName("document_id").IsRequired();
        builder.Property(x => x.EventId).HasColumnName("event_id").IsRequired();
        builder.Property(x => x.SubSectionId).HasColumnName("sub_section_id");
        builder.Property(x => x.AttachedAtUtc).HasColumnName("attached_at_utc").IsRequired();
        builder.Property(x => x.EventAttachmentPurpose).IsRequired();

        builder.HasOne(x => x.Document).WithMany(d => d.DocumentEvents).HasForeignKey(x => x.DocumentId).OnDelete(DeleteBehavior.Cascade);
        builder.HasOne(x => x.Event).WithMany(e => e.DocumentEvents).HasForeignKey(x => x.EventId).OnDelete(DeleteBehavior.Cascade);
        builder.HasOne(x => x.SubSection)
            .WithMany(s => s.DocumentEvents)
            .HasForeignKey(x => new { x.SubSectionId, x.EventId })
            .HasPrincipalKey(s => new { s.Id, s.EventId })
            .OnDelete(DeleteBehavior.Cascade);

        // Unique constraint: a document can only be attached once per event
        builder.HasIndex(x => new { x.DocumentId, x.EventId }).IsUnique();
    }
}
