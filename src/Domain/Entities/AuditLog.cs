namespace Domain.Entities;

public sealed class AuditLog
{
    public Guid Id { get; set; }
    public Guid UserId { get; set; }
    public AuditAction Action { get; set; }
    public string EntityType { get; set; } = string.Empty;
    public Guid EntityId { get; set; }
    public string? OldValues { get; set; }
    public string? NewValues { get; set; }
    public DateTime CreatedAtUtc { get; set; }
    public string? IpAddress { get; set; }

    // Navigation
    public User User { get; set; } = null!;
}

public enum AuditAction
{
    Create,
    Read,
    Update,
    Delete,
    Export
}


