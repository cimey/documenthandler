using System.ComponentModel.DataAnnotations;
using Domain.Entities;

namespace Application.Services.Assets;

public sealed record CreateAssetRequest(
    string Name,
    AssetType Type,
    string? Notes = null,
    AssetPropertyDetails? PropertyDetails = null,
    AssetVehicleDetails? VehicleDetails = null);

public sealed record UpdateAssetRequest(
    string Name,
    string? Notes,
    AssetPropertyDetails? PropertyDetails,
    AssetVehicleDetails? VehicleDetails);

public sealed record AssetPropertyDetails(
    [StringLength(500)] string? Address,
    [StringLength(100)] string? PropertyKind);

public sealed record AssetVehicleDetails(
    [StringLength(100)] string? Make,
    [StringLength(100)] string? Model,
    int? ModelYear,
    [StringLength(32)] string? RegistrationPlate);

public sealed record AssetDto(
    Guid Id,
    string Name,
    AssetType Type,
    string? Notes,
    AssetPropertyDetails? PropertyDetails,
    AssetVehicleDetails? VehicleDetails);
