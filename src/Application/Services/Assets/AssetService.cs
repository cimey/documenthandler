using Domain.Entities;
using Domain.Repositories;
using Shared.CurrentUser;

namespace Application.Services.Assets;

public sealed class AssetService(IAssetRepository repository, ICurrentUserService currentUser) : IAssetService
{
    public async Task<AssetDto> CreateAsync(CreateAssetRequest request)
    {
        var ownerId = currentUser.UserId;
        var asset = request switch
        {
            { Type: AssetType.Other, PropertyDetails: null, VehicleDetails: null } =>
                Asset.CreateOther(ownerId, request.Name, request.Notes),
            { Type: AssetType.Property, PropertyDetails: { } property, VehicleDetails: null } =>
                Asset.CreateProperty(ownerId, request.Name, property.Address, property.PropertyKind, request.Notes),
            { Type: AssetType.Vehicle, VehicleDetails: { } vehicle, PropertyDetails: null } =>
                Asset.CreateVehicle(ownerId, request.Name, vehicle.Make, vehicle.Model, vehicle.ModelYear,
                    vehicle.RegistrationPlate, request.Notes),
            _ => throw new ArgumentException("Provide only the details required by the selected asset type.")
        };

        await repository.AddAsync(asset);
        await repository.SaveChangesAsync();
        return ToDto(asset);
    }

    public async Task<IReadOnlyList<AssetDto>> GetAllAsync(CancellationToken cancellationToken)
    {
        var assets = await repository.GetByOwnerIdAsync(currentUser.UserId, cancellationToken);
        return assets.Select(ToDto).ToList();
    }

    public async Task<AssetDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        var asset = await repository.GetByIdAsync(id, currentUser.UserId, cancellationToken);
        return asset is null ? null : ToDto(asset);
    }

    public async Task<AssetDto?> UpdateAsync(Guid id, UpdateAssetRequest request, CancellationToken cancellationToken)
    {
        var asset = await repository.GetForUpdateAsync(id, currentUser.UserId, cancellationToken);
        if (asset is null) return null;

        switch (asset.Type, request.PropertyDetails, request.VehicleDetails)
        {
            case (AssetType.Property, { } property, null):
                asset.UpdatePropertyDetails(property.Address, property.PropertyKind);
                break;
            case (AssetType.Vehicle, null, { } vehicle):
                asset.UpdateVehicleDetails(vehicle.Make, vehicle.Model, vehicle.ModelYear, vehicle.RegistrationPlate);
                break;
            case (AssetType.Other, null, null):
                break;
            default:
                throw new ArgumentException("Provide only the details required by the asset type.");
        }

        asset.UpdateDescription(request.Name, request.Notes);
        await repository.SaveChangesAsync();
        return ToDto(asset);
    }

    public Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken)
    {
        return repository.DeleteOwnedAsync(id, currentUser.UserId, cancellationToken);
    }

    private static AssetDto ToDto(Asset asset)
    {
        var property = asset.PropertyDetails;
        var vehicle = asset.VehicleDetails;

        return new AssetDto(
            asset.Id, asset.Name, asset.Type, asset.Notes,
            property is null ? null : new AssetPropertyDetails(property.Address, property.PropertyKind),
            vehicle is null ? null : new AssetVehicleDetails(
                vehicle.Make, vehicle.Model, vehicle.ModelYear, vehicle.RegistrationPlate));
    }
}
