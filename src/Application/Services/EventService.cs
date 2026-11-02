using Application.Interfaces;
using Domain.Entities;
using Domain.Repositories;
using Models.Enums;
using Models.Inputs.Event;
using Models.Outputs.Event;
using Shared.CurrentUser;
using Shared.Utilities;

namespace Application.Services;

public sealed class EventService : IEventService
{
    private readonly IEventRepository _eventRepository;
    private readonly ICurrentUserService _currentUserService;

    private readonly Guid _userId;
    public EventService(IEventRepository eventRepository, ICurrentUserService currentUserService)
    {
        _eventRepository = eventRepository;
        _currentUserService = currentUserService;
        _userId = _currentUserService.UserId;
    }

    public async Task<IReadOnlyList<EventDto>> GetEventsByUserIdAsync(
        CancellationToken cancellationToken = default)
    {
        var events = await _eventRepository.GetByUserIdAsync(_userId, cancellationToken);

        return events.Select(MapToDto).ToList();
    }

    public async Task<EventDto?> GetEventByIdAsync(
        Guid eventId,
        CancellationToken cancellationToken = default)
    {
        var entityEvent = await _eventRepository.GetByIdAsync(
            eventId,
            _userId,
            cancellationToken);

        return entityEvent is null ? null : MapToDto(entityEvent);
    }

    public async Task<EventDto> CreateEventAsync(
        CreateEventRequest request,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(request.Title))
            throw new ArgumentException("Event title is required.");

        var entityEvent = new Event
        {
            Id = Guid.NewGuid(),
            UserId = _userId,
            Title = request.Title.Trim(),
            Type = request.Type,
            Status = EventStatus.Active,
            Description = request.Description,
            EventDate = request.EventDate,
            CreatedAtUtc = DateTime.UtcNow
        };

        await _eventRepository.AddAsync(entityEvent, cancellationToken);
        await _eventRepository.SaveChangesAsync(cancellationToken);

        return MapToDto(entityEvent);
    }

    public async Task<bool> UpdateEventAsync(
        Guid eventId,
        UpdateEventRequest request,
        CancellationToken cancellationToken = default)
    {
        var entityEvent = await _eventRepository.GetByIdAsync(
            eventId,
            _userId,
            cancellationToken);

        if (entityEvent is null)
            return false;

        if (string.IsNullOrWhiteSpace(request.Title))
            throw new ArgumentException("Event title is required.");

        entityEvent.Title = request.Title.Trim();
        entityEvent.Type = request.Type;
        entityEvent.Status = request.Status;
        entityEvent.Description = request.Description;
        entityEvent.EventDate = request.EventDate;
        entityEvent.UpdatedAtUtc = DateTime.UtcNow;

        _eventRepository.Update(entityEvent);
        await _eventRepository.SaveChangesAsync(cancellationToken);

        return true;
    }

    public async Task<bool> DeleteEventAsync(
        Guid eventId,
        CancellationToken cancellationToken = default)
    {
        var entityEvent = await _eventRepository.GetByIdAsync(
            eventId,
            _userId,
            cancellationToken);

        if (entityEvent is null)
            return false;

        _eventRepository.Delete(entityEvent);
        await _eventRepository.SaveChangesAsync(cancellationToken);

        return true;
    }

    private static EventDto MapToDto(Event entityEvent)
    {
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
                    x.CreatedAtUtc))
                .ToArray()
        );
    }

    public async Task<EventDto> CreateSubSectionAsync(CreateSubSectionRequest request, CancellationToken cancellationToken = default)
    {
        var entityEvent = await _eventRepository.GetByIdAsync(
          request.EventId,
          _userId,
          cancellationToken);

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
        await _eventRepository.SaveChangesAsync(cancellationToken);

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
          _userId,
          cancellationToken);

        if (entityEvent is null)
            throw new ArgumentException("Event not found.");

        var subSection = entityEvent.SubSections.FirstOrDefault(x => x.Id == subSectionId);
        if (subSection is null)
            throw new ArgumentException("SubSection not found.");

        subSection.Name = request.Title.Trim();
        subSection.Description = request.Description;

        await _eventRepository.SaveChangesAsync(cancellationToken);

        return MapToDto(entityEvent);
    }

    public async Task<bool> DeleteSubSectionAsync(Guid eventId, Guid subSectionId, CancellationToken cancellationToken = default)
    {
        var entityEvent = await _eventRepository.GetByIdAsync(
          eventId,
          _userId,
          cancellationToken);

        if (entityEvent is null)
            throw new ArgumentException("Event not found.");

        var subSection = entityEvent.SubSections.FirstOrDefault(x => x.Id == subSectionId);
        if (subSection is null)
            throw new ArgumentException("SubSection not found.");

        entityEvent.SubSections.Remove(subSection);
        await _eventRepository.SaveChangesAsync(cancellationToken);

        return true;
    }
}
