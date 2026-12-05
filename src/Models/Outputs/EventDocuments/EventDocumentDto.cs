using Models.Enums;
using Models.Outputs.Documents;

namespace Models.Outputs.EventDocuments;

public sealed record EventDocumentDto(
    Guid DocumentId,
    Guid EventId,
    Guid? SubSectionId,
    DateTime AttachedAtUtc,
    DocumentDto? Document = null,
    string? EventTitle = null,
    string? SubSectionName = null,
    EventAttachmentPurpose EventAttachmentPurpose = EventAttachmentPurpose.SupportingDocument
);
