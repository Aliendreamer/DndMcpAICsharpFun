using System.Net;
using System.Net.Sockets;
using System.Text;

using Amazon.Runtime;
using Amazon.S3;
using Amazon.S3.Model;

using AwesomeAssertions;

using DndMcpAICsharpFun.Extensions;
using DndMcpAICsharpFun.Features.Maps;

using DotNet.Testcontainers.Builders;
using DotNet.Testcontainers.Containers;

using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace DndMcpAICsharpFun.Tests.Maps;

/// <summary>
/// One SeaweedFS with two identities: an administrator that makes the buckets and looks into them, and one for the
/// store with only the rights the app has in devinfra (read, write and list on its buckets).
/// </summary>
public sealed class SeaweedFsFixture : IAsyncLifetime
{
    private const string AdminKey = "test-admin", AdminSecret = "test-admin-secret";
    public const string StoreKey = "test-store", StoreSecret = "test-store-secret";
    private const int Buckets = 8;

    private readonly IContainer _container;
    private int _next;

    public SeaweedFsFixture()
    {
        var rights = string.Join(
            ",",
            Enumerable.Range(1, Buckets).SelectMany(i => new[] { $"\"Read:maps-{i}\"", $"\"Write:maps-{i}\"", $"\"List:maps-{i}\"" }));
        var config = $$"""
            {"identities":[
            {"name":"admin","credentials":[{"accessKey":"{{AdminKey}}","secretKey":"{{AdminSecret}}"}],
            "actions":["Admin","Read","Write","List","Tagging"]},
            {"name":"store","credentials":[{"accessKey":"{{StoreKey}}","secretKey":"{{StoreSecret}}"}],
            "actions":[{{rights}}]}]}
            """;
        _container = new ContainerBuilder("chrislusf/seaweedfs:4.58")
            .WithEntrypoint("weed")
            // Every bucket takes several volumes; the default of 8 is used up by the third bucket, whose writes then fail.
            .WithCommand("server", "-dir=/data", "-volume.max=100", "-s3", "-s3.config=/tmp/s3.json")
            .WithResourceMapping(Encoding.UTF8.GetBytes(config), "/tmp/s3.json")
            .WithPortBinding(8333, true)
            .WithWaitStrategy(Wait.ForUnixContainer().UntilInternalTcpPortIsAvailable(8333))
            .Build();
    }

    public string ServiceUrl => $"http://{_container.Hostname}:{_container.GetMappedPublicPort(8333)}";

    public AmazonS3Client Admin { get; private set; } = null!;

    public async ValueTask InitializeAsync()
    {
        await _container.StartAsync();
        Admin = new AmazonS3Client(
            new BasicAWSCredentials(AdminKey, AdminSecret),
            new AmazonS3Config { ServiceURL = ServiceUrl, ForcePathStyle = true, AuthenticationRegion = "us-east-1" });
    }

    public async Task<string> NewBucketAsync(CancellationToken ct)
    {
        var bucket = $"maps-{Interlocked.Increment(ref _next)}";
        // The port answers a little before the server can make a bucket.
        for (var attempt = 1; ; attempt++)
        {
            try
            {
                await Admin.PutBucketAsync(bucket, ct);
                return bucket;
            }
            catch (AmazonServiceException) when (attempt < 60)
            {
                await Task.Delay(500, ct);
            }
        }
    }

    public async ValueTask DisposeAsync()
    {
        Admin?.Dispose();
        await _container.DisposeAsync();
    }
}

public sealed class S3MapImageStoreTests(SeaweedFsFixture seaweed) : IClassFixture<SeaweedFsFixture>
{
    private static readonly MapPicture Picture = new([1, 2, 3, 4], [5, 6], 10, 10);

    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    private static MapImageRef NewRef(long campaignId = 7) => new(campaignId, Guid.NewGuid());

    private static S3MapImageStore Store(string url, string bucket, string secret = SeaweedFsFixture.StoreSecret) =>
        new(
            Options.Create(new MapOptions
            {
                ServiceUrl = url, Bucket = bucket, AccessKey = SeaweedFsFixture.StoreKey, SecretKey = secret,
            }),
            NullLogger<S3MapImageStore>.Instance);

    private async Task<S3MapImageStore> NewStoreAsync() => Store(seaweed.ServiceUrl, await seaweed.NewBucketAsync(Ct));

    private static async Task<byte[]?> ReadAsync(IMapImageStore store, MapImageRef image, MapImageSize size)
    {
        await using var stream = await store.OpenAsync(image, size, Ct);
        if (stream is null)
            return null;
        using var copy = new MemoryStream();
        await stream.CopyToAsync(copy, Ct);
        return copy.ToArray();
    }

    private static async Task<List<StoredMapImage>> ListAsync(IMapImageStore store)
    {
        var found = new List<StoredMapImage>();
        await foreach (var image in store.ListAsync(Ct))
            found.Add(image);
        return found;
    }

    [Fact]
    public async Task A_saved_picture_opens_in_both_sizes_under_its_names()
    {
        var bucket = await seaweed.NewBucketAsync(Ct);
        using var store = Store(seaweed.ServiceUrl, bucket);
        var image = NewRef();

        await store.SaveAsync(image, Picture, Ct);

        (await ReadAsync(store, image, MapImageSize.Full)).Should().Equal(Picture.Full);
        (await ReadAsync(store, image, MapImageSize.Thumb)).Should().Equal(Picture.Thumb);
        var objects = await seaweed.Admin.ListObjectsV2Async(new ListObjectsV2Request { BucketName = bucket }, Ct);
        objects.S3Objects.Select(o => o.Key).Should().BeEquivalentTo(
            $"7/{image.ImageKey:N}/full.webp", $"7/{image.ImageKey:N}/thumb.webp");
    }

