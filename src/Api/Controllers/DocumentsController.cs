using Application.Services.Document;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Models.Enums;
using Models.Inputs.Documents;
using Models.Inputs.EventDocuments;

namespace Api.Controllers;

[ApiController]
[Authorize]
[Route("api/documents")]
public sealed class DocumentsController : ControllerBase
{
    private readonly IDocumentService _documentService;
    public DocumentsController(IDocumentService documentService)
    {
        _documentService = documentService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll(CancellationToken cancellationToken)
    {
        var documents = await _documentService.GetAllAsync(cancellationToken);
        return Ok(documents);
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id, CancellationToken cancellationToken)
    {
        var document = await _documentService.GetByIdAsync(id, cancellationToken);
        return document is null ? NotFound() : Ok(document);
    }

    [HttpPatch("{id:guid}/category")]
    public async Task<IActionResult> UpdateCategory(
        Guid id, [FromBody] UpdateDocumentCategoryRequest request, CancellationToken cancellationToken)
    {
        return await _documentService.UpdateCategoryAsync(id, request.Category, cancellationToken)
            ? NoContent()
            : NotFound();
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateDocumentRequest request, CancellationToken cancellationToken)
    {
        var created = await _documentService.CreateAsync(request, cancellationToken);
        return Created($"/api/documents/{created.Id}", created);
    }

    [HttpPost("presigned-url")]
    public async Task<IActionResult> GetPresignedUrl(
        [FromBody] PresignedUrlRequest request, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.FileName) || string.IsNullOrWhiteSpace(request.ContentType))
        {
            return BadRequest("FileName and ContentType are required.");
        }

        var upload = await _documentService.StartUploadAsync(
            request.FileName, request.ContentType, request.EventId, request.SubSectionId,
            cancellationToken, request.AttachmentPurpose, request.SizeBytes);
        return Ok(upload);
    }

    [HttpGet("presigned-url")]
    public async Task<IActionResult> GetPresignedGetUrl([FromQuery] Guid documentId, CancellationToken cancellationToken)
    {
        var url = await _documentService.GetDownloadUrlAsync(documentId, cancellationToken);
        return url is null ? NotFound() : Ok(new { url });
    }

    [HttpPost("detach/{documentId:guid}/event/{eventId:guid}/subsection/{subSectionId:guid}")]
    public async Task<IActionResult> UnlinkDocument(Guid documentId, Guid eventId, Guid subSectionId, CancellationToken cancellationToken)
    {
        var result = await _documentService.DetachDocumentFromEventAsync(
            new DetachDocumentFromEventRequest(documentId, eventId, subSectionId));
        return result ? NoContent() : NotFound();
    }

    public class PresignedUrlRequest
    {
        public string FileName { get; set; } = string.Empty;
        public string ContentType { get; set; } = string.Empty;
        public Guid? EventId { get; set; }
        public Guid? SubSectionId { get; set; }
        public EventAttachmentPurpose AttachmentPurpose { get; set; } = EventAttachmentPurpose.SupportingDocument;
        public long? SizeBytes { get; set; }
    }
}
