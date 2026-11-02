namespace Domain.Entities;

public sealed class EventDocumentsLookup
{
    public Guid Id { get; set; }
    public Guid DocumentId { get; set; }
    public Guid EventId { get; set; }
    public Guid? SubSectionId { get; set; }
    public DateTime AttachedAtUtc { get; set; }

    // Navigation
    public Document Document { get; set; } = null!;
    public Event Event { get; set; } = null!;
    public SubSection? SubSection { get; set; }
}
