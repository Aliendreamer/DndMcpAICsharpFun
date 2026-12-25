using Akka.Actor;

namespace DndMcpAICsharpFun.Features.Combat.Live;

/// <summary>Sent by a table that has been idle; the parent answers <see cref="TableRetire"/> once it has forgotten it.</summary>
public sealed record TableIdle(long CampaignId);

public sealed record TableRetire;

// What a fight actor tells its table.
public sealed record FightReady(long CombatId);

public sealed record FightGone(long CombatId);

/// <summary>Unreadable: the stored data cannot be deserialized, so the fight starts from its rows. Otherwise the journal stays.</summary>
public sealed record FightRecoveryFailed(long CombatId, bool Unreadable);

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
    private readonly IActorRef _rolls;

    // While the fight is over but its actor still lives (it purges the journal), messages wait here; the actor must be
    // gone before anything starts a new one, and a new start must not be answered by the old fight.
    private readonly List<(object Message, IActorRef Sender)> _held = [];

    private bool _closing;

    private IActorRef? _child;
    private long _childCombatId;
    private bool _starting;
    private bool _useRows;
    private bool _retiring;
    private int _generation;

    public TableActor(long campaignId, FightServices svc)
    {
        _campaignId = campaignId;
        _svc = svc;
        _log = svc.Loggers.CreateLogger<TableActor>();
        Context.SetReceiveTimeout(svc.Timings.Idle);
        _rolls = Context.ActorOf(Props.Create(() => new RollsActor(campaignId, svc)), "rolls");

        ReceiveAsync<ITableMessage>(HandleAsync);
        Receive<FightReady>(_ => Ready());
        Receive<FightGone>(_ => FightOver());
        Receive<FightRecoveryFailed>(m => _useRows = m.Unreadable);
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
            else if (!_starting) _child.Tell(new FightActor.StopIdle()); // while starting: after what waits (see Ready)
        });
    }

    private async Task HandleAsync(ITableMessage message)
    {
        var sender = Sender;
        try
        {
            // The sender gave up already: nothing is decided or written for it.
            if (Expired(message)) return;

            // The dice have nothing to do with the fight: its actor, its starting and its closing stay out of it.
            if (message is IRollMessage)
            {
                _rolls.Forward(message);
                return;
            }

            var starter = Starter(message);
            if (starter is not null && !FightRules.IsDm(starter))
            {
                Reply(message, sender, FightRefusal.NotAllowed);
                return;
            }

            if (_closing)
            {
                // The fight is over, so who only looks need not wait until its journal is gone.
                if (message is GetFight) Reply(message, sender, FightRefusal.NoFight);
                else if (message is not CampaignRowsChanged) _held.Add((message, sender));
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

            if (starter is not null)
            {
                await StartAsync((IExpiring)message, starter, sender);
                return;
            }

            var active = await FindActiveIdAsync();
            if (Expired(message)) return; // the look took longer than the sender waited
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

    private async Task StartAsync(IExpiring start, FightCaller caller, IActorRef sender)
    {
        var running = await FindActiveIdAsync() is not null;
        if (Expired(start)) return; // nothing is written for a sender that gave up
        if (running)
        {
            Reply(start, sender, FightRefusal.AlreadyRunning);
            return;
        }

        var (refusal, started) = await ActorWork.RunAsync(() => WriteStartAsync(start, caller));
        if (refusal != FightRefusal.None)
        {
            // Either someone else started one first, or the database does not let this user run fights here.
            if (refusal == FightRefusal.NotAllowed
                && await FindActiveIdAsync() is not null)
                refusal = FightRefusal.AlreadyRunning;
            Reply(start, sender, refusal);
            return;
        }
        Spawn(started);
        _waiting.Add((new GetFight(_campaignId), sender));
    }

    private Task<long?> FindActiveIdAsync() =>
        ActorWork.RunAsync(() => _svc.Combats.FindActiveIdAsync(_campaignId, CancellationToken.None));

    private async Task<(FightRefusal Refusal, long CombatId)> WriteStartAsync(IExpiring start, FightCaller caller)
    {
        using var user = _svc.Session.RunAsUser(caller.UserId);
        if (start is StartEncounter e)
        {
            using var scope = _svc.Scopes.CreateScope();
            return await scope.ServiceProvider.GetRequiredService<CombatService>()
                .StartEncounterAsync(_campaignId, caller.UserId, e.EncounterId, e.Edition, e.Hidden);
        }

        var empty = (StartFight)start;
        var id = await _svc.Combats.StartAsync(caller.UserId, _campaignId, empty.Name, empty.Edition);
        return (id is null ? FightRefusal.NotAllowed : FightRefusal.None, id ?? 0);
    }

    /// <summary>Who asks for a new fight; null for any other message.</summary>
    private static FightCaller? Starter(ITableMessage message) => message switch
    {
        StartFight start => start.Caller,
        StartEncounter start => start.Caller,
        _ => null,
    };

    private void Spawn(long combatId)
    {
        _childCombatId = combatId;
        var fromRows = _useRows;
        _useRows = false;
        _child = Context.ActorOf(
            Props.Create(() => new FightActor(combatId, _campaignId, _svc, fromRows)), $"fight-{combatId}-{_generation++}");
        Context.Watch(_child);
        _starting = true;
    }

    // Also where a message leaves the waiting list: it may have expired while the fight loaded.
    private void Pass(object message, IActorRef sender)
    {
        if (Expired(message)) return;
        _child!.Tell(message, sender);
    }

    private bool Expired(object message)
    {
        if (!FightDeadline.Passed(message, _svc.Clock)) return false;
        LogExpired(_log, _campaignId, message.GetType().Name);
        return true;
    }

    private void Ready()
    {
        _starting = false;
        var waiting = _waiting.ToArray();
        _waiting.Clear();
        foreach (var (message, sender) in waiting) Pass(message, sender);
        if (_retiring) _child!.Tell(new FightActor.StopIdle());
    }

    // The fight ended or vanished: what waited, and whatever comes until its actor is gone, is handled afresh then.
    private void FightOver()
    {
        _starting = false;
        _closing = true;
        _held.AddRange(_waiting.Where(w => w.Message is not CampaignRowsChanged));
        _waiting.Clear();
    }

    private void ChildStopped(IActorRef stopped)
    {
        if (!stopped.Equals(_child)) return;
        _child = null;

        if (_closing)
        {
            _closing = false;
            var held = _held.ToArray();
            _held.Clear();
            // A retiring table hands them on: the parent holds them until this table is gone, then gives them a new one.
            foreach (var (message, sender) in held)
            {
                if (_retiring) Context.Parent.Tell(message, sender);
                else Self.Tell(message, sender);
            }
        }
        else if (_starting)
        {
            if (_useRows)
            {
                // The journal could not be read: the same messages wait for a fight made again from its rows.
                Spawn(_childCombatId);
                return;
            }
            var waiting = _waiting.ToArray();
            _waiting.Clear();
            foreach (var (message, sender) in waiting)
            {
                if (_retiring) Context.Parent.Tell(message, sender);
                else sender.Tell(new Status.Failure(new InvalidOperationException("The fight could not be started.")));
            }
        }
        _starting = false;
        if (_retiring) Context.Stop(Self);
    }

    private static void Reply(object message, IActorRef to, FightRefusal refusal)
    {
        if (message is EndFight) to.Tell(new FightEnded(refusal, []));
        else if (message is not CampaignRowsChanged) to.Tell(new FightReply(refusal, null));
    }

    [LoggerMessage(Level = LogLevel.Information, Message = "The table of campaign {CampaignId} dropped an expired {Kind} message")]
    private static partial void LogExpired(ILogger logger, long campaignId, string kind);

    [LoggerMessage(Level = LogLevel.Warning, Message = "The table of campaign {CampaignId} could not handle a message")]
    private static partial void LogHandleFailed(ILogger logger, long campaignId, Exception ex);
}