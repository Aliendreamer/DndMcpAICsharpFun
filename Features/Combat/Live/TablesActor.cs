using Akka.Actor;
using Akka.Hosting;

using DndMcpAICsharpFun.Features.Campaigns;
using DndMcpAICsharpFun.Features.Dice;
using DndMcpAICsharpFun.Features.Live;
using DndMcpAICsharpFun.Infrastructure.Persistence.DbSession;
using DndMcpAICsharpFun.Infrastructure.Postgres;

using Microsoft.Extensions.Options;

namespace DndMcpAICsharpFun.Features.Combat.Live;

/// <summary>What the actors need from the host. Resolved on first use, so a host that never runs a fight needs none of it.</summary>
public sealed record FightServices(
    CombatRepository Combats, IServiceScopeFactory Scopes, DbSessionContext Session, ILiveAnnouncer Live,
    ILoggerFactory Loggers, FightTimings Timings, string JournalConnection, TimeProvider Clock,
    CampaignLogRepository Logs, DiceRoller Dice)
{
    public static FightServices From(IServiceProvider sp) => new(
        sp.GetRequiredService<CombatRepository>(),
        sp.GetRequiredService<IServiceScopeFactory>(),
        sp.GetRequiredService<DbSessionContext>(),
        sp.GetRequiredService<ILiveAnnouncer>(),
        sp.GetRequiredService<ILoggerFactory>(),
        sp.GetService<FightTimings>() ?? FightTimings.Default,
        sp.GetRequiredService<IOptions<PostgresOptions>>().Value.AppConnectionString(),
        sp.GetRequiredService<TimeProvider>(),
        sp.GetRequiredService<CampaignLogRepository>(),
        // DiceRoller is registered per scope, but it only holds the random source, which is shared and thread-safe.
        new DiceRoller(sp.GetRequiredService<IRandomSource>()));
}

/// <summary>The health check's question. Answers <see cref="TablesAlive"/>.</summary>
public sealed record AreTablesAlive;

public sealed record TablesAlive;

/// <summary>The one door to the fights: routes each message to the table actor of its campaign, starting it when needed.</summary>
public sealed class TablesActor : ReceiveActor
{
    private readonly Dictionary<long, IActorRef> _tables = [];

    // A table that is stopping, with what arrived for its campaign meanwhile. A new table (and so a new fight actor) starts
    // only after the old one has Terminated, so a fight never has two live actors; the held messages are then delivered.
    private readonly Dictionary<long, (IActorRef Table, List<(ITableMessage Message, IActorRef Sender)> Held)> _retiring = [];

    private readonly IServiceProvider _sp;
    private FightServices? _services;
    private int _generation;

    public TablesActor(IServiceProvider sp)
    {
        _sp = sp;

        Receive<AreTablesAlive>(_ => Sender.Tell(new TablesAlive()));

        Receive<ITableMessage>(message =>
        {
            if (_retiring.TryGetValue(message.CampaignId, out var retiring))
            {
                if (message is not CampaignRowsChanged) retiring.Held.Add((message, Sender));
                return;
            }
            if (!_tables.TryGetValue(message.CampaignId, out var table))
            {
                // Nothing has been asked about this campaign's table yet: a change of its rows is no reason to start one.
                if (message is CampaignRowsChanged) return;
                table = StartTable(message.CampaignId);
            }
            table.Forward(message);
        });

        // An idle table leaves the map first; the old one stops on Retire and is replaced once it is gone.
        Receive<TableIdle>(idle =>
        {
            if (_tables.TryGetValue(idle.CampaignId, out var table) && table.Equals(Sender))
            {
                _tables.Remove(idle.CampaignId);
                _retiring[idle.CampaignId] = (table, []);
                table.Tell(new TableRetire());
            }
        });

        Receive<Terminated>(terminated =>
        {
            var gone = terminated.ActorRef;
            foreach (var (campaignId, entry) in _retiring.ToArray())
            {
                if (!entry.Table.Equals(gone)) continue;
                _retiring.Remove(campaignId);
                if (entry.Held.Count == 0) return;
                var table = StartTable(campaignId);
                foreach (var (message, sender) in entry.Held) table.Tell(message, sender);
                return;
            }
            foreach (var (campaignId, table) in _tables.ToArray())
                if (table.Equals(gone)) _tables.Remove(campaignId);
        });
    }

    private IActorRef StartTable(long campaignId)
    {
        _services ??= FightServices.From(_sp);
        var services = _services;
        var table = Context.ActorOf(Props.Create(() => new TableActor(campaignId, services)), $"table-{campaignId}-{_generation++}");
        Context.Watch(table);
        _tables[campaignId] = table;
        return table;
    }
}

/// <summary>Sends "the rows changed" to the table actors. A campaign without a table actor is left alone.</summary>
public sealed class TableNotifier(ActorRegistry registry) : ITableNotifier
{
    public void CampaignRowsChanged(long campaignId)
    {
        if (registry.TryGet<TablesActor>(out var tables)) tables.Tell(new CampaignRowsChanged(campaignId));
    }
}