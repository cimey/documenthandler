namespace Application.Services.Assets;

public interface IAssetService
{
    Task<AssetDto?> UpdateAsync(Guid id, UpdateAssetRequest request, CancellationToken cancellationToken);
    Task<AssetDto> CreateAsync(CreateAssetRequest request);
    Task<IReadOnlyList<AssetDto>> GetAllAsync(CancellationToken cancellationToken);
    Task<AssetDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken);
    Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken);
}
