using System.Globalization;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;

using Amazon.Runtime;
using Amazon.S3;
using Amazon.S3.Model;

using Microsoft.Extensions.Options;

namespace DndMcpAICsharpFun.Features.Maps;

/// <summary>Map pictures in an S3-compatible store (SeaweedFS), as <c>{campaignId}/{imageKey}/full.webp</c> and <c>thumb.webp</c>.</summary>
public sealed partial class S3MapImageStore(IOptions<MapStorageOptions> options, ILogger<S3MapImageStore> log)
    : IMapImageStore, IDisposable
{
    private static readonly TimeSpan Limit = TimeSpan.FromSeconds(10);

    private readonly MapStorageOptions _options = options.Value;
    private readonly Lock _making = new();
    private AmazonS3Client? _client;

    public bool IsConfigured =>
        !string.IsNullOrWhiteSpace(_options.ServiceUrl) && !string.IsNullOrWhiteSpace(_options.Bucket)
        && !string.IsNullOrWhiteSpace(_options.AccessKey) && !string.IsNullOrWhiteSpace(_options.SecretKey);

    public Task SaveAsync(MapImageRef image, MapPicture picture, CancellationToken ct) =>
        CallAsync(
            async client =>
            {
                await PutAsync(client, Name(image, MapImageSize.Full), picture.Full, ct);
                await PutAsync(client, Name(image, MapImageSize.Thumb), picture.Thumb, ct);
                return true;
            },
            ct);

    public Task<Stream?> OpenAsync(MapImageRef image, MapImageSize size, CancellationToken ct) =>
        CallAsync<Stream?>(
            async client =>
            {
                try
                {
                    using var response = await client.GetObjectAsync(_options.Bucket, Name(image, size), ct);
                    // Read here, so that a connection that breaks is reported like every other failure.
                    var copy = new MemoryStream();
                    await response.ResponseStream.CopyToAsync(copy, ct);
                    copy.Position = 0;
                    return copy;
                }
                catch (AmazonS3Exception e) when (e.ErrorCode == "NoSuchKey")
                {
                    return null;
                }
            },
            ct);

    public Task DeleteAsync(MapImageRef image, CancellationToken ct) =>
        CallAsync(
            async client =>
            {
                await client.DeleteObjectAsync(_options.Bucket, Name(image, MapImageSize.Full), ct);
                await client.DeleteObjectAsync(_options.Bucket, Name(image, MapImageSize.Thumb), ct);
                return true;
            },
            ct);

    public async IAsyncEnumerable<StoredMapImage> ListAsync([EnumeratorCancellation] CancellationToken ct)
    {
        // Read in full before the first entry: a caller that removes what no map names must not act on half a list.
        var found = await CallAsync(client => ReadListAsync(client, ct), ct);
        foreach (var (image, storedAt) in found)
            yield return new StoredMapImage(image, storedAt);
    }

    public void Dispose() => _client?.Dispose();

    private async Task<Dictionary<MapImageRef, DateTimeOffset>> ReadListAsync(AmazonS3Client client, CancellationToken ct)
    {
        var found = new Dictionary<MapImageRef, DateTimeOffset>();
        var request = new ListObjectsV2Request { BucketName = _options.Bucket };
        ListObjectsV2Response response;
        do
        {
            response = await client.ListObjectsV2Async(request, ct);
            foreach (var item in response.S3Objects ?? [])
            {
                var match = PictureName().Match(item.Key);
                if (!match.Success
                    || !long.TryParse(match.Groups[1].ValueSpan, NumberStyles.None, CultureInfo.InvariantCulture, out var campaignId)
                    || item.LastModified is not { } modified)
                {
                    continue;
                }

                var image = new MapImageRef(campaignId, Guid.ParseExact(match.Groups[2].Value, "N"));
                var storedAt = new DateTimeOffset(modified.ToUniversalTime());
                if (!found.TryGetValue(image, out var known) || storedAt > known)
                    found[image] = storedAt;
            }

            request.ContinuationToken = response.NextContinuationToken;
        }
        while (response.IsTruncated == true);

        return found;
    }

    private async Task PutAsync(AmazonS3Client client, string name, byte[] bytes, CancellationToken ct)
    {
        using var content = new MemoryStream(bytes, writable: false);
        await client.PutObjectAsync(
            new PutObjectRequest { BucketName = _options.Bucket, Key = name, InputStream = content, ContentType = "image/webp" },
            ct);
    }

    private async Task<T> CallAsync<T>(Func<AmazonS3Client, Task<T>> call, CancellationToken ct)
    {
        if (!IsConfigured)
            throw new MapStoreUnavailableException();

        try
        {
            return await call(Client());
        }
        catch (Exception e) when (!ct.IsCancellationRequested)
        {
            // The message of the error can hold the name of an object, so only its kind is logged.
            var answer = e as AmazonServiceException;
            log.LogWarning(
                "The map picture store failed: {Error} {Status} {Code}", e.GetType().Name, answer?.StatusCode, answer?.ErrorCode);
            throw new MapStoreUnavailableException();
        }
    }

    private AmazonS3Client Client()
    {
        lock (_making)
        {
            return _client ??= new AmazonS3Client(
                new BasicAWSCredentials(_options.AccessKey, _options.SecretKey),
                new AmazonS3Config
                {
                    ServiceURL = _options.ServiceUrl,
                    ForcePathStyle = true,
                    AuthenticationRegion = "us-east-1",
                    RequestChecksumCalculation = RequestChecksumCalculation.WHEN_REQUIRED,
                    ResponseChecksumValidation = ResponseChecksumValidation.WHEN_REQUIRED,
                    ConnectTimeout = Limit,
                    Timeout = Limit,
                    MaxErrorRetry = 1,
                });
        }
    }

    private static string Name(MapImageRef image, MapImageSize size) =>
        string.Create(
            CultureInfo.InvariantCulture,
            $"{image.CampaignId}/{image.ImageKey:N}/{(size == MapImageSize.Full ? "full" : "thumb")}.webp");

    [GeneratedRegex(@"^([0-9]+)/([0-9a-f]{32})/(?:full|thumb)\.webp\z")]
    private static partial Regex PictureName();
}
