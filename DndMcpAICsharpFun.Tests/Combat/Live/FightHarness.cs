using System.Collections.Concurrent;
using System.Data.Common;

using Akka.Actor;
using Akka.Hosting;

using AwesomeAssertions;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Extensions;
using DndMcpAICsharpFun.Features.Auth;
using DndMcpAICsharpFun.Features.Campaigns;
using DndMcpAICsharpFun.Features.Campaigns.Access;
using DndMcpAICsharpFun.Features.Campaigns.Sessions;
using DndMcpAICsharpFun.Features.Combat;
using DndMcpAICsharpFun.Features.Combat.Live;
using DndMcpAICsharpFun.Features.Dice;
using DndMcpAICsharpFun.Features.LevelUp;
using DndMcpAICsharpFun.Features.Live;
using DndMcpAICsharpFun.Features.Resolution;
using DndMcpAICsharpFun.Infrastructure.Persistence;
using DndMcpAICsharpFun.Infrastructure.Persistence.DbSession;
using DndMcpAICsharpFun.Tests.Campaign;
using DndMcpAICsharpFun.Tests.Persistence;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;

using Npgsql;

namespace DndMcpAICsharpFun.Tests.Combat.Live;

/// <summary>Counts every database command and, on request, refuses the writes to the fight tables.</summary>
public sealed class CommandProbe : DbCommandInterceptor
{
    private int _count;
    private int _refused;

    public int Count => Volatile.Read(ref _count);

    public int Refused => Volatile.Read(ref _refused);

    public volatile bool RefuseFightWrites;

    /// <summary>Refuses (throws for) every command whose text matches; null lets all through.</summary>
    public volatile Func<string, bool>? RefuseWhen;

    /// <summary>What a refused command throws; an <see cref="InvalidOperationException"/> without one.</summary>
    public volatile Exception? RefusedWith;

    /// <summary>A command that matches waits <see cref="SlowTime"/> after signalling <see cref="Entered"/> (then the filter is off).</summary>
    public volatile Func<string, bool>? SlowWhen;

    public TimeSpan SlowTime { get; set; } = TimeSpan.FromMilliseconds(800);

    public TaskCompletionSource Entered { get; private set; } = new(TaskCreationOptions.RunContinuationsAsynchronously);

    /// <summary>Slows the next command that matches; <see cref="Entered"/> completes when it starts waiting.</summary>
    public void SlowNext(Func<string, bool> when)
    {
        Entered = new(TaskCreationOptions.RunContinuationsAsynchronously);
        SlowWhen = when;
    }

    private async ValueTask SeenAsync(DbCommand command)
    {
        Seen(command);
        var text = command.CommandText.TrimStart();
        if (SlowWhen is { } slow && slow(text))
        {
            SlowWhen = null;
            Entered.TrySetResult();
            await Task.Delay(SlowTime);
        }
    }

    private void Seen(DbCommand command)
    {
        Interlocked.Increment(ref _count);
        var text = command.CommandText.TrimStart();
        var write = text.StartsWith("UPDATE", StringComparison.OrdinalIgnoreCase)
                    || text.StartsWith("DELETE", StringComparison.OrdinalIgnoreCase);
        if ((RefuseFightWrites && write && (text.Contains("\"Combatants\"") || text.Contains("\"Combats\"")))
            || RefuseWhen?.Invoke(text) == true)
        {
            Interlocked.Increment(ref _refused);
            throw RefusedWith ?? new InvalidOperationException("The database refused the command.");
        }
    }

    public override InterceptionResult<int> NonQueryExecuting(DbCommand command, CommandEventData eventData, InterceptionResult<int> result)
    {
        Seen(command);
        return result;
    }

    public override async ValueTask<InterceptionResult<int>> NonQueryExecutingAsync(
        DbCommand command, CommandEventData eventData, InterceptionResult<int> result, CancellationToken cancellationToken = default)
    {
        await SeenAsync(command);
        return result;
    }

