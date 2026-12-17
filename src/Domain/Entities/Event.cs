using Models.Enums;

namespace Domain.Entities;

public sealed class Event : BaseEntity<Guid>
{
    public Guid UserId { get; set; }
    public Guid? AssetId { get; set; }
    public string Title { get; set; } = string.Empty;
    public EventType Type { get; set; }
    public EventStatus Status { get; set; }
    public string? Description { get; set; }
    public DateTimeOffset EventDate { get; set; }
    public DateOnly? DueDate { get; set; }

    // Navigation
    public User User { get; set; } = null!;
    public Asset? Asset { get; set; }
    public ICollection<SubSection> SubSections { get; set; } = new List<SubSection>();
    public ICollection<EventDocumentsLookup> DocumentEvents { get; set; } = new List<EventDocumentsLookup>();
}
