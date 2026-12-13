using Amazon.Runtime;
using Amazon.S3;
using Amazon.S3.Model;
using DevFlow.Application.Common.Exceptions;
using DevFlow.Application.Common.Interfaces;
using Microsoft.Extensions.Options;
using NotFoundException = DevFlow.Application.Common.Exceptions.NotFoundException;

namespace DevFlow.Infrastructure.Storage;

/// <summary>
/// Stores attachments in a <b>private</b> Supabase Storage bucket via its S3-compatible API.
/// Files are only reachable through the API, which checks project membership.
/// </summary>
public sealed class S3FileStorageService : IFileStorageService
{
    private readonly FileStorageSettings _settings;
    private readonly Lazy<IAmazonS3> _client;
    private volatile bool _bucketReady;

    public S3FileStorageService(IOptions<FileStorageSettings> options)
    {
        _settings = options.Value;
        _client = new Lazy<IAmazonS3>(CreateClient);
    }

    public async Task<string> UploadAsync(Stream content, string extension, string contentType, CancellationToken ct)
    {
        var client = await GetReadyClientAsync(ct);
        var storageKey = $"{DateTime.UtcNow:yyyy/MM}/{Guid.NewGuid():N}{extension.ToLowerInvariant()}";

        try
        {
            var request = new PutObjectRequest
            {
                BucketName = _settings.Bucket,
                Key = storageKey,
                InputStream = content,
                ContentType = contentType,
                AutoCloseStream = false,
            };
            await client.PutObjectAsync(request, ct);
            return storageKey;
        }
        catch (AmazonS3Exception ex)
        {
            throw new ExternalServiceException("Failed to upload the file to storage.", ex);
        }
    }

    public async Task<Stream> OpenReadAsync(string storageKey, CancellationToken ct)
    {
        var client = await GetReadyClientAsync(ct);
        try
        {
            var response = await client.GetObjectAsync(_settings.Bucket, storageKey, ct);
            return response.ResponseStream;
        }
        catch (AmazonS3Exception ex) when (ex.ErrorCode == "NoSuchKey" || ex.StatusCode == System.Net.HttpStatusCode.NotFound)
        {
            throw new NotFoundException("The attachment file no longer exists.");
        }
        catch (AmazonS3Exception ex)
        {
            throw new ExternalServiceException("Failed to read the file from storage.", ex);
        }
    }

    public async Task DeleteAsync(string storageKey, CancellationToken ct)
    {
        var client = await GetReadyClientAsync(ct);
        try
        {
            await client.DeleteObjectAsync(_settings.Bucket, storageKey, ct);
        }
        catch (AmazonS3Exception ex)
        {
            throw new ExternalServiceException("Failed to delete the file from storage.", ex);
        }
    }

    private IAmazonS3 CreateClient()
    {
        if (string.IsNullOrWhiteSpace(_settings.Endpoint)
            || string.IsNullOrWhiteSpace(_settings.Bucket)
            || string.IsNullOrWhiteSpace(_settings.AccessKey)
            || string.IsNullOrWhiteSpace(_settings.SecretKey))
        {
            throw new ExternalServiceException("Attachment storage is not configured (Storage:Endpoint/Bucket/AccessKey/SecretKey).");
        }

        var config = new AmazonS3Config
        {
            ServiceURL = _settings.Endpoint.TrimEnd('/'),
            AuthenticationRegion = string.IsNullOrWhiteSpace(_settings.Region) ? "auto" : _settings.Region,
            ForcePathStyle = true,
        };
        return new AmazonS3Client(new BasicAWSCredentials(_settings.AccessKey, _settings.SecretKey), config);
    }

    private async Task<IAmazonS3> GetReadyClientAsync(CancellationToken ct)
    {
        var client = _client.Value;
        if (_bucketReady)
        {
            return client;
        }

        try
        {
            // Supabase buckets are private by default; never expose attachments anonymously.
            try
            {
                await client.HeadBucketAsync(new HeadBucketRequest { BucketName = _settings.Bucket }, ct);
            }
            catch (AmazonS3Exception ex) when (ex.StatusCode == System.Net.HttpStatusCode.NotFound)
            {
                await client.PutBucketAsync(new PutBucketRequest { BucketName = _settings.Bucket }, ct);
            }
            _bucketReady = true;
            return client;
        }
        catch (AmazonS3Exception ex)
        {
            throw new ExternalServiceException("Attachment storage is unavailable.", ex);
        }
    }
}
