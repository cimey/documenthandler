using Domain.Entities;

namespace Domain.Repositories;

public interface IDocumentRepository
{
    Task<IReadOnlyList<Document>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<Document?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Document> AddAsync(Document document, CancellationToken cancellationToken = default);
    Task<bool> UpdateCategoryAsync(Guid id, string category, CancellationToken cancellationToken = default);
}

