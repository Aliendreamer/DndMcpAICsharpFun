using System.Net;
using System.Security.Claims;
using System.Text.Encodings.Web;

using AwesomeAssertions;

using DndMcpAICsharpFun.Extensions;
using DndMcpAICsharpFun.Features.Maps;
using DndMcpAICsharpFun.Features.Mcp;
using DndMcpAICsharpFun.Infrastructure.Persistence.DbSession;
using DndMcpAICsharpFun.Tests.Persistence;
using DndMcpAICsharpFun.Tests.TestDoubles;

using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.TestHost;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

using static DndMcpAICsharpFun.Tests.Campaign.CampaignAccessWorld;

namespace DndMcpAICsharpFun.Tests.Maps;

[Collection("postgres")]
public sealed class MapEndpointsTests(PostgresFixture pg) : IAsyncLifetime
{
    private const string UserHeader = "X-Test-User";
    private static readonly byte[] Full = [1, 2, 3];
    private static readonly byte[] Thumb = [4, 5];

    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    private readonly FakeMapImageStore _store = new();
    private WebApplication? _app;

    public async ValueTask InitializeAsync() => await MapWorld.ResetAsync(pg);

    public async ValueTask DisposeAsync()
    {
        if (_app is not null) await _app.DisposeAsync();
    }

    private sealed class TestAuth(IOptionsMonitor<AuthenticationSchemeOptions> o, ILoggerFactory l, UrlEncoder e)
        : AuthenticationHandler<AuthenticationSchemeOptions>(o, l, e)
    {
        protected override Task<AuthenticateResult> HandleAuthenticateAsync()
        {
            if (!Request.Headers.TryGetValue(UserHeader, out var user)) return Task.FromResult(AuthenticateResult.NoResult());
            var id = new ClaimsIdentity([new Claim(ClaimTypes.NameIdentifier, user.ToString())], "Test");
            return Task.FromResult(AuthenticateResult.Success(new AuthenticationTicket(new ClaimsPrincipal(id), "Test")));
        }
    }

    private async Task<HttpClient> ClientAsync(long? user, int? limit = null)
    {
        var builder = WebApplication.CreateBuilder();
        builder.WebHost.UseTestServer();
        if (limit is { } perMinute)
            builder.Configuration.AddInMemoryCollection(
                new Dictionary<string, string?> { ["RateLimit:MapImagesPerMinute"] = $"{perMinute}" });
        builder.Services.AddDndRateLimiting(builder.Configuration);
        builder.Services.AddAuthentication("Test").AddScheme<AuthenticationSchemeOptions, TestAuth>("Test", _ => { });
        builder.Services.AddAuthorization();
        builder.Services.AddSingleton(pg.Session);
        builder.Services.AddSingleton(Substitute.For<IMcpCaller>());
        builder.Services.AddSingleton<IMapImageStore>(_store);
        builder.Services.AddSingleton(new MapRepository(new TestDb(pg), TimeProvider.System));
        builder.Services.AddSingleton(new MapLibraryRepository(new TestDb(pg), TimeProvider.System));
        _app = builder.Build();
        _app.UseAuthentication();
        _app.UseRateLimiter();
        _app.UseAuthorization();
        _app.UseMiddleware<DbSessionMiddleware>();
        _app.MapMapImageEndpoints();
        await _app.StartAsync(Ct);
        var client = _app.GetTestClient();
        if (user is { } id) client.DefaultRequestHeaders.Add(UserHeader, $"{id}");
        return client;
    }

    /// <summary>A map of the Owner's, linked to a fresh campaign, whose pictures are in the store.</summary>
    private async Task<(long Campaign, long Map)> MapAsync(bool shown = false, bool isPublic = false)
    {
        var c = await SeedCampaignAsync(pg, isPublic, archived: false);
        var map = (await MapWorld.SeedAsync(pg, c, shown: shown)).Single();
        _store.Put(new MapImageRef(OwnerId, map.ImageKey), DateTimeOffset.UtcNow, Full, Thumb);
        return (c, map.MapId);
    }

    private static HttpRequestMessage With(string url, string etag)
    {
        var request = new HttpRequestMessage(HttpMethod.Get, url);
        request.Headers.TryAddWithoutValidation("If-None-Match", etag);
        return request;
    }

    [Fact]
    public void The_address_names_the_size()
    {
        MapEndpoints.ImageUrl(3, 7, MapImageSize.Full).Should().Be("/campaigns/3/maps/7/image?size=full");
        MapEndpoints.ImageUrl(3, 7, MapImageSize.Thumb).Should().Be("/campaigns/3/maps/7/image?size=thumb");
    }