    public override InterceptionResult<DbDataReader> ReaderExecuting(DbCommand command, CommandEventData eventData, InterceptionResult<DbDataReader> result)
    {
        Seen(command);
        return result;
    }

    public override async ValueTask<InterceptionResult<DbDataReader>> ReaderExecutingAsync(
        DbCommand command, CommandEventData eventData, InterceptionResult<DbDataReader> result, CancellationToken cancellationToken = default)
    {
        await SeenAsync(command);
        return result;
    }

    public override InterceptionResult<object> ScalarExecuting(DbCommand command, CommandEventData eventData, InterceptionResult<object> result)
    {
        Seen(command);
        return result;
    }

    public override ValueTask<InterceptionResult<object>> ScalarExecutingAsync(
        DbCommand command, CommandEventData eventData, InterceptionResult<object> result, CancellationToken cancellationToken = default)
    {
        Seen(command);
        return new(result);
    }
}

/// <summary>A runtime-login context factory whose commands the probe sees.</summary>
public sealed class ProbeDb(PostgresFixture pg, CommandProbe probe) : IDbContextFactory<AppDbContext>
{
    private readonly Lazy<DbContextOptions<AppDbContext>> _options = new(() =>
        new DbContextOptionsBuilder<AppDbContext>()
            .UseNpgsql(pg.AppConnectionString, o => o.EnableRetryOnFailure())
            .AddInterceptors(
                new DbSessionInterceptor(pg.Session), new LookOnlyCommandInterceptor(), new LookOnlyInterceptor(), probe).Options);

    public AppDbContext CreateDbContext() => new(_options.Value);
}

/// <summary>Remembers the announcements; <see cref="AtAnnounce"/> is read at the moment of each one.</summary>
public sealed class RecordingAnnouncer : ILiveAnnouncer
{
    private readonly ConcurrentQueue<(long CampaignId, CampaignPart Part, long Seen)> _items = new();

    public Func<long>? AtAnnounce { get; set; }

    /// <summary>Called on the announcing thread: start work, never wait inside it.</summary>
    public Action<CampaignPart>? OnAnnounce { get; set; }

    public IReadOnlyList<(long CampaignId, CampaignPart Part, long Seen)> Items => _items.ToArray();

    public void Clear() => _items.Clear();

    public void CampaignChanged(long campaignId, CampaignPart part, long? itemId = null)
    {
        _items.Enqueue((campaignId, part, AtAnnounce?.Invoke() ?? 0));
        OnAnnounce?.Invoke(part);
    }

    public void CampaignChangedFor(long userId, long campaignId, CampaignPart part) => CampaignChanged(campaignId, part);

    public void InvitesChanged(long userId)
    {
    }
}

public sealed class CapturingLogs : ILoggerProvider
{
    private readonly ConcurrentQueue<(LogLevel Level, string Message)> _items = new();

    public IReadOnlyList<(LogLevel Level, string Message)> Items => _items.ToArray();

    public ILogger CreateLogger(string categoryName) => new Sink(_items);

    public void Dispose()
    {
    }

    private sealed class Sink(ConcurrentQueue<(LogLevel, string)> items) : ILogger
    {
        public IDisposable? BeginScope<TState>(TState state) where TState : notnull => null;

        public bool IsEnabled(LogLevel logLevel) => true;

        public void Log<TState>(LogLevel logLevel, EventId eventId, TState state, Exception? exception, Func<TState, Exception?, string> formatter) =>
            items.Enqueue((logLevel, formatter(state, exception)));
    }
}

public static class Wait
{
    /// <summary>Polls a condition until it holds; fails with <paramref name="what"/> when the timeout passes.</summary>
    public static async Task UntilAsync(Func<Task<bool>> condition, string what, TimeSpan? timeout = null)
    {
        var limit = timeout ?? TimeSpan.FromSeconds(20);
        using var cts = CancellationTokenSource.CreateLinkedTokenSource(TestContext.Current.CancellationToken);
        cts.CancelAfter(limit);
        try
        {
            while (!await condition()) await Task.Delay(25, cts.Token);
        }
        catch (OperationCanceledException) when (!TestContext.Current.CancellationToken.IsCancellationRequested)
        {
            throw new TimeoutException($"Timed out after {limit.TotalSeconds:0.#}s waiting for: {what}");
        }
    }
}

