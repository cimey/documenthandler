namespace Domain.Entities;

public sealed class Notification
{
    public Guid Id { get; set; }
    public Guid UserId { get; set; }
    public NotificationType Type { get; set; }
    public string Message { get; set; } = string.Empty;
    public Guid? RelatedDocumentId { get; set; }
    public Guid? RelatedEventId { get; set; }
    public DateTime CreatedAtUtc { get; set; }
    public bool IsRead { get; set; }
    public DateTime? ReadAtUtc { get; set; }

    // Navigation
    public User User { get; set; } = null!;
    public Document? RelatedDocument { get; set; }
    public Event? RelatedEvent { get; set; }
}

public enum NotificationType
{
    DocumentExpiringSoon,
    DocumentExpired,
    DocumentUploaded,
    EventCreated,
    EventCompleted,
    GeneralAlert
}


