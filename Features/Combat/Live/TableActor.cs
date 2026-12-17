using Akka.Actor;

namespace DndMcpAICsharpFun.Features.Combat.Live;

/// <summary>Sent by a table that has been idle; the parent answers <see cref="TableRetire"/> once it has forgotten it.</summary>
public sealed record TableIdle(long CampaignId);

public sealed record TableRetire;

// What a fight actor tells its table.
public sealed record FightReady(long CombatId);

public sealed record FightGone(long CombatId);

public sealed record FightRecoveryFailed(long CombatId);

public sealed record FightLoadFailed(long CombatId);

/// <summary>
/// One campaign's table. It finds the running fight once, then tracks it through start and end. The fight actor is its
/// child: it is watched and made again on the next message. After <see cref="FightTimings.Idle"/> without a message it
/// stops the child (which syncs first) and itself. Holds no roles: callers send theirs with every message.
/// </summary>
public sealed partial class TableActor : ReceiveActor
{
    private readonly long _campaignId;
    private readonly FightServices _svc;
    private readonly ILogger _log;
    private readonly List<(object Message, IActorRef Sender)> _waiting = [];

    private IActorRef? _child;
    private long _childCombatId;
    private bool _starting;
    private bool _gone;
    private bool _useRows;
    private bool _retiring;
    private int _generation;

    public TableActor(long campaignId, FightServices svc)
    {
        _campaignId = campaignId;
        _svc = svc;
        _log = svc.Loggers.CreateLogger<TableActor>();
        Context.SetReceiveTimeout(svc.Timings.Idle);

        ReceiveAsync<ITableMessage>(HandleAsync);
        Receive<FightReady>(_ => Ready());
        Receive<FightGone>(_ => FightOver());
        Receive<FightRecoveryFailed>(_ => _useRows = true);
        Receive<FightLoadFailed>(_ => { });
        Receive<Terminated>(t => ChildStopped(t.ActorRef));
        Receive<ReceiveTimeout>(_ =>
        {
            Context.SetReceiveTimeout(null);
            Context.Parent.Tell(new TableIdle(_campaignId));
        });
        Receive<TableRetire>(_ =>
        {
            _retiring = true;
            if (_child is null) Context.Stop(Self);
            else _child.Tell(new FightActor.StopIdle());
        });
    }

    private async Task HandleAsync(ITableMessage message)
    {
        var sender = Sender;
        try
        {
            if (message is StartFight { Caller: var caller } && !FightRules.IsDm(caller))
            {
                Reply(message, sender, FightRefusal.NotAllowed);
                return;
            }

            if (_child is not null)
            {
                if (_starting) _waiting.Add((message, sender));
                else Pass(message, sender);
                return;
            }

            // No fight actor: a change of rows alone starts nothing.
            if (message is CampaignRowsChanged) return;

            if (message is StartFight start)
            {
                await StartAsync(start, sender);
                return;
            }

            var active = await _svc.Combats.FindActiveIdAsync(message.CampaignId, CancellationToken.None);
            if (active is null)
            {
                Reply(message, sender, FightRefusal.NoFight);
                return;
            }
            Spawn(active.Value);
            _waiting.Add((message, sender));
        }
        catch (Exception ex)
        {
            LogHandleFailed(_log, _campaignId, ex);
            sender.Tell(new Status.Failure(ex));
        }
    }

    private async Task StartAsync(StartFight start, IActorRef sender)
    {
        if (await _svc.Combats.FindActiveIdAsync(_campaignId, CancellationToken.None) is not null)
        {
            Reply(start, sender, FightRefusal.AlreadyRunning);
            return;
        }

        long? started;
        using (_svc.Session.RunAsUser(start.Caller.UserId))
            started = await _svc.Combats.StartAsync(start.Caller.UserId, _campaignId, start.Name, start.Edition);
        if (started is null)
        {
            // Either someone else started one first, or the database does not let this user run fights here.
            var already = await _svc.Combats.FindActiveIdAsync(_campaignId, CancellationToken.None) is not null;
            Reply(start, sender, already ? FightRefusal.AlreadyRunning : FightRefusal.NotAllowed);
            return;
        }
        Spawn(started.Value);
        _waiting.Add((new GetFight(_campaignId), sender));
    }

    private void Spawn(long combatId)
    {
        _childCombatId = combatId;
        _gone = false;
        var fromRows = _useRows;
        _useRows = false;
        _child = Context.ActorOf(
            Props.Create(() => new FightActor(combatId, _campaignId, _svc, fromRows)), $"fight-{combatId}-{_generation++}");
        Context.Watch(_child);
        _starting = true;
    }

    private void Pass(object message, IActorRef sender) => _child!.Tell(message, sender);

    private void Ready()
    {
        _starting = false;
        var waiting = _waiting.ToArray();
        _waiting.Clear();
        foreach (var (message, sender) in waiting) Pass(message, sender);
    }

    // The fight ended or vanished: whoever waited learns there is none.
    private void FightOver()
    {
        _gone = true;
        _starting = false;
        var waiting = _waiting.ToArray();
        _waiting.Clear();
        foreach (var (message, sender) in waiting)
            if (message is not CampaignRowsChanged) Reply(message, sender, FightRefusal.NoFight);
    }

    private void ChildStopped(IActorRef stopped)
    {
        if (!stopped.Equals(_child)) return;
        _child = null;

        if (_starting && !_gone)
        {
            if (_useRows)
            {
                // The journal could not be read: the same messages wait for a fight made again from its rows.
                Spawn(_childCombatId);
                return;
            }
            _starting = false;
            var waiting = _waiting.ToArray();
            _waiting.Clear();
            foreach (var (_, sender) in waiting)
                sender.Tell(new Status.Failure(new InvalidOperationException("The fight could not be started.")));
        }
        _starting = false;
        if (_retiring) Context.Stop(Self);
    }

    private static void Reply(object message, IActorRef to, FightRefusal refusal)
    {
        if (message is EndFight) to.Tell(new FightEnded(refusal, []));
        else if (message is not CampaignRowsChanged) to.Tell(new FightReply(refusal, null));
    }

    [LoggerMessage(Level = LogLevel.Warning, Message = "The table of campaign {CampaignId} could not handle a message")]
    private static partial void LogHandleFailed(ILogger logger, long campaignId, Exception ex);
}