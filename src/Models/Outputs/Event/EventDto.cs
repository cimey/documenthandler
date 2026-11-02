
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
    EventSubSectionDto[] SubSections
);
public sealed record EventSubSectionDto(
    Guid Id,
    string Title,
    string? Description,
    bool IsRequired,
    int DisplayOrder,
    DateTimeOffset CreatedAtUtc
);
