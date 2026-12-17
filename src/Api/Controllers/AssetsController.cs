using Application.Services.Assets;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Application.Services.Event;
using Models.Outputs.Event;

namespace Api.Controllers;

[ApiController]
[Authorize]
[Route("api/assets")]
public sealed class AssetsController(IAssetService assetService, IEventService eventService) : ControllerBase
{
    [HttpPut("{id:guid}")]
    public async Task<ActionResult<AssetDto>> Update(Guid id, UpdateAssetRequest request, CancellationToken cancellationToken)
    {
        var asset = await assetService.UpdateAsync(id, request, cancellationToken);
        return asset is null ? NotFound() : Ok(asset);
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
    {
        return await assetService.DeleteAsync(id, cancellationToken) ? NoContent() : NotFound();
    }

    [HttpGet("{id:guid}/events")]
    public async Task<ActionResult<IReadOnlyList<AssetEventDto>>> GetEvents(Guid id, CancellationToken cancellationToken)
    {
        return Ok(await eventService.GetAssetEventsAsync(id, cancellationToken));
    }

    [HttpPost]
    public async Task<ActionResult<AssetDto>> Create(CreateAssetRequest request)
    {
        var asset = await assetService.CreateAsync(request);
        return CreatedAtAction(nameof(GetById), new { id = asset.Id }, asset);
    }

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<AssetDto>>> GetAll(CancellationToken cancellationToken)
    {
        return Ok(await assetService.GetAllAsync(cancellationToken));
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<AssetDto>> GetById(Guid id, CancellationToken cancellationToken)
    {
        var asset = await assetService.GetByIdAsync(id, cancellationToken);
        return asset is null ? NotFound() : Ok(asset);
    }
}