/// <summary>A real host with the actors on the Postgres fixture; the clock is the system's, the timings can be shortened.</summary>
public sealed class FightHarness : IAsyncDisposable
{
    public static readonly FightCaller Dm = new(CampaignAccessWorld.OwnerId, CampaignRole.Owner);
    public static readonly FightCaller CoDm = new(CampaignAccessWorld.CoDmId, CampaignRole.CoDm);
    public static readonly FightCaller Player = new(CampaignAccessWorld.PlayerId, CampaignRole.Player);

    private readonly IHost _host;
    private readonly PostgresFixture _pg;

    public CommandProbe Probe { get; } = new();

    public RecordingAnnouncer Announcer { get; } = new();

    public CapturingLogs Logs { get; } = new();

    public long CampaignId { get; }

    public static FightTimings Quick { get; } = new(
        TimeSpan.FromMilliseconds(100), TimeSpan.FromMilliseconds(300), TimeSpan.FromMinutes(30), TimeSpan.FromSeconds(10));

    public static async Task<FightHarness> StartAsync(
        PostgresFixture pg, long campaignId, FightTimings? timings = null, Action<CommandProbe>? configure = null,
        TimeProvider? clock = null, IRandomSource? random = null, IClassDataSource? classData = null,
        WeaponLookup? weapons = null, HeroAuraRepository? auras = null, IItemWeightSource? weights = null,
        DndMcpAICsharpFun.Features.Resolution.IBastionBonusSource? bonuses = null)
    {
        var harness = new FightHarness(
            pg, campaignId, timings ?? FightTimings.Default, clock ?? TimeProvider.System, random, classData, weapons, auras, weights, bonuses);
        configure?.Invoke(harness.Probe);
        await harness._host.StartAsync(TestContext.Current.CancellationToken);
        return harness;
    }

    private FightHarness(
        PostgresFixture pg, long campaignId, FightTimings timings, TimeProvider clock, IRandomSource? random, IClassDataSource? classData,
        WeaponLookup? weapons, HeroAuraRepository? auras, IItemWeightSource? weights,
        DndMcpAICsharpFun.Features.Resolution.IBastionBonusSource? bonuses)
    {
        _pg = pg;
        CampaignId = campaignId;
        var builder = Host.CreateApplicationBuilder();
        builder.Logging.ClearProviders();
        builder.Logging.SetMinimumLevel(LogLevel.Trace); // a test that says nothing is logged means at any level
        builder.Logging.AddProvider(Logs);
        var services = builder.Services;
        services.AddSingleton(Options.Create(pg.OptionsFor(PostgresFixture.AppRole, PostgresFixture.AppRole)));
        services.AddSingleton(pg.Session);
        services.AddSingleton(timings);
        services.AddSingleton(clock);
        services.AddSingleton<ILiveAnnouncer>(Announcer);
        services.AddSingleton<IDbContextFactory<AppDbContext>>(new ProbeDb(pg, Probe));
        services.AddSingleton(sp => new CampaignAccess(
            sp.GetRequiredService<IDbContextFactory<AppDbContext>>(), pg.Session, NullLogger<CampaignAccess>.Instance));
        services.AddSingleton(sp => new CombatRepository(
            sp.GetRequiredService<IDbContextFactory<AppDbContext>>(), TimeProvider.System,
            sp.GetRequiredService<CampaignAccess>(), Announcer, pg.Session));
        services.AddSingleton(sp => new HeroRepository(
            sp.GetRequiredService<IDbContextFactory<AppDbContext>>(), TimeProvider.System, sp.GetRequiredService<CampaignAccess>()));
        services.AddSingleton(sp => new CampaignLogRepository(
            sp.GetRequiredService<IDbContextFactory<AppDbContext>>(), TimeProvider.System, sp.GetRequiredService<CampaignAccess>(),
            null, pg.Session));
        services.AddSingleton(sp => new UserRepository(sp.GetRequiredService<IDbContextFactory<AppDbContext>>(), TimeProvider.System));
        services.AddSingleton(random ?? new CryptoRandomSource());
        if (classData is not null) services.AddSingleton(classData);
        if (weapons is not null) services.AddSingleton(weapons);
        if (weights is not null) services.AddSingleton(weights);
        if (bonuses is not null) services.AddSingleton(bonuses);
        services.AddSingleton(auras ?? new HeroAuraRepository(new ProbeDb(pg, Probe), Announcer));
        services.AddScoped<DiceRoller>();
        services.AddSingleton(sp => new AttendanceRepository(
            sp.GetRequiredService<IDbContextFactory<AppDbContext>>(), Announcer, sp.GetRequiredService<IFightLateHeroes>()));
        services.AddSingleton(sp => new SessionRepository(
            sp.GetRequiredService<IDbContextFactory<AppDbContext>>(), TimeProvider.System,
            sp.GetRequiredService<CampaignAccess>(), Announcer, sp.GetRequiredService<IFightLateHeroes>()));
        services.AddScoped<CombatService>();
        services.AddDndAkka();
        _host = builder.Build();
    }

