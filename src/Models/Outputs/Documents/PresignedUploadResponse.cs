namespace Application.Contracts;

public sealed record PresignedUploadResponse(Guid UploadId, string UploadUrl, string FileUrl, string Key);
