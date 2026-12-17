using Application.Services.Assets;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers;

[ApiController]
[Authorize]
[Route("api/assets/{assetId:guid}/documents")]
public sealed class AssetDocumentsController(IAssetDocumentService service) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<AssetDocumentDto>>> GetAll(Guid assetId, CancellationToken cancellationToken)
    {
        return Ok(await service.ListAsync(assetId, cancellationToken));
    }

    [HttpPost]
    public async Task<IActionResult> Attach(
        Guid assetId, AttachAssetDocumentRequest request, CancellationToken cancellationToken)
    {
        return await service.AttachAsync(assetId, request, cancellationToken)
            ? NoContent()
            : Problem(detail: "This document is already attached to the asset.", statusCode: StatusCodes.Status409Conflict);
    }

    [HttpDelete("{documentId:guid}")]
    public async Task<IActionResult> Detach(Guid assetId, Guid documentId, CancellationToken cancellationToken)
    {
        return await service.DetachAsync(assetId, documentId, cancellationToken) ? NoContent() : NotFound();
    }
}
