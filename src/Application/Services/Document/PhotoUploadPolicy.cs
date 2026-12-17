namespace Application.Services.Document;

internal static class PhotoUploadPolicy
{
    private const long MaxPhotoSizeBytes = 10 * 1024 * 1024;
    private static readonly Dictionary<string, string> ContentTypesByExtension = new(StringComparer.OrdinalIgnoreCase)
    {
        ["jpg"] = "image/jpeg",
        ["jpeg"] = "image/jpeg",
        ["png"] = "image/png",
        ["webp"] = "image/webp"
    };

    public static void ValidateUpload(string contentType, long? sizeBytes)
    {
        if (!ContentTypesByExtension.Values.Contains(contentType, StringComparer.OrdinalIgnoreCase))
            throw new ArgumentException("Choose a JPEG, PNG, or WebP image.", nameof(contentType));

        if (sizeBytes is null or <= 0 or > MaxPhotoSizeBytes)
            throw new ArgumentException("Photos must be non-empty and at most 10 MiB.", nameof(sizeBytes));
    }

    public static void ValidateStoredFileType(string fileType)
    {
        if (!ContentTypesByExtension.ContainsKey(fileType))
            throw new ArgumentException("Choose a JPEG, PNG, or WebP image.", nameof(fileType));
    }
}
