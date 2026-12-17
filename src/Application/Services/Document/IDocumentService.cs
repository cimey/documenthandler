using Application.Contracts;
using Models.Enums;
using Models.Inputs.Documents;
using Models.Inputs.EventDocuments;
using Models.Outputs.Documents;

namespace Application.Services.Document;

public interface IDocumentService
{
    Task<IReadOnlyList<DocumentDto>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<DocumentDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<bool> UpdateCategoryAsync(Guid id, string category, CancellationToken cancellationToken = default);
    Task<string?> GetDownloadUrlAsync(Guid documentId, CancellationToken cancellationToken = default);
    Task<PresignedUploadResponse> StartUploadAsync(
        string fileName, string contentType, Guid? eventId, Guid? subSectionId,
        CancellationToken cancellationToken,
        EventAttachmentPurpose attachmentPurpose = EventAttachmentPurpose.SupportingDocument,
        long? sizeBytes = null);
    Task<DocumentDto> CreateAsync(CreateDocumentRequest request, CancellationToken cancellationToken = default);

    Task<bool> DetachDocumentFromEventAsync(DetachDocumentFromEventRequest request);
}

