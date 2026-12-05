namespace Models.Inputs.Documents;

public sealed record CreateDocumentRequest(
    string Name,
    string Category,
    string FileType,
    string Size,
    DateTime? ExpiresAtUtc,
    string? ReferenceNumber,
    string? Notes,
    string? FileUrl,
    IEnumerable<string>? Tags
);

