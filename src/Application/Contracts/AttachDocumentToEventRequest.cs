namespace Application.Contracts;

public sealed record AttachDocumentToEventRequest(
    Guid DocumentId,
    Guid EventId,
    Guid? SubSectionId
);
