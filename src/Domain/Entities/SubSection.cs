namespace Domain.Entities;

public sealed class SubSection
{
    public Guid Id { get; set; }
    public Guid EventId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public bool IsRequired { get; set; }
    public int DisplayOrder { get; set; }
    public DateTime CreatedAtUtc { get; set; }

    // Navigation
    public Event Event { get; set; } = null!;
    public ICollection<EventDocumentsLookup> DocumentEvents { get; set; } = new List<EventDocumentsLookup>();
}