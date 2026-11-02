using Application.Contracts;
using Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers;

[ApiController]
[Authorize]
[Route("api/documents")]
public sealed class DocumentsController : ControllerBase
{
    private readonly IDocumentService _documentService;
    private readonly IS3Service _s3Service;

    public DocumentsController(IDocumentService documentService, IS3Service s3Service)
    {
        _documentService = documentService;
        _s3Service = s3Service;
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

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateDocumentRequest request, CancellationToken cancellationToken)
    {
        var created = await _documentService.CreateAsync(request, cancellationToken);
        return Created($"/api/documents/{created.Id}", created);
    }

    [HttpPost("presigned-url")]
    public async Task<IActionResult> GetPresignedUrl([FromBody] PresignedUrlRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.FileName) || string.IsNullOrWhiteSpace(request.ContentType))
        {
            return BadRequest("FileName and ContentType are required.");
        }

        var safeFileName = Path.GetFileName(request.FileName);
        var key = $"documents/{Guid.NewGuid():N}/{safeFileName}";
        var upload = await _s3Service.GetWriteUrl(key, request.ContentType);
        return Ok(upload);
    }

    [HttpGet("presigned-url")]
    public async Task<IActionResult> GetPresignedGetUrl([FromQuery] string fileName)
    {
        var url = await _s3Service.GetReadUrl(fileName);
        return Ok(new { url });
    }

    public class PresignedUrlRequest
    {
        public string FileName { get; set; } = string.Empty;
        public string ContentType { get; set; } = string.Empty;
    }
}
