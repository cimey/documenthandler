using Models.Enums;

namespace Models.Inputs.Event;

public sealed record CreateEventRequest(
    string Title,
    EventType Type,
    string? Description,
    DateTimeOffset EventDate
);

public sealed record UpdateEventRequest(
    string Title,
    EventType Type,
    EventStatus Status,
    string? Description,
    DateTimeOffset EventDate
);

public sealed record CreateEventSubsectionRequest(
    string Title,
    string? Description
);

public sealed record UpdateEventSubsectionRequest(
    string Title,
    string? Description
);

public sealed record AttachFileToEventRequest(
    Guid DocumentId,
    Guid EventId,
    Guid? SubSectionId
);

public sealed record DetachFileFromEventRequest(
    Guid DocumentId,
    Guid EventId,
    Guid? SubSectionId
);

public record CreateSubSectionRequest(
    Guid EventId,
    string Title,
    string? Description
);
