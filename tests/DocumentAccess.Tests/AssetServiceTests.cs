using Application.Services.Assets;
using Domain.Entities;
using Domain.Repositories;
using Moq;
using Shared.CurrentUser;
using Xunit;

public sealed class AssetServiceTests
{
    [Fact]
    public async Task CreateVehicleSavesTheAssetWithTheAuthenticatedOwner()
    {
        var ownerId = Guid.NewGuid();
        var currentUser = new Mock<ICurrentUserService>();
        currentUser.SetupGet(user => user.UserId).Returns(ownerId);
        var repository = new Mock<IAssetRepository>(MockBehavior.Strict);
        var sequence = new MockSequence();
        repository.InSequence(sequence)
            .Setup(store => store.AddAsync(It.Is<Asset>(asset =>
                asset.OwnerId == ownerId && asset.VehicleDetails!.Make == "Toyota")))
            .Returns(Task.CompletedTask);
        repository.InSequence(sequence).Setup(store => store.SaveChangesAsync()).Returns(Task.CompletedTask);
        var service = new AssetService(repository.Object, currentUser.Object);

        var asset = await service.CreateAsync(new CreateAssetRequest(
            "Corolla", AssetType.Vehicle, VehicleDetails: new("Toyota", "Corolla", 2021, null)));

        Assert.NotEqual(Guid.Empty, asset.Id);
        Assert.Equal("Toyota", asset.VehicleDetails?.Make);
        repository.Verify(store => store.SaveChangesAsync(), Times.Once);
    }

    [Fact]
    public async Task CreateRejectsDetailsForTheWrongAssetTypeBeforeSaving()
    {
        var repository = new Mock<IAssetRepository>();
        var service = new AssetService(repository.Object, Mock.Of<ICurrentUserService>());

        await Assert.ThrowsAsync<ArgumentException>(() => service.CreateAsync(new CreateAssetRequest(
            "Corolla", AssetType.Vehicle, PropertyDetails: new(null, "House"))));

        repository.VerifyNoOtherCalls();
    }
}
