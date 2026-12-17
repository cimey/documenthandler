namespace Domain.Entities;

public enum AssetType
{
    Other = 0,
    Property = 1,
    Vehicle = 2
}

public sealed class Asset : BaseEntity<Guid>
{
    private Asset() { }

    public Guid OwnerId { get; private set; }
    public string Name { get; private set; } = string.Empty;
    public AssetType Type { get; private set; }
    public string? Notes { get; private set; }

    public User Owner { get; private set; } = null!;
    public VehicleDetails? VehicleDetails { get; private set; }
    public PropertyDetails? PropertyDetails { get; private set; }

    public static Asset CreateOther(Guid ownerId, string name, string? notes = null)
        => Create(ownerId, name, notes, AssetType.Other);

    public static Asset CreateProperty(Guid ownerId, string name, string? address,
        string? propertyKind, string? notes = null)
    {
        var asset = Create(ownerId, name, notes, AssetType.Property);
        asset.PropertyDetails = new PropertyDetails(asset.Id, address, propertyKind);
        return asset;
    }

    public static Asset CreateVehicle(Guid ownerId, string name, string? make, string? model,
        int? modelYear, string? registrationPlate, string? notes = null)
    {
        var asset = Create(ownerId, name, notes, AssetType.Vehicle);
        asset.VehicleDetails = new VehicleDetails(asset.Id, make, model, modelYear, registrationPlate);
        return asset;
    }

    public void UpdateDescription(string name, string? notes)
    {
        Name = ValidateName(name);
        Notes = notes;
        UpdatedAtUtc = DateTime.UtcNow;
    }

    public void UpdatePropertyDetails(string? address, string? propertyKind)
    {
        if (Type != AssetType.Property || PropertyDetails is null)
            throw new InvalidOperationException("Updating property details requires a property asset with its details loaded.");

        PropertyDetails.Update(address, propertyKind);
        UpdatedAtUtc = DateTime.UtcNow;
    }

    public void UpdateVehicleDetails(string? make, string? model, int? modelYear, string? registrationPlate)
    {
        if (Type != AssetType.Vehicle || VehicleDetails is null)
            throw new InvalidOperationException("Updating vehicle details requires a vehicle asset with its details loaded.");

        VehicleDetails.Update(make, model, modelYear, registrationPlate);
        UpdatedAtUtc = DateTime.UtcNow;
    }

    private static Asset Create(Guid ownerId, string name, string? notes, AssetType type)
    {
        if (ownerId == Guid.Empty)
            throw new ArgumentException("An asset owner is required.", nameof(ownerId));

        return new Asset
        {
            Id = Guid.NewGuid(),
            OwnerId = ownerId,
            Name = ValidateName(name),
            Type = type,
            Notes = notes,
            CreatedAtUtc = DateTime.UtcNow
        };
    }

    private static string ValidateName(string name)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        var trimmedName = name.Trim();
        if (trimmedName.Length > 250)
            throw new ArgumentException("Asset names must be at most 250 characters.", nameof(name));

        return trimmedName;
    }
}
