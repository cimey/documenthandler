using Models.Enums;

namespace Models.Inputs.DocumentEvent;

public sealed record AttachDocumentToEventRequest(
    Guid DocumentId,
    Guid EventId,
    Guid? SubSectionId,
    EventAttachmentPurpose AttachmentPurpose = EventAttachmentPurpose.SupportingDocument
);
