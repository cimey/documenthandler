namespace Domain.Entities;

public sealed class PropertyDetails
{
    private PropertyDetails() { }

    internal PropertyDetails(Guid assetId, string? address, string? propertyKind)
    {
        AssetId = assetId;
        Update(address, propertyKind);
    }

    public Guid AssetId { get; private set; }
    public string? Address { get; private set; }
    public string? PropertyKind { get; private set; }

    internal void Update(string? address, string? propertyKind)
    {
        Address = address;
        PropertyKind = propertyKind;
    }
}
