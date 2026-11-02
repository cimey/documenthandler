using Application.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Models.Inputs.Event;
using Models.Outputs.Event;
using Shared.CurrentUser;

namespace Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public sealed class EventsController : ControllerBase
    {
        private readonly IEventService _eventService;
        private readonly ICurrentUserService _currentUserService;
        public EventsController(IEventService eventService, ICurrentUserService currentUserService)
        {
            _eventService = eventService;
            _currentUserService = currentUserService;
        }

        [HttpGet]
        public async Task<ActionResult<IReadOnlyList<EventDto>>> GetEventsByUser(
            CancellationToken cancellationToken)
        {
            var events = await _eventService.GetEventsByUserIdAsync(cancellationToken);

            return Ok(events);
        }

        [HttpGet("{eventId:guid}")]
        public async Task<ActionResult<EventDto>> GetEventById(Guid eventId, CancellationToken cancellationToken)
        {
            var entityEvent = await _eventService.GetEventByIdAsync(
                eventId,
                cancellationToken);

            if (entityEvent is null)
                return NotFound();

            return Ok(entityEvent);
        }

        [HttpPost]
        public async Task<ActionResult<EventDto>> CreateEvent(
            [FromBody] CreateEventRequest request,
            CancellationToken cancellationToken)
        {
            var createdEvent = await _eventService.CreateEventAsync(
                request,
                cancellationToken);

            return CreatedAtAction(
                nameof(GetEventById),
                new
                {
                    eventId = createdEvent.Id
                },
                createdEvent);
        }

        [HttpPut("{eventId:guid}")]
        public async Task<IActionResult> UpdateEvent(
            Guid eventId,
            [FromBody] UpdateEventRequest request,
            CancellationToken cancellationToken)
        {
            var updated = await _eventService.UpdateEventAsync(
                eventId,
                request,
                cancellationToken);

            if (!updated)
                return NotFound();

            return NoContent();
        }

        [HttpDelete("{eventId:guid}")]
        public async Task<IActionResult> DeleteEvent(Guid eventId, CancellationToken cancellationToken)
        {
            var deleted = await _eventService.DeleteEventAsync(
                eventId,
                cancellationToken);

            if (!deleted)
                return NotFound();

            return NoContent();
        }

        [HttpPost("{eventId:guid}/subsections")]
        public async Task<IActionResult> CreateSubSection(
            [FromBody] CreateSubSectionRequest request,
            CancellationToken cancellationToken)
        {
            var createdSubSection = await _eventService.CreateSubSectionAsync(
                request,
                cancellationToken);
            return Ok(createdSubSection);
        }

        [HttpPut("{eventId:guid}/subsections/{subSectionId:guid}")]
        public async Task<IActionResult> UpdateSubSection(
            Guid eventId,
            Guid subSectionId,
            [FromBody] UpdateEventSubsectionRequest request,
            CancellationToken cancellationToken)
        {
            var updatedSubSection = await _eventService.UpdateSubSectionAsync(
                eventId,
                subSectionId,
                request,
                cancellationToken);
            return Ok(updatedSubSection);
        }

        [HttpDelete("{eventId:guid}/subsections/{subSectionId:guid}")]
        public async Task<IActionResult> DeleteSubSection(
            Guid eventId,
            Guid subSectionId,
            CancellationToken cancellationToken)
        {
            var deleted = await _eventService.DeleteSubSectionAsync(
                eventId,
                subSectionId,
                cancellationToken);

            if (!deleted)
                return NotFound();

            return NoContent();
        }
    }
}