    public FightService Service => _host.Services.GetRequiredService<FightService>();

    public RollService Rolls => _host.Services.GetRequiredService<RollService>();

    public IFightHeroMax HeroMax => _host.Services.GetRequiredService<IFightHeroMax>();

    public AttendanceRepository Attendance => _host.Services.GetRequiredService<AttendanceRepository>();

    public SessionRepository Sessions => _host.Services.GetRequiredService<SessionRepository>();

    /// <summary>Runs the code as the given signed-in user, the way a page call does.</summary>
    public IDisposable AsUser(long userId, bool isAdmin = false) => _pg.Session.RunAsUser(userId, isAdmin);

    public IRequiredActor<TablesActor> Tables => _host.Services.GetRequiredService<IRequiredActor<TablesActor>>();

    private async Task<IActorRef> TablesAsync() => await Tables.GetAsync(TestContext.Current.CancellationToken);

    public async Task<T> AskAsync<T>(object message, TimeSpan? timeout = null) =>
        await (await TablesAsync()).Ask<T>(message, timeout ?? TimeSpan.FromSeconds(15), TestContext.Current.CancellationToken);

    public async Task TellAsync(object message) => (await TablesAsync()).Tell(message);

    public Task<FightReply> StartFightAsync(string name = "Ambush", FightCaller? caller = null) =>
        AskAsync<FightReply>(new StartFight(CampaignId, caller ?? Dm, name, DndVersion.Edition2014));

    public Task<FightReply> GetAsync() => AskAsync<FightReply>(new GetFight(CampaignId));

    public Task<FightReply> DoAsync(FightCaller caller, FightCommand command) =>
        AskAsync<FightReply>(new ChangeFight(CampaignId, caller, command));

    /// <summary>The fight as it is now; fails the test when none runs.</summary>
    public async Task<FightState> FightAsync()
    {
        var reply = await GetAsync();
        reply.Refusal.Should().Be(FightRefusal.None);
        return reply.State!;
    }

    public Task<FightReply> AddFighterAsync(string name, int maxHp, bool isPlayer = false, string? playerName = null, bool hidden = false) =>
        AskAsync<FightReply>(new AddFighter(CampaignId, Dm, name, maxHp, isPlayer, playerName, hidden));

    /// <summary>Stops the host the way a restart does; the journal and the tables stay.</summary>
    public async Task StopAsync()
    {
        await _host.StopAsync(TestContext.Current.CancellationToken);
        _host.Dispose();
    }

    /// <summary>Stops every actor at once, whatever they are doing; the host itself stays.</summary>
    public Task StopActorsAsync() => _host.Services.GetRequiredService<ActorSystem>().Terminate();

    public async ValueTask DisposeAsync()
    {
        try
        {
            await _host.StopAsync(CancellationToken.None);
        }
        catch (ObjectDisposedException)
        {
        }
        _host.Dispose();
    }