    [Theory]
    [InlineData("", false)]
    [InlineData("?size=full", false)]
    [InlineData("?size=thumb", true)]
    public async Task The_picture_is_served_to_be_asked_for_again(string query, bool thumb)
    {
        var (c, m) = await MapAsync();
        var client = await ClientAsync(OwnerId);

        var response = await client.GetAsync($"/campaigns/{c}/maps/{m}/image{query}", Ct);

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        response.Content.Headers.ContentType!.MediaType.Should().Be("image/webp");
        response.Headers.GetValues("X-Content-Type-Options").Should().Equal("nosniff");
        response.Headers.CacheControl!.Private.Should().BeTrue();
        response.Headers.CacheControl.NoCache.Should().BeTrue();
        response.Headers.CacheControl.MaxAge.Should().BeNull();
        response.Headers.ETag.Should().NotBeNull();
        (await response.Content.ReadAsByteArrayAsync(Ct)).Should().Equal(thumb ? Thumb : Full);
    }

    [Fact]
    public async Task The_same_tag_back_costs_no_picture()
    {
        var (c, m) = await MapAsync();
        var client = await ClientAsync(OwnerId);
        var url = MapEndpoints.ImageUrl(c, m, MapImageSize.Full);
        var tag = (await client.GetAsync(url, Ct)).Headers.ETag!.Tag;
        var thumbTag = (await client.GetAsync(MapEndpoints.ImageUrl(c, m, MapImageSize.Thumb), Ct)).Headers.ETag!.Tag;
        var opened = _store.Calls.Count;

        var again = await client.SendAsync(With(url, tag), Ct);

        again.StatusCode.Should().Be(HttpStatusCode.NotModified);
        again.Headers.ETag!.Tag.Should().Be(tag);
        again.Headers.CacheControl!.NoCache.Should().BeTrue();
        _store.Calls.Count.Should().Be(opened);
        thumbTag.Should().NotBe(tag);
        (await client.SendAsync(With(url, thumbTag), Ct)).StatusCode.Should().Be(HttpStatusCode.OK);
    }

    [Theory]
    [InlineData(PlayerId)]
    [InlineData(ViewerId)]
    [InlineData(StrangerId)]
    public async Task A_hidden_map_is_not_found_with_or_without_its_tag(long who)
    {
        var (c, m) = await MapAsync(isPublic: true);
        var url = MapEndpoints.ImageUrl(c, m, MapImageSize.Full);
        var owner = await ClientAsync(OwnerId);
        var tag = (await owner.GetAsync(url, Ct)).Headers.ETag!.Tag;
        var opened = _store.Calls.Count;
        owner.DefaultRequestHeaders.Remove(UserHeader);
        owner.DefaultRequestHeaders.Add(UserHeader, $"{who}");

        var plain = await owner.GetAsync(url, Ct);
        var tagged = await owner.SendAsync(With(url, tag), Ct);

        plain.StatusCode.Should().Be(HttpStatusCode.NotFound);
        tagged.StatusCode.Should().Be(HttpStatusCode.NotFound);
        plain.Headers.ETag.Should().BeNull();
        _store.Calls.Count.Should().Be(opened);
    }

    [Fact]
    public async Task A_shown_map_reaches_a_player()
    {
        var (c, m) = await MapAsync(shown: true);
        var client = await ClientAsync(PlayerId);

        (await client.GetAsync(MapEndpoints.ImageUrl(c, m, MapImageSize.Full), Ct)).StatusCode.Should().Be(HttpStatusCode.OK);
    }

    [Fact]
    public async Task A_map_of_another_campaign_a_missing_one_and_an_unknown_size_are_not_found()
    {
        var (c, m) = await MapAsync();
        var (other, _) = await MapAsync();
        var client = await ClientAsync(OwnerId);

        foreach (var url in new[]
                 {
                     $"/campaigns/{other}/maps/{m}/image",
                     $"/campaigns/{c}/maps/{m + 100}/image",
                     $"/campaigns/{c}/maps/{m}/image?size=huge",
                     $"/campaigns/{c}/maps/{m}/image?size=",
                 })
            (await client.GetAsync(url, Ct)).StatusCode.Should().Be(HttpStatusCode.NotFound, url);
        _store.Calls.Should().BeEmpty();
    }

    [Fact]
    public async Task A_map_without_its_picture_is_not_found()
    {
        var (c, m) = await MapAsync();
        _store.Stored.Clear();
        var client = await ClientAsync(OwnerId);

        var response = await client.GetAsync(MapEndpoints.ImageUrl(c, m, MapImageSize.Full), Ct);

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
        response.Headers.ETag.Should().BeNull();
    }

    [Fact]
    public async Task A_store_that_is_down_answers_503()
    {
        var (c, m) = await MapAsync();
        _store.FailOpen = true;
        var client = await ClientAsync(OwnerId);

        var response = await client.GetAsync(MapEndpoints.ImageUrl(c, m, MapImageSize.Full), Ct);

        response.StatusCode.Should().Be(HttpStatusCode.ServiceUnavailable);
        response.Headers.ETag.Should().BeNull();
    }

