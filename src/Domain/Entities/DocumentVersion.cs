namespace Domain.Entities;

public sealed class DocumentVersion
{
    public Guid Id { get; set; }
    public Guid DocumentId { get; set; }
    public int VersionNumber { get; set; }
    public string? FileUrl { get; set; }
    public DateTime UploadedAtUtc { get; set; }
    public Guid? UploadedByUserId { get; set; }
    public string? ChangeNotes { get; set; }

    // Navigation
    public Document Document { get; set; } = null!;
    public User? UploadedBy { get; set; }
}


