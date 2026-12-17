
namespace Models.Outputs.Event;

public sealed record EventDto(
    Guid Id,
    Guid UserId,
    string Title,
    string Type,
    string Status,
    string? Description,
    DateTimeOffset EventDate,
    DateTimeOffset CreatedAtUtc,
    DateTimeOffset? UpdatedAtUtc,
    EventSubSectionDto[] SubSections,
    Guid? AssetId = null,
    DateOnly? DueDate = null
);

public sealed record AssetEventDto(Guid Id, string Title, string Type, string Status, DateTimeOffset EventDate);
public sealed record EventSubSectionDto(
    Guid Id,
    string Title,
    string? Description,
    bool IsRequired,
    int DisplayOrder,
    DateTimeOffset CreatedAtUtc,
    EventSubSectionDocumentDto[] Documents
);

public sealed record EventSubSectionDocumentDto(
    Guid Id,
    string Name,
    string Category,
    string FileType,
    string Size,
    DateTime UploadDate,
    DateTime? ExpiryDate,
    string? ReferenceNumber,
    string? Notes,
    string? FileUrl,
    string[] Tags
);

public sealed record DocumentDto(string Name, string PresignedUrl);
