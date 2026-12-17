using Domain.Entities;
using Xunit;

public sealed class AssetTests
{
    [Fact]
    public void VehicleCreatesAndUpdatesOnlyVehicleDetails()
    {
        var ownerId = Guid.NewGuid();
        var asset = Asset.CreateVehicle(ownerId, " Corolla ", "Toyota", "Corolla", 2021, null);

        Assert.Equal(ownerId, asset.OwnerId);
        Assert.Equal("Corolla", asset.Name);
        Assert.Equal(AssetType.Vehicle, asset.Type);
        Assert.Equal(asset.Id, asset.VehicleDetails!.AssetId);
        Assert.Null(asset.PropertyDetails);

        asset.UpdateVehicleDetails("Toyota", "Corolla", 2022, "TEST");

        Assert.Equal(2022, asset.VehicleDetails.ModelYear);
        Assert.Throws<InvalidOperationException>(() => asset.UpdatePropertyDetails(null, null));
    }

    [Fact]
    public void PropertyCreatesAndUpdatesOnlyPropertyDetails()
    {
        var asset = Asset.CreateProperty(Guid.NewGuid(), "Home", null, "House");

        Assert.Equal(AssetType.Property, asset.Type);
        Assert.Equal(asset.Id, asset.PropertyDetails!.AssetId);
        Assert.Null(asset.VehicleDetails);

        asset.UpdatePropertyDetails("Parkstraat", "House");

        Assert.Equal("Parkstraat", asset.PropertyDetails.Address);
        Assert.Throws<InvalidOperationException>(() => asset.UpdateVehicleDetails(null, null, null, null));
    }

    [Fact]
    public void OtherAssetsRejectTypeSpecificUpdates()
    {
        var asset = Asset.CreateOther(Guid.NewGuid(), "Other");

        Assert.Equal(AssetType.Other, asset.Type);
        Assert.Null(asset.VehicleDetails);
        Assert.Null(asset.PropertyDetails);
        Assert.Throws<InvalidOperationException>(() => asset.UpdatePropertyDetails(null, null));
        Assert.Throws<InvalidOperationException>(() => asset.UpdateVehicleDetails(null, null, null, null));
    }
}
