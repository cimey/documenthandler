namespace Models.Outputs.Documents;

public sealed record DocumentDto(
    Guid Id,
    Guid? UserId,
    string Name,
    string Category,
    string FileType,
    string Size,
    DateTime UploadedAtUtc,
    DateTime? ExpiresAtUtc,
    string? ReferenceNumber,
    string? Notes,
    string? FileUrl,
    IEnumerable<string> Tags
);

