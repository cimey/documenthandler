using Domain.Entities;
using Domain.Repositories;

namespace Infrastructure.Persistence.Repositories;

public sealed class PendingUploadRepository(ApplicationDbContext dbContext) : IPendingUploadRepository
{
    public async Task AddAsync(PendingUpload upload, CancellationToken cancellationToken)
    {
        dbContext.PendingUploads.Add(upload);
        await dbContext.SaveChangesAsync(cancellationToken);
    }
}
