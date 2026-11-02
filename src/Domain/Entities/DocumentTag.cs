namespace Domain.Entities;

public sealed class DocumentTag
{
    public Guid Id { get; set; }
    public Guid DocumentId { get; set; }
    public string Tag { get; set; } = string.Empty;
    public DateTime CreatedAtUtc { get; set; }

    // Navigation
    public Document Document { get; set; } = null!;
}


