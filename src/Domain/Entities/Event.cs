using Models.Enums;

namespace Domain.Entities;

public sealed class Event
{
    public Guid Id { get; set; }
    public Guid UserId { get; set; }
    public string Title { get; set; } = string.Empty;
    public EventType Type { get; set; }
    public EventStatus Status { get; set; }
    public string? Description { get; set; }
    public DateTimeOffset EventDate { get; set; }
    public DateTimeOffset CreatedAtUtc { get; set; }
    public DateTimeOffset? UpdatedAtUtc { get; set; }

    // Navigation
    public User User { get; set; } = null!;
    public ICollection<SubSection> SubSections { get; set; } = new List<SubSection>();
    public ICollection<EventDocumentsLookup> DocumentEvents { get; set; } = new List<EventDocumentsLookup>();
}