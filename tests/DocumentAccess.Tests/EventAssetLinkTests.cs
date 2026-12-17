using System.Text.Json;
using Application.Services.Event;
using Domain.Entities;
using Domain.Repositories;
using Infrastructure.Persistence;
using Infrastructure.Persistence.Repositories;
using Microsoft.EntityFrameworkCore;
using Models.Enums;
using Models.Inputs.Event;
using Moq;
using Shared.CurrentUser;
using Xunit;

public sealed class EventAssetLinkTests
{
    [Fact]
    public async Task EditPersistsAssetSelectionAndAllowsUnlinking()
    {
        var ownerId = Guid.NewGuid();
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString()).Options;
        await using var db = new ApplicationDbContext(options);
        var asset = Asset.CreateOther(ownerId, "Workshop");
        var entity = new Event
        {
            Id = Guid.NewGuid(), UserId = ownerId, Title = "Repair",
            CreatedAtUtc = DateTime.UtcNow, EventDate = DateTimeOffset.UtcNow
        };
        db.AddRange(asset, entity);
        await db.SaveChangesAsync();
        db.ChangeTracker.Clear();

        var user = new Mock<ICurrentUserService>();
        user.SetupGet(item => item.UserId).Returns(ownerId);
        var service = new EventService(new EventRepository(db), user.Object, new AssetRepository(db));
        var update = new UpdateEventRequest("Repair", EventType.Other, EventStatus.Active, null, DateTimeOffset.UtcNow);

        Assert.True(await service.UpdateEventAsync(entity.Id, update with { AssetId = asset.Id }));
        Assert.Equal(asset.Id, (await service.GetEventByIdAsync(entity.Id))?.AssetId);

        Assert.True(await service.UpdateEventAsync(entity.Id, update));
        Assert.Equal(asset.Id, (await service.GetEventByIdAsync(entity.Id))?.AssetId);

        Assert.True(await service.UpdateEventAsync(entity.Id, update with { AssetId = null }));
        Assert.Null((await service.GetEventByIdAsync(entity.Id))?.AssetId);
    }

    [Theory]
    [InlineData("{}", false)]
    [InlineData("{\"assetId\":null}", true)]
    public void UpdateDistinguishesAnOmittedAssetFromAnExplicitUnlink(string json, bool hasAssetId)
    {
        var request = JsonSerializer.Deserialize<UpdateEventRequest>(json, new JsonSerializerOptions(JsonSerializerDefaults.Web));

        Assert.NotNull(request);
        Assert.Equal(hasAssetId, request.HasAssetId);
        Assert.Null(request.AssetId);
    }

    [Fact]
    public async Task CreateRejectsAnAssetThatTheCurrentUserDoesNotOwn()
    {
        var ownerId = Guid.NewGuid();
        var assetId = Guid.NewGuid();
        var events = new Mock<IEventRepository>();
        var assets = new Mock<IAssetRepository>();
        var user = new Mock<ICurrentUserService>();
        user.SetupGet(item => item.UserId).Returns(ownerId);
        assets.Setup(store => store.GetByIdAsync(assetId, ownerId, default)).ReturnsAsync((Asset?)null);
        var service = new EventService(events.Object, user.Object, assets.Object);

        await Assert.ThrowsAsync<KeyNotFoundException>(() => service.CreateEventAsync(
            new CreateEventRequest("Test event", EventType.Other, null, DateTimeOffset.UtcNow, assetId)));

        assets.Verify(store => store.GetByIdAsync(assetId, ownerId, default), Times.Once);
        events.VerifyNoOtherCalls();
    }
}
