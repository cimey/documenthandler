using Api.Controllers;
using Application.Contracts;
using Domain.Entities;
using Domain.Repositories;
using Microsoft.AspNetCore.Mvc;
using Moq;
using Shared.CurrentUser;
using Xunit;
using Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Application.Services.DocumentEvents;
using Application.Services.AWS;
using Application.Services.Document;
using Infrastructure.Persistence.Repositories;

public class DocumentAccessTests
{
    private readonly Guid userId = Guid.NewGuid();
    private readonly Guid eventId = Guid.NewGuid();
    private readonly Guid documentId = Guid.NewGuid();
    private readonly Mock<IDocumentRepository> documents = new();
    private readonly Mock<IEventRepository> events = new();
    private readonly Mock<IPendingUploadRepository> pendingUploads = new();
    private readonly Mock<IEventDocumentLookupsRepository> eventDocumentLookups = new();
    private readonly Mock<IDocumentEventRepository> links = new(MockBehavior.Strict);

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task PresignSavesTheIdAndDestinationBeforeReturning(bool withEvent)
    {
        var sectionId = Guid.NewGuid();
        var destination = new Event { Id = eventId, UserId = userId };
        destination.SubSections.Add(new SubSection { Id = sectionId, EventId = eventId });
        events.Setup(r => r.GetByIdAsync(eventId, userId)).ReturnsAsync(destination);
        var s3 = new Mock<IS3Service>(MockBehavior.Strict);
        s3.Setup(s => s.GetWriteUrl(It.IsAny<string>(), "application/pdf", 15))
            .ReturnsAsync((string key, string _, int _) => new PresignedUpload("signed-url", "file-url", key));
        var service = CreateDocumentService(s3.Object);
        var controller = new DocumentsController(service);

        var result = Assert.IsType<OkObjectResult>(await controller.GetPresignedUrl(
            new()
            {
                FileName = "invoice.pdf",
                ContentType = "application/pdf",
                EventId = withEvent ? eventId : null,
                SubSectionId = withEvent ? sectionId : null
            }, default));
        var upload = Assert.IsType<PresignedUploadResponse>(result.Value);

        Assert.NotEqual(Guid.Empty, upload.UploadId);
        Assert.Equal($"documents/{userId:N}/{upload.UploadId:N}/invoice.pdf", upload.Key);
        Assert.Equal("signed-url", upload.UploadUrl);
        Assert.Equal("file-url", upload.FileUrl);
        s3.Verify(s => s.GetWriteUrl(upload.Key, "application/pdf", 15), Times.Once);
        pendingUploads.Verify(r => r.AddAsync(It.Is<PendingUpload>(row =>
            row.Id == upload.UploadId && row.UserId == userId && row.S3Key == upload.Key &&
            row.EventId == (withEvent ? eventId : (Guid?)null) &&
            row.SubSectionId == (withEvent ? sectionId : (Guid?)null) &&
            row.ExpiresAtUtc == row.CreatedAtUtc.AddMinutes(15)), default), Times.Once);
    }

    [Fact]
    public async Task PresignRejectsSectionFromAnotherEvent()
    {
        events.Setup(r => r.GetByIdAsync(eventId, userId))
            .ReturnsAsync(new Event { Id = eventId, UserId = userId });
        var s3 = new Mock<IS3Service>(MockBehavior.Strict);
        await Assert.ThrowsAsync<ArgumentException>(() => CreateDocumentService(s3.Object)
            .StartUploadAsync("invoice.pdf", "application/pdf", eventId, Guid.NewGuid(), default));
        s3.VerifyNoOtherCalls();
        pendingUploads.VerifyNoOtherCalls();
    }

    private DocumentService CreateDocumentService(IS3Service s3) =>
        new(documents.Object, CurrentUser(), s3, events.Object, pendingUploads.Object, eventDocumentLookups.Object);

    private ICurrentUserService CurrentUser()
        => Mock.Of<ICurrentUserService>(u => u.UserId == userId && u.IsAuthenticated == true);

    private DocumentEventService Attachments() => new(links.Object, documents.Object,
        Mock.Of<ISubSectionRepository>(), events.Object, CurrentUser());

