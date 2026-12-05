using Models.Enums;

namespace Domain.Entities;

public sealed class EventDocumentsLookup : BaseEntity<Guid>
{
    public Guid DocumentId { get; set; }
    public Guid EventId { get; set; }
    public Guid? SubSectionId { get; set; }
    public DateTime AttachedAtUtc { get; set; }
    public EventAttachmentPurpose EventAttachmentPurpose { get; set; } = EventAttachmentPurpose.SupportingDocument;

    // Navigation
    public Document Document { get; set; } = null!;
    public Event Event { get; set; } = null!;
    public SubSection? SubSection { get; set; }
}
