
namespace Models.Inputs.EventDocuments;

public sealed record DetachDocumentFromEventRequest(
    Guid DocumentId,
    Guid EventId,
    Guid? SubSectionId
);
