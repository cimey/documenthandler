namespace Application.Contracts;

public sealed record DocumentEventDto(
    Guid DocumentId,
    Guid EventId,
    Guid? SubSectionId,
    DateTime AttachedAtUtc,
    DocumentDto? Document = null,
    string? EventTitle = null,
    string? SubSectionName = null
);
