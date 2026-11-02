namespace Domain.Entities;

public sealed class Document
{
    public Guid Id { get; set; }
    public Guid? UserId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public string FileType { get; set; } = string.Empty;
    public string Size { get; set; } = string.Empty;
    public DateTime UploadedAtUtc { get; set; }
    public DateTime? ExpiresAtUtc { get; set; }
    public string? ReferenceNumber { get; set; }
    public string? Notes { get; set; }
    public string? FileUrl { get; set; }
    public DateTime? DeletedAtUtc { get; set; }

    // Navigation
    public User? UploadedBy { get; set; }
    public ICollection<DocumentTag> Tags { get; set; } = new List<DocumentTag>();
    public ICollection<DocumentVersion> Versions { get; set; } = new List<DocumentVersion>();
    public ICollection<EventDocumentsLookup> DocumentEvents { get; set; } = new List<EventDocumentsLookup>();
}

