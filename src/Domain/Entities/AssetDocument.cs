namespace Domain.Entities;

public enum AssetDocumentPurpose
{
    SupportingDocument = 0,
    Photo = 1
}

public sealed class AssetDocument
{
    private AssetDocument() { }

    public AssetDocument(Guid assetId, Guid documentId, AssetDocumentPurpose purpose)
    {
        if (!Enum.IsDefined(purpose))
            throw new ArgumentOutOfRangeException(nameof(purpose));

        AssetId = assetId;
        DocumentId = documentId;
        Purpose = purpose;
        AttachedAtUtc = DateTime.UtcNow;
    }

    public Guid AssetId { get; private set; }
    public Guid DocumentId { get; private set; }
    public AssetDocumentPurpose Purpose { get; private set; }
    public DateTime AttachedAtUtc { get; private set; }

    public Asset Asset { get; private set; } = null!;
    public Document Document { get; private set; } = null!;
}
