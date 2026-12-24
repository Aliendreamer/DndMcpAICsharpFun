using System.Security.Claims;
using System.Text.Encodings.Web;
using System.Threading.Channels;

using DndMcpAICsharpFun.Features.Auth;
using DndMcpAICsharpFun.Features.Auth.ViewAs;
using DndMcpAICsharpFun.Features.Campaigns.Access;
using DndMcpAICsharpFun.Features.Combat.Live;
using DndMcpAICsharpFun.Features.Live;
using DndMcpAICsharpFun.Tests.Persistence;
using DndMcpAICsharpFun.Tests.TestDoubles;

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
        {
            identity.AddClaim(new Claim(ClaimTypes.Role, KeycloakSignIn.AdminRole));
            identity.AddClaim(new Claim(KeycloakSignIn.SubjectMarkerClaim, $"sub-{id}"));
        }
        // A look-only view: the user above is the viewed one, this header names the admin.
        if (Request.Headers.TryGetValue("X-Test-View-By", out var admin))
        {
            identity.AddClaim(new Claim(ViewingPrincipal.ViewBy, admin.ToString()));
            identity.AddClaim(new Claim(ViewingPrincipal.ViewId, Request.Headers["X-Test-View-Id"].ToString()));
            identity.AddClaim(new Claim(ViewingPrincipal.ViewUntil, Request.Headers["X-Test-View-Until"].ToString()));
        }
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

    /// <summary>The only subject this host's Keycloak has in the admin role.</summary>
    public const string AdminSubject = "sub-view-admin";

    public WorkerClock Time { get; } = new();

    /// <summary>A stopped clock that knows when the worker's sweep waits on it: the worker starts on its own thread,
    /// so a clock moved before that moves nothing.</summary>
    public sealed class WorkerClock : FakeTimeProvider
    {
        private readonly TaskCompletionSource _sweepWaits = new(TaskCreationOptions.RunContinuationsAsynchronously);

        public Task SweepWaits => _sweepWaits.Task;

        public override ITimer CreateTimer(TimerCallback callback, object? state, TimeSpan dueTime, TimeSpan period)
        {
            var timer = base.CreateTimer(callback, state, dueTime, period);
            if (period == LiveWorker.SweepInterval) _sweepWaits.TrySetResult();
            return timer;
        }
    }

    public ILiveAnnouncer Announcer => _host.Services.GetRequiredService<ILiveAnnouncer>();

    public TestServer Server => _host.GetTestServer();

    public ControllableAccessCheck Access { get; private set; } = null!;

    public ControllableStatusCache Status { get; private set; } = null!;

    public LiveConnections Connections => _host.Services.GetRequiredService<LiveConnections>();

    public static async Task<LiveTestHost> StartAsync(PostgresFixture pg, CancellationToken ct)
    {
        var host = new LiveTestHost(pg);
        await host._host.StartAsync(ct);
        await host.Time.SweepWaits.WaitAsync(TimeSpan.FromSeconds(30), ct);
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
                    s.AddAuthorization();
                    s.AddAuthentication(HeaderAuthHandler.SchemeName).AddScheme<AuthenticationSchemeOptions, HeaderAuthHandler>(HeaderAuthHandler.SchemeName, null);
                    s.AddSingleton<TimeProvider>(time);
                    s.AddSingleton(pg.Session);
                    var gate = new CampaignAccess(new TestDb(pg), pg.Session, NullLogger<CampaignAccess>.Instance);
                    Access = new ControllableAccessCheck(new CampaignAccessCheck(gate, pg.Session));
                    Status = new ControllableStatusCache(
                        new UserRepository(new TestDb(pg), TimeProvider.System), new FusionCache(new FusionCacheOptions()));
                    s.AddSingleton<ILiveAccessCheck>(Access);
                    s.AddSingleton<UserStatusCache>(Status);
                    s.AddSingleton(new UserRepository(new TestDb(pg), TimeProvider.System));
                    s.AddSingleton(new ViewAsRepository(new TestDb(pg), pg.Session, time, new FusionCache(new FusionCacheOptions())));
                    // A signed-in admin connection ("sub-{id}") has lost the role here and is closed at the first sweep.
                    s.AddSingleton(TestAdminRole.Members(TestAdminRole.Keycloak(AdminSubject)));
                    s.AddSingleton<ITableNotifier, NoTableNotifier>();
                    s.AddLiveUpdates();
                })
                .Configure(app =>
                {
                    app.UseAuthentication();
                    app.UseLiveHubGuard();
                    app.UseRouting();
                    app.UseAuthorization();
                    app.UseEndpoints(e => e.MapLiveUpdates());
                }))
            .Build();
    }

    /// <summary>A hub client signed in as the user (or not signed in when null), with an optional Origin header.</summary>
    public (HubConnection Connection, Inbox Inbox) Client(long? userId, bool admin = false, string? origin = null, string baseUrl = "http://localhost", ViewInfo? view = null)
    {
        var inbox = new Inbox();
        var connection = new HubConnectionBuilder()
            .WithUrl(new Uri(baseUrl + LiveServiceCollectionExtensions.HubPath), o =>
            {
                o.Transports = HttpTransportType.LongPolling;
                o.HttpMessageHandlerFactory = _ => Server.CreateHandler();
                if (userId is { } id) o.Headers["X-Test-User"] = id.ToString();
                if (admin) o.Headers["X-Test-Admin"] = "1";
                if (view is not null)
                {
                    o.Headers["X-Test-View-By"] = view.AdminId.ToString();
                    o.Headers["X-Test-View-Id"] = view.ViewId.ToString();
                    o.Headers["X-Test-View-Until"] = view.Until.ToString("O");
                }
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

/// <summary>No table actors in the hub tests: the worker's tell goes nowhere.</summary>
public sealed class NoTableNotifier : ITableNotifier
{
    public void CampaignRowsChanged(long campaignId)
    {
    }
}

/// <summary>The real access check, with faults and a hook the tests switch on.</summary>
public sealed class ControllableAccessCheck(ILiveAccessCheck inner) : ILiveAccessCheck
{
    private readonly HashSet<long> _failFor = [];
    private int _hookFired;

    /// <summary>Users whose check throws, as if the database were down.</summary>
    public void FailFor(long userId)
    {
        lock (_failFor) _failFor.Add(userId);
    }

    public void StopFailing()
    {
        lock (_failFor) _failFor.Clear();
    }

    /// <summary>Runs once, right after the first successful check of this user (the join's first check), before it returns.</summary>
    public (long UserId, Func<Task> Hook)? AfterFirstTrue { get; set; }

    public async Task<bool> CanSeeAsync(long userId, bool isAdmin, long campaignId, CancellationToken ct)
    {
        lock (_failFor)
            if (_failFor.Contains(userId)) throw new InvalidOperationException("The database is down.");
        var result = await inner.CanSeeAsync(userId, isAdmin, campaignId, ct);
        if (result && AfterFirstTrue is { } hook && hook.UserId == userId && Interlocked.Exchange(ref _hookFired, 1) == 0)
            await hook.Hook();
        return result;
    }
}

/// <summary>The real status cache, with an override the tests switch on.</summary>
public sealed class ControllableStatusCache(UserRepository users, IFusionCache cache) : UserStatusCache(users, cache)
{
    public Func<long, CancellationToken, Task<bool>>? Override { get; set; }

    public override Task<bool> IsActiveAsync(long userId, CancellationToken ct) =>
        Override is { } o ? o(userId, ct) : base.IsActiveAsync(userId, ct);
}
