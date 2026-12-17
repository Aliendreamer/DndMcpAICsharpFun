using Akka.Actor;
using Akka.Hosting;

using DndMcpAICsharpFun.Features.Live;
using DndMcpAICsharpFun.Infrastructure.Persistence.DbSession;
using DndMcpAICsharpFun.Infrastructure.Postgres;

using Microsoft.Extensions.Options;

namespace DndMcpAICsharpFun.Features.Combat.Live;

/// <summary>What the actors need from the host. Resolved on first use, so a host that never runs a fight needs none of it.</summary>
public sealed record FightServices(
    CombatRepository Combats, IServiceScopeFactory Scopes, DbSessionContext Session, ILiveAnnouncer Live,
    ILoggerFactory Loggers, FightTimings Timings, string JournalConnection)
{
    public static FightServices From(IServiceProvider sp) => new(
        sp.GetRequiredService<CombatRepository>(),
        sp.GetRequiredService<IServiceScopeFactory>(),
        sp.GetRequiredService<DbSessionContext>(),
        sp.GetRequiredService<ILiveAnnouncer>(),
        sp.GetRequiredService<ILoggerFactory>(),
        sp.GetService<FightTimings>() ?? FightTimings.Default,
        sp.GetRequiredService<IOptions<PostgresOptions>>().Value.AppConnectionString());
}

/// <summary>The one door to the fights: routes each message to the table actor of its campaign, starting it when needed.</summary>
public sealed class TablesActor : ReceiveActor
{
    private readonly Dictionary<long, IActorRef> _tables = [];
    private readonly IServiceProvider _sp;
    private FightServices? _services;
    private int _generation;

    public TablesActor(IServiceProvider sp)
    {
        _sp = sp;

        Receive<ITableMessage>(message =>
        {
            if (!_tables.TryGetValue(message.CampaignId, out var table))
            {
                // Nothing has been asked about this campaign's table yet: a change of its rows is no reason to start one.
                if (message is CampaignRowsChanged) return;
                _services ??= FightServices.From(_sp);
                table = Context.ActorOf(
                    Props.Create(() => new TableActor(message.CampaignId, _services)),
                    $"table-{message.CampaignId}-{_generation++}");
                _tables[message.CampaignId] = table;
            }
            table.Forward(message);
        });

        // An idle table leaves the map first, so a later message starts a fresh one; the old one stops on Retire.
        Receive<TableIdle>(idle =>
        {
            if (_tables.TryGetValue(idle.CampaignId, out var table) && table.Equals(Sender))
            {
                _tables.Remove(idle.CampaignId);
                table.Tell(new TableRetire());
            }
        });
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