    [Fact]
    public async Task A_picture_that_is_not_there_opens_as_null()
    {
        using var store = await NewStoreAsync();

        (await store.OpenAsync(NewRef(), MapImageSize.Full, Ct)).Should().BeNull();
    }

    [Fact]
    public async Task Delete_removes_both_sizes_and_can_be_repeated()
    {
        using var store = await NewStoreAsync();
        var image = NewRef();
        await store.SaveAsync(image, Picture, Ct);

        await store.DeleteAsync(image, Ct);
        await store.DeleteAsync(image, Ct);

        (await store.OpenAsync(image, MapImageSize.Full, Ct)).Should().BeNull();
        (await store.OpenAsync(image, MapImageSize.Thumb, Ct)).Should().BeNull();
    }

    [Fact]
    public async Task List_gives_each_map_once_with_its_time_and_skips_other_names()
    {
        var bucket = await seaweed.NewBucketAsync(Ct);
        using var store = Store(seaweed.ServiceUrl, bucket);
        (await ListAsync(store)).Should().BeEmpty();
        var before = DateTimeOffset.UtcNow.AddMinutes(-1);
        MapImageRef first = NewRef(1), second = NewRef(2);
        await store.SaveAsync(first, Picture, Ct);
        await store.SaveAsync(second, Picture, Ct);
        foreach (var name in new[] { "other.txt", "1/other.txt", $"1/{first.ImageKey:N}/other.txt", "x/y/full.webp" })
            await seaweed.Admin.PutObjectAsync(new PutObjectRequest { BucketName = bucket, Key = name, ContentBody = "x" }, Ct);

        var found = await ListAsync(store);

        found.Select(i => i.Ref).Should().BeEquivalentTo([first, second]);
        found.Should().OnlyContain(i => i.StoredAt > before && i.StoredAt < DateTimeOffset.UtcNow.AddMinutes(1));
    }

    [Fact]
    public async Task A_server_that_is_not_there_makes_every_call_unavailable()
    {
        var listener = new TcpListener(IPAddress.Loopback, 0);
        listener.Start();
        var port = ((IPEndPoint)listener.LocalEndpoint).Port;
        listener.Stop();
        using var store = Store($"http://127.0.0.1:{port}", "maps-1");

        await ShouldBeUnavailableAsync(store);
    }

    [Fact]
    public async Task A_refused_secret_makes_every_call_unavailable()
    {
        using var store = Store(seaweed.ServiceUrl, await seaweed.NewBucketAsync(Ct), secret: "wrong");

        await ShouldBeUnavailableAsync(store);
    }

    [Fact]
    public async Task An_address_that_is_no_address_makes_every_call_unavailable()
    {
        using var store = Store("not an address", "maps-1");

        await ShouldBeUnavailableAsync(store);
    }

    [Fact]
    public async Task A_missing_bucket_is_unavailable_and_not_a_missing_picture()
    {
        using var store = Store(seaweed.ServiceUrl, "maps-8");

        var open = () => store.OpenAsync(NewRef(), MapImageSize.Full, Ct);

        await open.Should().ThrowAsync<MapStoreUnavailableException>();
    }

    [Fact]
    public async Task With_empty_settings_the_store_is_registered_and_not_configured()
    {
        await using var services = new ServiceCollection()
            .AddLogging()
            .AddDndMaps(new ConfigurationBuilder().Build())
            .BuildServiceProvider();

        var store = services.GetRequiredService<IMapImageStore>();

        store.IsConfigured.Should().BeFalse();
        await ShouldBeUnavailableAsync(store);
    }

    [Fact]
    public void The_settings_come_from_the_MapGeneration_section()
    {
        var config = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["MapGeneration:ServiceUrl"] = "http://store:8333",
                ["MapGeneration:Bucket"] = "dnd-maps",
                ["MapGeneration:AccessKey"] = "a",
                ["MapGeneration:SecretKey"] = "s",
            })
            .Build();
        using var services = new ServiceCollection().AddLogging().AddDndMaps(config).BuildServiceProvider();

        services.GetRequiredService<IMapImageStore>().IsConfigured.Should().BeTrue();
        services.GetRequiredService<IOptions<MapOptions>>().Value.Bucket.Should().Be("dnd-maps");
    }

    private static async Task ShouldBeUnavailableAsync(IMapImageStore store)
    {
        var image = NewRef();
        Func<Task> save = () => store.SaveAsync(image, Picture, Ct);
        Func<Task> open = () => store.OpenAsync(image, MapImageSize.Full, Ct);
        Func<Task> delete = () => store.DeleteAsync(image, Ct);
        Func<Task> list = () => ListAsync(store);

        await save.Should().ThrowAsync<MapStoreUnavailableException>();
        await open.Should().ThrowAsync<MapStoreUnavailableException>();
        await delete.Should().ThrowAsync<MapStoreUnavailableException>();
        await list.Should().ThrowAsync<MapStoreUnavailableException>();
    }
}
