using Domain.Entities;
using Domain.Repositories;
using Models.Enums;
using Models.Inputs.Event;
using Models.Outputs.Event;
using Shared.CurrentUser;
using Shared.Utilities;
using EventEntity = Domain.Entities.Event;

namespace Application.Services.Event;

public sealed class EventService : IEventService
{
    private readonly IEventRepository _eventRepository;
    private readonly IAssetRepository _assetRepository;
    private readonly ICurrentUserService _currentUserService;

    private readonly Guid _userId;
    public EventService(IEventRepository eventRepository, ICurrentUserService currentUserService,
        IAssetRepository assetRepository)
    {
        _eventRepository = eventRepository;
        _assetRepository = assetRepository;
        _currentUserService = currentUserService;
        _userId = _currentUserService.UserId;
    }

    public async Task<IReadOnlyList<AssetEventDto>> GetAssetEventsAsync(Guid assetId, CancellationToken cancellationToken)
    {
        await RequireOwnedAssetAsync(assetId, cancellationToken);
        var events = await _eventRepository.GetByAssetIdAsync(assetId, _userId, cancellationToken);
        return events.Select(item => new AssetEventDto(item.Id, item.Title, item.Type.GetDescription(),
            item.Status.GetDescription(), item.EventDate)).ToList();
    }

    private async Task RequireOwnedAssetAsync(Guid? assetId, CancellationToken cancellationToken)
    {
        if (assetId is Guid id && await _assetRepository.GetByIdAsync(id, _userId, cancellationToken) is null)
            throw new KeyNotFoundException("Asset not found.");
    }

    public async Task<IReadOnlyList<EventDto>> GetEventsByUserIdAsync(
        CancellationToken cancellationToken = default)
    {
        var events = await _eventRepository.GetByUserIdAsync(_userId);

        return events.Select(MapToDto).ToList();
    }

    public async Task<EventDto?> GetEventByIdAsync(
        Guid eventId,
        CancellationToken cancellationToken = default)
    {
        var entityEvent = await _eventRepository.GetByIdAsync(
            eventId,
            _userId);

        return entityEvent is null ? null : MapToDto(entityEvent);
    }

    public async Task<EventDto> CreateEventAsync(
        CreateEventRequest request,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(request.Title))
            throw new ArgumentException("Event title is required.");

        if (!Enum.IsDefined(request.Status))
            throw new ArgumentException("Choose a valid event status.");

        await RequireOwnedAssetAsync(request.AssetId, cancellationToken);
        var entityEvent = new EventEntity
        {
            Id = Guid.NewGuid(),
            UserId = _userId,
            AssetId = request.AssetId,
            Title = request.Title.Trim(),
            Type = request.Type,
            Status = request.Status,
            Description = request.Description,
            EventDate = request.EventDate.ToUniversalTime(),
            DueDate = request.DueDate,
            CreatedAtUtc = DateTime.UtcNow
        };

        await _eventRepository.AddAsync(entityEvent);
        await _eventRepository.SaveChangesAsync();

