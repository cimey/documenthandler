namespace Domain.Entities;

public sealed class User
{
    public Guid Id { get; set; }

    /// <summary>Auth0 'sub' claim (e.g. "google-oauth2|123" or "auth0|abc"). Primary identity key.</summary>
    public string AuthSubject { get; set; } = string.Empty;

    /// <summary>Auth0 connection name (e.g. "google-oauth2", "auth0", "github").</summary>
    public string AuthProvider { get; set; } = string.Empty;

    public string Email { get; set; } = string.Empty;
    public bool EmailVerified { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string? Phone { get; set; }
    public string? Company { get; set; }
    public string? Country { get; set; }
    public string? Avatar { get; set; }
    public DateTime CreatedAtUtc { get; set; }
    public DateTime? LastLoginUtc { get; set; }
    public bool IsActive { get; set; } = true;

    // Navigation
    public ICollection<Event> Events { get; set; } = new List<Event>();
    public ICollection<AuditLog> AuditLogs { get; set; } = new List<AuditLog>();
    public ICollection<Notification> Notifications { get; set; } = new List<Notification>();
}


