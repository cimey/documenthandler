namespace Application.Services.AWS;

public interface IS3Service
{
    Task<PresignedUpload> GetWriteUrl(string key, string contentType, int expiresMinutes = 15);

    Task<string> GetReadUrl(string key, int expiresMinutes = 15);
}

public sealed record PresignedUpload(string UploadUrl, string FileUrl, string Key);
