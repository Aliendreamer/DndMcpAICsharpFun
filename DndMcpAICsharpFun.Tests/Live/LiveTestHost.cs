using System.Security.Claims;
using System.Text.Encodings.Web;
using System.Threading.Channels;

using DndMcpAICsharpFun.Features.Auth;
using DndMcpAICsharpFun.Features.Campaigns.Access;
using DndMcpAICsharpFun.Features.Live;
using DndMcpAICsharpFun.Tests.Persistence;

using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http.Connections;
using Microsoft.AspNetCore.SignalR.Client;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using Microsoft.Extensions.Time.Testing;

using ZiggyCreatures.Caching.Fusion;

namespace DndMcpAICsharpFun.Tests.Live;

/// <summary>A test sign-in that takes the user id from the X-Test-User header (and the admin role from X-Test-Admin).</summary>
public sealed class HeaderAuthHandler(
    IOptionsMonitor<AuthenticationSchemeOptions> options, ILoggerFactory logger, UrlEncoder encoder)
    : AuthenticationHandler<AuthenticationSchemeOptions>(options, logger, encoder)
{
    public const string SchemeName = "TestHeader";

    protected override Task<AuthenticateResult> HandleAuthenticateAsync()
    {
        if (!Request.Headers.TryGetValue("X-Test-User", out var id))
            return Task.FromResult(AuthenticateResult.NoResult());
        var identity = new ClaimsIdentity(SchemeName);
        identity.AddClaim(new Claim(ClaimTypes.NameIdentifier, id.ToString()));
        if (Request.Headers.ContainsKey("X-Test-Admin"))
            identity.AddClaim(new Claim(ClaimTypes.Role, KeycloakSignIn.AdminRole));
        return Task.FromResult(AuthenticateResult.Success(
            new AuthenticationTicket(new ClaimsPrincipal(identity), SchemeName)));
    }
}

/// <summary>What one client received, in order.</summary>
public sealed class Inbox
{
    private readonly Channel<(long CampaignId, string Part, long? ItemId)> _campaign = Channel.CreateUnbounded<(long, string, long?)>();
    private readonly Channel<bool> _invites = Channel.CreateUnbounded<bool>();

    public void AddCampaign(long id, string part, long? item) => _campaign.Writer.TryWrite((id, part, item));

    public void AddInvites() => _invites.Writer.TryWrite(true);

    public async Task<(long CampaignId, string Part, long? ItemId)> NextAsync(CancellationToken ct)
    {
        using var cts = CancellationTokenSource.CreateLinkedTokenSource(ct);
        cts.CancelAfter(TimeSpan.FromSeconds(10));
        return await _campaign.Reader.ReadAsync(cts.Token);
    }

    public bool TryNext(out (long CampaignId, string Part, long? ItemId) message) => _campaign.Reader.TryRead(out message);

    public bool TryNextInvites() => _invites.Reader.TryRead(out _);
}

/// <summary>A real hub, worker and campaign gate on the Postgres fixture, behind a header sign-in.</summary>
public sealed class LiveTestHost : IAsyncDisposable
{
    private readonly IHost _host;

    public FakeTimeProvider Time { get; } = new();

    public ILiveAnnouncer Announcer => _host.Services.GetRequiredService<ILiveAnnouncer>();

    public TestServer Server => _host.GetTestServer();

    public static async Task<LiveTestHost> StartAsync(PostgresFixture pg, CancellationToken ct)
    {
        var host = new LiveTestHost(pg);
        await host._host.StartAsync(ct);
        return host;
    }

    private LiveTestHost(PostgresFixture pg)
    {
        var time = Time;
        _host = new HostBuilder()
            .ConfigureWebHost(web => web
                .UseTestServer()
                .ConfigureServices(s =>
                {
                    s.AddRouting();
                    s.AddLogging();
                    s.AddAuthentication(HeaderAuthHandler.SchemeName).AddScheme<AuthenticationSchemeOptions, HeaderAuthHandler>(HeaderAuthHandler.SchemeName, null);
                    s.AddSingleton<TimeProvider>(time);
                    s.AddSingleton(pg.Session);
                    s.AddSingleton(new CampaignAccess(new TestDb(pg), pg.Session, NullLogger<CampaignAccess>.Instance));
                    s.AddSingleton(new UserStatusCache(
                        new UserRepository(new TestDb(pg), TimeProvider.System), new FusionCache(new FusionCacheOptions())));
                    s.AddLiveUpdates();
                })
                .Configure(app =>
                {
                    app.UseAuthentication();
                    app.UseLiveHubGuard();
                    app.UseRouting();
                    app.UseEndpoints(e => e.MapLiveUpdates());
                }))
            .Build();
    }

    /// <summary>A hub client signed in as the user (or not signed in when null), with an optional Origin header.</summary>
    public (HubConnection Connection, Inbox Inbox) Client(long? userId, bool admin = false, string? origin = null)
    {
        var inbox = new Inbox();
        var connection = new HubConnectionBuilder()
            .WithUrl(new Uri("http://localhost" + LiveServiceCollectionExtensions.HubPath), o =>
            {
                o.Transports = HttpTransportType.LongPolling;
                o.HttpMessageHandlerFactory = _ => Server.CreateHandler();
                if (userId is { } id) o.Headers["X-Test-User"] = id.ToString();
                if (admin) o.Headers["X-Test-Admin"] = "1";
                if (origin is not null) o.Headers["Origin"] = origin;
            })
            .Build();
        connection.On<long, string, long?>("campaignChanged", inbox.AddCampaign);
        connection.On("invitesChanged", inbox.AddInvites);
        return (connection, inbox);
    }

    public async ValueTask DisposeAsync()
    {
        await _host.StopAsync();
        _host.Dispose();
    }
}