    [Fact]
    public async Task RepositoryHidesForeignAndUnownedDocuments()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString()).Options;
        await using var db = new ApplicationDbContext(options);
        var own = new Document { Id = documentId, UserId = userId };
        var foreign = new Document { Id = Guid.NewGuid(), UserId = Guid.NewGuid() };
        var unowned = new Document { Id = Guid.NewGuid() };
        db.Documents.AddRange(own, foreign, unowned);
        await db.SaveChangesAsync();
        var repository = new DocumentRepository(db, CurrentUser());
        Assert.Equal(documentId, Assert.Single(await repository.GetAllAsync()).Id);
        Assert.NotNull(await repository.GetByIdAsync(documentId));
        Assert.Null(await repository.GetByIdAsync(foreign.Id));
        Assert.Null(await repository.GetByIdAsync(unowned.Id));
    }

    [Fact]
    public async Task CreationAssignsAuthenticatedOwner()
    {
        documents.Setup(r => r.AddAsync(It.IsAny<Document>(), default))
            .ReturnsAsync((Document d, CancellationToken _) => d);
        var service = CreateDocumentService(Mock.Of<IS3Service>());
        var result = await service.CreateAsync(new("a.pdf", "Other", "pdf", "1 KB",
            null, null, null, $"https://bucket/documents/{userId:N}/upload/a.pdf", null));
        Assert.Equal(userId, result.UserId);
    }

    [Fact]
    public async Task CreationRejectsAnotherUsersFile()
    {
        var service = CreateDocumentService(Mock.Of<IS3Service>());
        await Assert.ThrowsAsync<ArgumentException>(() => service.CreateAsync(new(
            "a.pdf", "Other", "pdf", "1 KB", null, null, null,
            $"https://bucket/documents/{Guid.NewGuid():N}/upload/a.pdf", null)));
        documents.Verify(r => r.AddAsync(It.IsAny<Document>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task ForeignOrMissingEventCannotBeReadAttachedOrDetached()
    {
        var service = Attachments();
        await Assert.ThrowsAsync<KeyNotFoundException>(() => service.GetDocumentsByEventIdAsync(eventId));
        await Assert.ThrowsAsync<KeyNotFoundException>(() => service.AttachDocumentToEventAsync(new(documentId, eventId, null)));
        await Assert.ThrowsAsync<KeyNotFoundException>(() => service.DetachDocumentFromEventAsync(documentId, eventId));
        events.Verify(r => r.GetByIdAsync(eventId, userId), Times.Exactly(3));
        links.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task ForeignOrMissingDocumentCannotBeAttachedOrDetached()
    {
        events.Setup(r => r.GetByIdAsync(eventId, userId))
            .ReturnsAsync(new Event { Id = eventId, UserId = userId });
        var service = Attachments();
        await Assert.ThrowsAsync<KeyNotFoundException>(() => service.AttachDocumentToEventAsync(new(documentId, eventId, null)));
        await Assert.ThrowsAsync<KeyNotFoundException>(() => service.DetachDocumentFromEventAsync(documentId, eventId));
        links.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task OwnedDocumentCanBeAttachedToOwnedEvent()
    {
        events.Setup(r => r.GetByIdAsync(eventId, userId))
            .ReturnsAsync(new Event { Id = eventId, UserId = userId });
        documents.Setup(r => r.GetByIdAsync(documentId, default))
            .ReturnsAsync(new Document { Id = documentId, UserId = userId });
        links.Setup(r => r.AddAsync(It.IsAny<EventDocumentsLookup>(), default))
            .ReturnsAsync((EventDocumentsLookup link, CancellationToken _) => link);
        var result = await Attachments().AttachDocumentToEventAsync(new(documentId, eventId, null));
        Assert.Equal(documentId, result.DocumentId);
        Assert.Equal(eventId, result.EventId);
    }

    [Fact]
    public async Task OwnedRecordCannotSignAnotherUsersKey()
    {
        documents.Setup(r => r.GetByIdAsync(documentId, default)).ReturnsAsync(new Document
        {
            Id = documentId,
            UserId = userId,
            FileUrl = $"https://bucket/documents/{Guid.NewGuid():N}/upload/a.pdf"
        });
        var s3 = new Mock<IS3Service>(MockBehavior.Strict);
        var service = CreateDocumentService(s3.Object);
        var controller = new DocumentsController(service);
        Assert.IsType<NotFoundResult>(await controller.GetPresignedGetUrl(documentId, default));
        s3.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task MissingDocumentDoesNotGenerateDownloadUrl()
    {
        var s3 = new Mock<IS3Service>(MockBehavior.Strict);
        var service = CreateDocumentService(s3.Object);
        var controller = new DocumentsController(service);
        Assert.IsType<NotFoundResult>(await controller.GetPresignedGetUrl(documentId, default));
        s3.VerifyNoOtherCalls();
    }
}
