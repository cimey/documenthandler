using Application.Services.DocumentEvents;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Models.Inputs.DocumentEvent;

namespace Api.Controllers;

[ApiController]
[Authorize]
[Route("api/document-events")]
public sealed class EventDocumentsController : ControllerBase
{
    private readonly IDocumentEventService _documentEventService;

    public EventDocumentsController(IDocumentEventService documentEventService)
    {
        _documentEventService = documentEventService;
    }

    [HttpGet("~/api/events/{eventId:guid}/documents")]
    public async Task<IActionResult> GetDocumentsByEvent(Guid eventId, CancellationToken cancellationToken)
    {
        var docs = await _documentEventService.GetDocumentsByEventIdAsync(eventId, cancellationToken);
        return Ok(docs);
    }

    [HttpPost]
    public async Task<IActionResult> Attach([FromBody] AttachDocumentToEventRequest request, CancellationToken cancellationToken)
    {
        var result = await _documentEventService.AttachDocumentToEventAsync(request, cancellationToken);
        return Created($"/api/document-events/{result.DocumentId}/{result.EventId}", result);
    }

    [HttpDelete("{documentId:guid}/{eventId:guid}")]
    public async Task<IActionResult> Detach(Guid documentId, Guid eventId, CancellationToken cancellationToken)
    {
        await _documentEventService.DetachDocumentFromEventAsync(documentId, eventId, cancellationToken);
        return NoContent();
    }
}