    [Fact]
    public async Task Signed_out_gets_no_picture()
    {
        var (c, m) = await MapAsync(shown: true, isPublic: true);
        var client = await ClientAsync(user: null);

        var response = await client.GetAsync(MapEndpoints.ImageUrl(c, m, MapImageSize.Full), Ct);

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        _store.Calls.Should().BeEmpty();
    }

    [Fact]
    public void The_library_address_names_the_size() =>
        MapEndpoints.LibraryImageUrl(7, MapImageSize.Thumb).Should().Be("/maps/7/image?size=thumb");

    [Fact]
    public async Task The_owner_reads_their_library_picture_with_the_same_headers()
    {
        var (_, m) = await MapAsync();
        var client = await ClientAsync(OwnerId);
        var url = MapEndpoints.LibraryImageUrl(m, MapImageSize.Thumb);

        var response = await client.GetAsync(url, Ct);

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        response.Content.Headers.ContentType!.MediaType.Should().Be("image/webp");
        response.Headers.GetValues("X-Content-Type-Options").Should().Equal("nosniff");
        response.Headers.CacheControl!.Private.Should().BeTrue();
        response.Headers.CacheControl.NoCache.Should().BeTrue();
        (await response.Content.ReadAsByteArrayAsync(Ct)).Should().Equal(Thumb);
        var again = await client.SendAsync(With(url, response.Headers.ETag!.Tag), Ct);
        again.StatusCode.Should().Be(HttpStatusCode.NotModified);
    }

    [Theory]
    [InlineData(CoDmId)]
    [InlineData(PlayerId)]
    [InlineData(StrangerId)]
    [InlineData(AdminId)]
    public async Task A_library_picture_is_not_found_for_anyone_else_also_when_the_map_is_shown_to_them(long who)
    {
        var (_, m) = await MapAsync(shown: true);
        var client = await ClientAsync(who);

        var other = await client.GetAsync(MapEndpoints.LibraryImageUrl(m, MapImageSize.Full), Ct);
        var missing = await client.GetAsync(MapEndpoints.LibraryImageUrl(m + 100, MapImageSize.Full), Ct);

        other.StatusCode.Should().Be(HttpStatusCode.NotFound);
        other.Headers.ETag.Should().BeNull();
        missing.StatusCode.Should().Be(HttpStatusCode.NotFound);
        _store.Calls.Should().BeEmpty();
    }

    [Fact]
    public async Task A_map_visible_in_another_campaign_gives_no_picture_where_it_is_hidden()
    {
        var (c, m) = await MapAsync();
        var other = await SeedCampaignAsync(pg, isPublic: true, archived: false);
        await MapWorld.LinkAsync(pg, other, m, shown: true);
        var client = await ClientAsync(PlayerId);

        (await client.GetAsync(MapEndpoints.ImageUrl(c, m, MapImageSize.Full), Ct))
            .StatusCode.Should().Be(HttpStatusCode.NotFound);
        _store.Calls.Should().BeEmpty();
    }

    [Fact]
    public async Task A_deleted_map_is_not_found_in_the_campaign_it_was_on_the_table_of()
    {
        var (c, m) = await MapAsync(shown: true);
        var client = await ClientAsync(PlayerId);
        await using (var db = pg.NewContext())
            await db.LibraryMaps.Where(x => x.Id == m).ExecuteDeleteAsync(Ct);

        (await client.GetAsync(MapEndpoints.ImageUrl(c, m, MapImageSize.Full), Ct))
            .StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task Signed_out_gets_no_library_picture()
    {
        var (_, m) = await MapAsync();
        var client = await ClientAsync(user: null);

        (await client.GetAsync(MapEndpoints.LibraryImageUrl(m, MapImageSize.Full), Ct))
            .StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        _store.Calls.Should().BeEmpty();
    }

    [Fact]
    public async Task Library_pictures_share_the_limit()
    {
        var (_, m) = await MapAsync();
        var client = await ClientAsync(OwnerId, limit: 2);
        var url = MapEndpoints.LibraryImageUrl(m, MapImageSize.Thumb);

        for (var i = 0; i < 2; i++)
            (await client.GetAsync(url, Ct)).StatusCode.Should().Be(HttpStatusCode.OK);
        (await client.GetAsync(url, Ct)).StatusCode.Should().Be(HttpStatusCode.TooManyRequests);
    }

    [Fact]
    public async Task Map_pictures_have_their_own_limit()
    {
        var (c, m) = await MapAsync();
        var client = await ClientAsync(OwnerId, limit: 2);
        var url = MapEndpoints.ImageUrl(c, m, MapImageSize.Thumb);

        for (var i = 0; i < 2; i++)
            (await client.GetAsync(url, Ct)).StatusCode.Should().Be(HttpStatusCode.OK);
        (await client.GetAsync(url, Ct)).StatusCode.Should().Be(HttpStatusCode.TooManyRequests);
    }
}
