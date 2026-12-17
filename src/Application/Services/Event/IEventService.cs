using Models.Inputs.Event;
using Models.Outputs.Event;

namespace Application.Services.Event;

public interface IEventService
{
    Task<IReadOnlyList<AssetEventDto>> GetAssetEventsAsync(Guid assetId, CancellationToken cancellationToken);

    Task<IReadOnlyList<EventDto>> GetEventsByUserIdAsync(
        CancellationToken cancellationToken = default);

    Task<EventDto?> GetEventByIdAsync(
        Guid eventId,
        CancellationToken cancellationToken = default);

    Task<EventDto> CreateEventAsync(
        CreateEventRequest request,
        CancellationToken cancellationToken = default);

    Task<bool> UpdateEventAsync(
        Guid eventId,
        UpdateEventRequest request,
        CancellationToken cancellationToken = default);

    Task<bool> DeleteEventAsync(
        Guid eventId,
        CancellationToken cancellationToken = default);

    Task<EventDto> CreateSubSectionAsync(
        CreateSubSectionRequest request,
        CancellationToken cancellationToken = default);
    Task<EventDto> UpdateSubSectionAsync(
        Guid eventId,
        Guid subSectionId,
        UpdateEventSubsectionRequest request,
        CancellationToken cancellationToken = default);
    Task<bool> DeleteSubSectionAsync(
        Guid eventId,
        Guid subSectionId,
        CancellationToken cancellationToken = default);
}
