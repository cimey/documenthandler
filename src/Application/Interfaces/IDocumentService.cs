using Application.Contracts;

namespace Application.Interfaces;

public interface IDocumentService
{
    Task<IReadOnlyList<DocumentDto>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<DocumentDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<DocumentDto> CreateAsync(CreateDocumentRequest request, CancellationToken cancellationToken = default);
}