        return MapToDto(entityEvent);
    }

    public async Task<bool> UpdateEventAsync(
        Guid eventId,
        UpdateEventRequest request,
        CancellationToken cancellationToken = default)
    {
        var entityEvent = await _eventRepository.GetForUpdateAsync(eventId, _userId, cancellationToken);

        if (entityEvent is null)
            return false;

        if (string.IsNullOrWhiteSpace(request.Title))
            throw new ArgumentException("Event title is required.");

        if (!Enum.IsDefined(request.Status))
            throw new ArgumentException("Choose a valid event status.");

        if (request.HasAssetId)
        {
            await RequireOwnedAssetAsync(request.AssetId, cancellationToken);
            entityEvent.AssetId = request.AssetId;
        }

        entityEvent.Title = request.Title.Trim();
        entityEvent.Type = request.Type;
        entityEvent.Status = request.Status;
        entityEvent.Description = request.Description;
        entityEvent.EventDate = request.EventDate.UtcDateTime;
        if (request.HasDueDate)
            entityEvent.DueDate = request.DueDate;
        entityEvent.UpdatedAtUtc = DateTime.UtcNow;

        await _eventRepository.SaveChangesAsync();

        return true;
    }

    public async Task<bool> DeleteEventAsync(
        Guid eventId,
        CancellationToken cancellationToken = default)
    {
        var entityEvent = await _eventRepository.GetByIdAsync(
            eventId,
            _userId);

        if (entityEvent is null)
            return false;

        await _eventRepository.DeleteAsync(entityEvent);
        await _eventRepository.SaveChangesAsync();

        return true;
    }

    private static EventDto MapToDto(EventEntity entityEvent)
    {
        var documentsBySubSection = entityEvent.DocumentEvents
            .Where(x => x.SubSectionId.HasValue
                && x.Document.UserId == entityEvent.UserId
                && x.Document.DeletedAtUtc == null)
            .OrderByDescending(x => x.AttachedAtUtc)
            .ToLookup(x => x.SubSectionId, x => x.Document);

        return new EventDto(
            entityEvent.Id,
            entityEvent.UserId,
            entityEvent.Title,
            entityEvent.Type.GetDescription(),
            entityEvent.Status.GetDescription(),
            entityEvent.Description,
            entityEvent.EventDate,
            entityEvent.CreatedAtUtc,
            entityEvent.UpdatedAtUtc,
            entityEvent.SubSections
                .OrderBy(x => x.DisplayOrder)
                .Select(x => new EventSubSectionDto(
                    x.Id,
                    x.Name,
                    x.Description,
                    x.IsRequired,
                    x.DisplayOrder,
                    x.CreatedAtUtc,
                    documentsBySubSection[x.Id].Select(document => new EventSubSectionDocumentDto(
                        document.Id,
                        document.Name,
                        document.Category,
                        document.FileType,
                        document.Size,
                        document.UploadedAtUtc,
                        document.ExpiresAtUtc,
                        document.ReferenceNumber,
                        document.Notes,
                        document.FileUrl,
                        document.Tags.Select(tag => tag.Tag).ToArray()
                    )).ToArray()))
                .ToArray(),
            entityEvent.AssetId,
            entityEvent.DueDate
        );
    }

    public async Task<EventDto> CreateSubSectionAsync(CreateSubSectionRequest request, CancellationToken cancellationToken = default)
    {
        var entityEvent = await _eventRepository.GetByIdAsync(
          request.EventId,
          _userId);

        if (entityEvent is null)
            throw new ArgumentException("Event not found.");

        var subSection = new SubSection
        {
            Id = Guid.NewGuid(),
            EventId = request.EventId,
            Name = request.Title,
            Description = request.Description,
            CreatedAtUtc = DateTime.UtcNow
        };

        entityEvent.SubSections.Add(subSection);
        await _eventRepository.SaveChangesAsync();

        return MapToDto(entityEvent);
    }

    public async Task<EventDto> UpdateSubSectionAsync(
        Guid eventId,
        Guid subSectionId,
        UpdateEventSubsectionRequest request,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(request.Title))
            throw new ArgumentException("Subsection title is required.");

        var entityEvent = await _eventRepository.GetByIdAsync(
          eventId,
          _userId);

        if (entityEvent is null)
            throw new ArgumentException("Event not found.");

        var subSection = entityEvent.SubSections.FirstOrDefault(x => x.Id == subSectionId);
        if (subSection is null)
            throw new ArgumentException("SubSection not found.");

        subSection.Name = request.Title.Trim();
        subSection.Description = request.Description;

        await _eventRepository.SaveChangesAsync();

        return MapToDto(entityEvent);
    }

    public async Task<bool> DeleteSubSectionAsync(Guid eventId, Guid subSectionId, CancellationToken cancellationToken = default)
    {
        var entityEvent = await _eventRepository.GetByIdAsync(
          eventId,
          _userId);

        if (entityEvent is null)
            throw new ArgumentException("Event not found.");

        var subSection = entityEvent.SubSections.FirstOrDefault(x => x.Id == subSectionId);
        if (subSection is null)
            throw new ArgumentException("SubSection not found.");

        entityEvent.SubSections.Remove(subSection);
        await _eventRepository.SaveChangesAsync();

        return true;
    }
}
