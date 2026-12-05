using Domain.Entities;
using Domain.Repositories;
using Microsoft.EntityFrameworkCore;
using Models.Inputs.EventDocuments;

namespace Infrastructure.Persistence.Repositories
{
    public class EventDocumentLookupsRepository : BaseRepository<EventDocumentsLookup, Guid>, IEventDocumentLookupsRepository
    {
        public EventDocumentLookupsRepository(ApplicationDbContext context) : base(context)
        {
        }

        public async Task<bool> DetachDocumentFromEvent(DetachDocumentFromEventRequest request)
        {
            var entity = await Entities.FirstOrDefaultAsync(e => e.DocumentId == request.DocumentId && e.EventId == request.EventId);

            if (entity is null)
                return false;
            
            Entities.Remove(entity);
            await SaveChangesAsync();

            return true;
        }
    }
}
