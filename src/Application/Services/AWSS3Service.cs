using Amazon.S3;
using Amazon.S3.Model;
using Application.Interfaces;
using Microsoft.Extensions.Configuration;

namespace Application.Services;

public sealed class AWSS3Service : IS3Service
{
    private readonly string _bucketName;
    private readonly IAmazonS3 _s3Client;

    public AWSS3Service(IConfiguration configuration, IAmazonS3 s3Client)
    {
        _bucketName = configuration["AWS:BucketName"]
            ?? throw new InvalidOperationException("AWS Bucket Name is not configured.");
        _s3Client = s3Client;
    }

    public Task<string> GetReadUrl(string key, int expiresMinutes = 15)
    {
        var request = new GetPreSignedUrlRequest
        {
            BucketName = _bucketName,
            Key = key,
            Expires = DateTime.UtcNow.AddMinutes(expiresMinutes),
            Verb = HttpVerb.GET
        };

        return Task.FromResult(_s3Client.GetPreSignedURL(request));
    }

    public Task<PresignedUpload> GetWriteUrl(string key, string contentType, int expiresMinutes = 15)
    {
        var request = new GetPreSignedUrlRequest
        {
            BucketName = _bucketName,
            Key = key,
            Expires = DateTime.UtcNow.AddMinutes(expiresMinutes),
            Verb = HttpVerb.PUT,
            ContentType = contentType
        };

        var uploadUrl = _s3Client.GetPreSignedURL(request);
        var fileUrl = uploadUrl.Split('?', 2)[0];
        return Task.FromResult(new PresignedUpload(uploadUrl, fileUrl, key));
    }
}
