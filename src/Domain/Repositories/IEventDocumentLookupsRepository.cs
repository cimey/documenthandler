using Domain.Entities;
using Models.Inputs.EventDocuments;

namespace Domain.Repositories
{
    public interface IEventDocumentLookupsRepository : IRepository<EventDocumentsLookup, Guid>
    {
        Task<bool> DetachDocumentFromEvent(DetachDocumentFromEventRequest request);
    }
}