    // ---- what the tests look at, as the owner login (no row-level security) ----

    public async Task<List<Combatant>> RowsAsync(long combatId)
    {
        await using var db = _pg.NewContext();
        return await db.Combatants.AsNoTracking().Where(c => c.CombatId == combatId).OrderBy(c => c.Id)
            .ToListAsync(TestContext.Current.CancellationToken);
    }

    public async Task<global::DndMcpAICsharpFun.Features.Combat.Combat?> CombatRowAsync(long combatId)
    {
        await using var db = _pg.NewContext();
        return await db.Combats.AsNoTracking().FirstOrDefaultAsync(c => c.Id == combatId, TestContext.Current.CancellationToken);
    }

    /// <summary>A number from the journal or snapshot tables, read on the owner login.</summary>
    public async Task<long> CountAsync(string table, string persistenceId)
    {
        await using var conn = new NpgsqlConnection(_pg.OwnerConnectionString);
        await conn.OpenAsync(TestContext.Current.CancellationToken);
        await using var cmd = new NpgsqlCommand($"SELECT count(*) FROM akka.{table} WHERE persistence_id = @id", conn);
        cmd.Parameters.AddWithValue("id", persistenceId);
        return (long)(await cmd.ExecuteScalarAsync(TestContext.Current.CancellationToken))!;
    }

    /// <summary>The same count with a plain synchronous call, for a callback that cannot await.</summary>
    public long CountNow(string table, string persistenceId)
    {
        using var conn = new NpgsqlConnection(_pg.OwnerConnectionString);
        conn.Open();
        using var cmd = new NpgsqlCommand($"SELECT count(*) FROM akka.{table} WHERE persistence_id = @id", conn);
        cmd.Parameters.AddWithValue("id", persistenceId);
        return (long)cmd.ExecuteScalar()!;
    }

    /// <summary>One number from any query, with a plain synchronous call, for a callback that cannot await.</summary>
    public long ScalarNow(string sql)
    {
        using var conn = new NpgsqlConnection(_pg.OwnerConnectionString);
        conn.Open();
        using var cmd = new NpgsqlCommand(sql, conn);
        return Convert.ToInt64(cmd.ExecuteScalar());
    }

    public async Task ExecuteAsync(string sql)
    {
        await using var conn = new NpgsqlConnection(_pg.OwnerConnectionString);
        await conn.OpenAsync(TestContext.Current.CancellationToken);
        await using var cmd = new NpgsqlCommand(sql, conn);
        await cmd.ExecuteNonQueryAsync(TestContext.Current.CancellationToken);
    }

    public async Task<long> ExecuteScalarAsync(string sql)
    {
        await using var conn = new NpgsqlConnection(_pg.OwnerConnectionString);
        await conn.OpenAsync(TestContext.Current.CancellationToken);
        await using var cmd = new NpgsqlCommand(sql, conn);
        return Convert.ToInt64(await cmd.ExecuteScalarAsync(TestContext.Current.CancellationToken));
    }

    /// <summary>A hero of the player with a sheet of the given HP, ready to be drafted into a fight.</summary>
    public async Task<long> HeroAsync(string name, int maxHp, int currentHp, long? userId = null, CharacterSheet? sheet = null)
    {
        var owner = userId ?? await _pg.FreePlayerAsync(CampaignId, CampaignAccessWorld.PlayerId);
        await using var db = _pg.NewContext();
        var hero = new Hero(0, CampaignId, name, DateTime.UtcNow) { UserId = owner };
        db.Heroes.Add(hero);
        await db.SaveChangesAsync(TestContext.Current.CancellationToken);
        db.HeroSnapshots.Add(new HeroSnapshot(0, hero.Id, 0, "Created", 1, DateTime.UtcNow,
            sheet ?? new CharacterSheet { MaxHitPoints = maxHp, CurrentHitPoints = currentHp, ArmorClass = 15 }));
        await db.SaveChangesAsync(TestContext.Current.CancellationToken);
        return hero.Id;
    }
}