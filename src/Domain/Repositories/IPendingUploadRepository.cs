using Domain.Entities;

namespace Domain.Repositories;

public interface IPendingUploadRepository
{
    Task AddAsync(PendingUpload upload, CancellationToken cancellationToken);
}
