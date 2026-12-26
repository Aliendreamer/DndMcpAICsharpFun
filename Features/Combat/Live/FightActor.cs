using Akka.Actor;
using Akka.Persistence;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Campaigns;
using DndMcpAICsharpFun.Features.Live;

namespace DndMcpAICsharpFun.Features.Combat.Live;

/// <summary>
/// The live copy of one running fight. A change is decided by <see cref="FightRules"/>, stored as one event in Akka's
/// journal, then applied, answered and announced, in that order; the tables follow in the background. Slow work (the
/// table sync, adding fighters, ending) keeps the mailbox, so nothing interleaves. Logs ids only: the state holds secrets.
/// </summary>
public sealed partial class FightActor : ReceivePersistentActor
{
    /// <summary>A snapshot is taken every this many events.</summary>
    public const int SnapshotEvery = 100;

    private sealed record SyncTick;
    private sealed record Reconcile;
    private sealed record LoadRows;
    private sealed record DeleteTimeout;
    private sealed record Purged(Exception? Failure);

    /// <summary>Asks the fight to do a final sync and stop (the table is idle or retiring).</summary>
    public sealed record StopIdle;

    private static readonly FightCaller Internal = new(0, CampaignRole.Owner);

    private readonly long _combatId;
    private readonly long _campaignId;
    private readonly FightServices _svc;
    private readonly bool _fallback;
    private readonly IActorRef _parent;
    private readonly ILogger _log;
    private readonly CancellationTokenSource _cts = new();
    private readonly HashSet<long> _dirty = [];
    private readonly Dictionary<long, DateTime> _followed = []; // per hero, when the last maximum told here was saved

    private FightState? _state;
    private bool _rowDirty;
    private bool _linesDirty; // the row's lines are behind the fight's
    private bool _reconcilePending;
    private bool _tellAfterSync;
    private bool _ended;
    private ICancelable? _syncTimer;
    private ICancelable? _deleteTimer;
    private IActorRef? _persistSender;
    private IReadOnlyList<string>? _endNotSaved;
    private int _deleteWait;
    private Action? _afterDelete;

    public FightActor(long combatId, long campaignId, FightServices svc, bool fallback)
    {
        _combatId = combatId;
        _campaignId = campaignId;
        _svc = svc;
        _fallback = fallback;
        _parent = Context.Parent;
        _log = svc.Loggers.CreateLogger<FightActor>();
        PersistenceId = $"fight-{combatId}";

        Recover<SnapshotOffer>(o =>
        {
            if (o.Snapshot is FightState snapshot) _state = snapshot;
        });
        Recover<FightStarted>(e => _state = e.State);
        Recover<FightChanged>(c =>
        {
            if (_state is not null) _state = FightRules.Apply(_state, c);
        });
        Recover<RecoveryCompleted>(_ => Recovered());

        CommandAsync<LoadRows>(_ => LoadRowsAsync());
        CommandAsync<SyncTick>(_ => SyncTickAsync());
        CommandAsync<Reconcile>(_ => ReconcileAsync());
        CommandAsync<CampaignRowsChanged>(_ => ReconcileAsync());
        CommandAsync<StopIdle>(_ => StopIdleAsync());

        Command<GetFight>(_ => Answer(r => r.Tell(new FightReply(FightRefusal.None, _state))));
        Command<StartFight>(_ => Answer(r => r.Tell(new FightReply(FightRefusal.AlreadyRunning, null))));
        Command<StartEncounter>(_ => Answer(r => r.Tell(new FightReply(FightRefusal.AlreadyRunning, null))));
        Command<ChangeFight>(Change);
        Command<FollowHeroMaxHp>(Follow);
        CommandAsync<AddParty>(m => Expired(m) ? Task.CompletedTask : AddAsync(m, m.Caller, service => service.DraftPartyAsync(_combatId, _campaignId, m.Caller.UserId)));
        CommandAsync<AddFighter>(AddFighterAsync);
        CommandAsync<AddSessionHeroes>(AddSessionHeroesAsync);
        CommandAsync<EndFight>(EndAsync);

        Command<DeleteMessagesSuccess>(_ => OneDeleted());
        Command<DeleteMessagesFailure>(_ => { CleanupFailed(); OneDeleted(); });
        Command<DeleteSnapshotsSuccess>(_ => OneDeleted());
        Command<DeleteSnapshotsFailure>(_ => { CleanupFailed(); OneDeleted(); });
        Command<DeleteTimeout>(_ =>
        {
            if (_deleteWait == 0) return;
            CleanupFailed();
            _deleteWait = 0;
            Finished();
        });
        Command<Purged>(AfterPurge);
        Command<SaveSnapshotSuccess>(_ => { });
        Command<SaveSnapshotFailure>(_ =>
        {
            LogSnapshotFailed(_log, _combatId);
            FightMetrics.WorkFailed(FightWork.Snapshot);
        });
    }

    public override string PersistenceId { get; }

    /// <summary>A fight whose journal cannot be read starts again from its rows: nothing is replayed.</summary>
    public override Recovery Recovery => _fallback ? Recovery.None : Recovery.Default;

    protected override void PreStart()
    {
        FightActorCensus.Started(Context.System, PersistenceId);
        base.PreStart();
    }

    protected override void PostStop()
    {
        FightActorCensus.Stopped(Context.System, PersistenceId);
        _syncTimer?.Cancel();
        _deleteTimer?.Cancel();
        _cts.Cancel();
        _cts.Dispose();
        base.PostStop();
    }

    protected override void OnRecoveryFailure(Exception reason, object? message = null)
    {
        // Only data that cannot be deserialized sends the fight back to its rows. A failed read (connection, timeout,
        // open circuit) leaves the journal alone: the table answers the waiting senders with a failure and recovers again
        // on the next message.
        var unreadable = JournalFailure.IsUnreadableData(reason);
        if (unreadable) LogJournalUnreadable(_log, _combatId, reason);
        else LogJournalReadFailed(_log, _combatId, reason);
        FightMetrics.WorkFailed(FightWork.JournalRead);
        _parent.Tell(new FightRecoveryFailed(_combatId, unreadable));
    }

    protected override void OnPersistFailure(Exception cause, object @event, long sequenceNr)
    {
        LogPersistFailed(_log, _combatId, cause);
        FightMetrics.WorkFailed(FightWork.JournalWrite);
        Refused(cause);
    }

    protected override void OnPersistRejected(Exception cause, object @event, long sequenceNr)
    {
        LogPersistFailed(_log, _combatId, cause);
        FightMetrics.WorkFailed(FightWork.JournalWrite);
        Refused(cause);
    }

    // The state stays as it was (it changes only in a persist handler); the caller is told.
    private void Refused(Exception cause)
    {
        _persistSender?.Tell(new Status.Failure(cause));
        _persistSender = null;
        if (_state is null)
        {
            _parent.Tell(new FightLoadFailed(_combatId));
            Context.Stop(Self);
            return;
        }

        // A refused change may have been rows an add stored: compare with the rows again, soon. Needed where the actor
        // survives (a rejected persist); after a failed persist Akka stops it and the recovery reconciles.
        _reconcilePending = true;
        ScheduleSync(_svc.Timings.RetryDelay);
    }

    // ---- start and recovery ----

    private void Recovered()
    {
        if (_fallback)
        {
            StartDeleting(() => Self.Tell(new LoadRows()));
            return;
        }
        if (_state is null)
        {
            Self.Tell(new LoadRows());
            return;
        }

        // Everything the journal restored may be newer than the rows.
        foreach (var f in _state.Fighters) _dirty.Add(f.Id);
        foreach (var id in _state.RemovedIds) _dirty.Add(id);
        _rowDirty = true;
        _linesDirty = _state.Lines is not null;
        ScheduleSync(_svc.Timings.SyncDelay);
        Self.Tell(new Reconcile());
        _parent.Tell(new FightReady(_combatId));
    }

    private Task<FightState?> LoadFightAsync()
    {
        var ct = _cts.Token;
        return ActorWork.RunAsync(() => _svc.Combats.LoadFightAsync(_combatId, ct));
    }

    private async Task LoadRowsAsync()
    {
        FightState? rows;
        try
        {
            rows = await LoadFightAsync();
        }
        catch (Exception ex) when (!_cts.IsCancellationRequested)
        {
            LogLoadFailed(_log, _combatId, ex);
            FightMetrics.WorkFailed(FightWork.Load);
            _parent.Tell(new FightLoadFailed(_combatId));
            Context.Stop(Self);
            return;
        }

        if (rows is null)
        {
            Gone();
            return;
        }
        Persist(new FightStarted(rows), started =>
        {
            _state = started.State;
            _parent.Tell(new FightReady(_combatId));
        });
    }

    // ---- reads and changes ----

    // Replies at once; a fight that ended (or is not loaded) has nothing to show.
    private void Answer(Action<IActorRef> reply)
    {
        if (_ended || _state is null) Sender.Tell(new FightReply(FightRefusal.NoFight, null));
        else reply(Sender);
    }

    // A message whose sender gave up (its deadline passed while it waited in a mailbox, a stash or behind a slow write)
    // is dropped before anything is decided or written: the sender was told "no answer", and a retry must not count twice.
    private bool Expired(object message)
    {
        if (!FightDeadline.Passed(message, _svc.Clock)) return false;
        LogExpired(_log, _combatId, message.GetType().Name);
        return true;
    }

    private void Change(ChangeFight m)
    {
        if (Expired(m)) return;
        if (_ended || _state is null)
        {
            Sender.Tell(new FightReply(FightRefusal.NoFight, null));
            return;
        }
        var (refusal, change) = FightRules.Decide(_state, m.Caller, m.Command);
        if (refusal != FightRefusal.None)
        {
            Sender.Tell(new FightReply(refusal, null));
            return;
        }
        if (change is null)
        {
            Sender.Tell(new FightReply(FightRefusal.None, _state));
            return;
        }
        // A hero's page asks the tables whether the hero is in the fight, so it is told again once the row is gone.
        if (change.Removed is { } removed && _state.Fighters.Any(f => f.HeroId is not null && removed.Contains(f.Id)))
            _tellAfterSync = true;
        Store(change, Sender, step: m.Command is AdjustHp hit ? FightRules.StepOf(_state, hit, change) : null,
            command: m.Command);
    }

    private void Follow(FollowHeroMaxHp m)
    {
        if (_ended || _state is null) Sender.Tell(new FightReply(FightRefusal.NoFight, null));
        else if (_followed.TryGetValue(m.HeroId, out var last) && m.Change.SavedAt < last)
        {
            // Two steps are told after their commits, so the earlier one can arrive last.
            Sender.Tell(new FightReply(FightRefusal.None, _state));
        }
        else
        {
            _followed[m.HeroId] = m.Change.SavedAt;
            if (FightRules.FollowMaxHp(_state, m.HeroId, m.Change.Halved) is { } change) Store(change, Sender);
            else Sender.Tell(new FightReply(FightRefusal.None, _state));
        }
    }

    // Order: persist, apply, reply, announce, mark dirty. A journal that refuses leaves the state as it was.
    // announce is false where the pages were told already by whoever stored the rows (an add), and a read after that
    // announcement queues behind the add, so it sees the fighters.
    private void Store(
        FightChanged change, IActorRef? replyTo, bool announce = true, HpStep? step = null, FightCommand? command = null)
    {
        // What happened is stored in the same event as the change, so neither is ever without the other.
        var made = FightLines.Of(_state!, command, FightRules.Apply(_state!, change));
        change = change with { Lines = FightLines.Number(_state!.Lines, made) };
        if (step is not null) step = step with { Lines = change.Lines?.Select(l => l.Seq).ToList() };

        _persistSender = replyTo;
        Persist(change, stored =>
        {
            _persistSender = null;
            _state = FightRules.Apply(_state!, stored);
            replyTo?.Tell(new FightReply(FightRefusal.None, _state, step));
            if (announce) _svc.Live.CampaignChanged(_campaignId, CampaignPart.Combat);
            MarkDirty(stored);
            if (LastSequenceNr % SnapshotEvery == 0) SaveSnapshot(_state);
        });
    }

    private void MarkDirty(FightChanged change)
    {
        if (change.Set is { } set) foreach (var f in set) _dirty.Add(f.Id);
        if (change.Removed is { } removed) foreach (var id in removed) _dirty.Add(id);
        _rowDirty = true;
        if (change.Lines is not null || change.Dropped is not null) _linesDirty = true;
        ScheduleSync(_svc.Timings.SyncDelay);
    }

    // ---- the tables follow ----

    private void ScheduleSync(TimeSpan delay)
    {
        if (_syncTimer is not null || _ended) return;
        _syncTimer = Context.System.Scheduler.ScheduleTellOnceCancelable(delay, Self, new SyncTick(), Self);
    }

    private async Task SyncTickAsync()
    {
        _syncTimer = null;
        if (_ended || _state is null) return;
        if (_reconcilePending) await ReconcileAsync();
        else await SyncAsync();
    }

    /// <summary>Writes what is dirty to the tables. False when it failed: it stays dirty and is tried again later.</summary>
    private async Task<bool> SyncAsync()
    {
        _syncTimer?.Cancel();
        _syncTimer = null;
        if (_state is null || (_dirty.Count == 0 && !_rowDirty)) return true;

        try
        {
            // The mailbox is held while this runs, so nothing became dirty meanwhile.
            var (state, dirty, lines, ct) = (_state, _dirty.ToArray(), _linesDirty, _cts.Token);
            await ActorWork.RunAsync(() => _svc.Combats.SyncFightAsync(state, dirty, lines, ct));
            _dirty.Clear();
            _rowDirty = false;
            _linesDirty = false;
            if (_tellAfterSync)
            {
                _tellAfterSync = false;
                _svc.Live.CampaignChanged(_campaignId, CampaignPart.Combat);
            }
            return true;
        }
        catch (Exception ex) when (!_cts.IsCancellationRequested)
        {
            LogSyncFailed(_log, _combatId, ex);
            FightMetrics.WorkFailed(FightWork.Sync);
            ScheduleSync(_svc.Timings.RetryDelay);
            return false;
        }
    }

    // ---- what changed outside the fight ----

    private enum Outcome { Done, Failed, Gone }

    // Finish the sync, then compare with the rows: fighters without a row are removed (the turn moves on), rows the fight
    // does not know and did not remove are added. Stores one change; null change when nothing differs.
    private async Task<(Outcome Outcome, FightChanged? Change)> CompareAsync()
    {
        if (_state is null) return (Outcome.Failed, null);
        if (!await SyncAsync())
        {
            _reconcilePending = true;
            return (Outcome.Failed, null);
        }

        FightState? rows;
        try
        {
            rows = await LoadFightAsync();
        }
        catch (Exception ex) when (!_cts.IsCancellationRequested)
        {
            LogReconcileFailed(_log, _combatId, ex);
            FightMetrics.WorkFailed(FightWork.Compare);
            _reconcilePending = true;
            ScheduleSync(_svc.Timings.RetryDelay);
            return (Outcome.Failed, null);
        }
        if (rows is null) return (Outcome.Gone, null);

        _reconcilePending = false;
        var present = rows.Fighters.Select(f => f.Id).ToHashSet();
        var gone = _state.Fighters.Where(f => !present.Contains(f.Id)).Select(f => f.Id).ToList();
        var known = _state.Fighters.Select(f => f.Id).ToHashSet();
        var added = rows.Fighters.Where(f => !known.Contains(f.Id) && !_state.RemovedIds.Contains(f.Id)).ToList();
        if (gone.Count == 0 && added.Count == 0) return (Outcome.Done, null);

        // Removing one at a time keeps the turn rule of a removal; the last turn marker wins.
        var step = _state;
        FightTurn? turn = null;
        var ticked = new HashSet<long>();
        foreach (var id in gone)
        {
            var (_, change) = FightRules.Decide(step, Internal, new RemoveFighter(id));
            if (change is null) continue;
            step = FightRules.Apply(step, change);
            turn = change.Turn ?? turn;
            if (change.Set is { } set) ticked.UnionWith(set.Select(f => f.Id)); // a removal can start a new round
        }
        var changed = step.Fighters.Where(f => ticked.Contains(f.Id)).Concat(added).ToList();
        return (Outcome.Done, new FightChanged(changed.Count > 0 ? changed : null, gone.Count > 0 ? gone : null, turn, null));
    }

    private async Task ReconcileAsync()
    {
        if (_ended || _state is null) return;
        var (outcome, change) = await CompareAsync();
        if (outcome == Outcome.Gone) Gone();
        // Rows changed outside the actor (a hero left, rows found after a restart or a retry): a page may have read before
        // the actor caught up, so it is told now. Only an add stays silent, its rows were announced when stored.
        else if (change is not null) Store(change, null);
    }

    // ---- adding and ending ----

    private Task AddFighterAsync(AddFighter m)
    {
        if (Expired(m)) return Task.CompletedTask;
        var name = m.Name?.Trim() ?? "";
        var playerName = string.IsNullOrWhiteSpace(m.PlayerName) ? null : m.PlayerName.Trim();
        if (FightRules.IsDm(m.Caller)
            && (name.Length is 0 or > FightRules.MaxPlayerNameLength || playerName is { Length: > FightRules.MaxPlayerNameLength }))
        {
            Sender.Tell(new FightReply(FightRefusal.Invalid, null));
            return Task.CompletedTask;
        }
        return AddAsync(m, m.Caller, service =>
            service.AddManualAsync(_combatId, _campaignId, m.Caller.UserId, name, Math.Max(0, m.MaxHp), null, m.IsPlayer, 0,
                playerName, m.Hidden));
    }

    // Nobody asks for this one: it runs as the campaign's owner, so the repositories' own checks hold.
    private async Task AddSessionHeroesAsync(AddSessionHeroes m)
    {
        var sender = Sender;
        long? owner;
        try
        {
            var ct = _cts.Token;
            owner = await ActorWork.RunAsync(() => _svc.Combats.FindCampaignOwnerAsync(_campaignId, ct));
        }
        catch (Exception ex) when (!_cts.IsCancellationRequested)
        {
            LogAddFailed(_log, _combatId, ex);
            FightMetrics.WorkFailed(FightWork.Add);
            sender.Tell(new Status.Failure(ex));
            return;
        }
        if (owner is not { } userId)
        {
            sender.Tell(new FightReply(FightRefusal.None, _state));
            return;
        }

        await AddAsync(m, new FightCaller(userId, CampaignRole.Owner), service =>
            service.AddSessionHeroesAsync(_combatId, _campaignId, userId, m.HeroIds));
    }

    // Runs the add as the DM in its own scope, then brings the new rows into the fight before answering.
    private async Task AddAsync(ITableMessage request, FightCaller caller, Func<CombatService, Task> add)
    {
        var sender = Sender;
        if (_ended || _state is null)
        {
            sender.Tell(new FightReply(FightRefusal.NoFight, null));
            return;
        }
        if (!FightRules.IsDm(caller))
        {
            sender.Tell(new FightReply(FightRefusal.NotAllowed, null));
            return;
        }

        // The adds read the rows (the party is every hero not in the fight yet), so a removal not yet synced must reach
        // them first, or a hero just removed is not added again.
        if (!await SyncAsync())
        {
            sender.Tell(new Status.Failure(new InvalidOperationException("The fight could not be saved; it will be tried again.")));
            return;
        }
        if (Expired(request)) return; // the sync took longer than the sender waited

        try
        {
            await ActorWork.RunAsync(async () =>
            {
                using var scope = _svc.Scopes.CreateScope();
                using var user = _svc.Session.RunAsUser(caller.UserId);
                await add(scope.ServiceProvider.GetRequiredService<CombatService>());
            });
        }
        catch (Exception ex) when (!_cts.IsCancellationRequested)
        {
            LogAddFailed(_log, _combatId, ex);
            FightMetrics.WorkFailed(FightWork.Add);
            _reconcilePending = true; // some rows may exist already
            ScheduleSync(_svc.Timings.RetryDelay);
            sender.Tell(new Status.Failure(ex));
            return;
        }

        var (outcome, change) = await CompareAsync();
        switch (outcome)
        {
            case Outcome.Gone:
                sender.Tell(new FightReply(FightRefusal.NoFight, null));
                Gone();
                break;
            case Outcome.Failed:
                sender.Tell(new Status.Failure(new InvalidOperationException("The fight could not be refreshed from its rows; it will be tried again.")));
                break;
            default:
                if (change is null) sender.Tell(new FightReply(FightRefusal.None, _state));
                else Store(change, sender, announce: false);
                break;
        }
    }

    private async Task EndAsync(EndFight m)
    {
        if (Expired(m)) return;
        var sender = Sender;
        if (_ended || _state is null)
        {
            sender.Tell(new FightEnded(FightRefusal.NoFight, []));
            return;
        }
        if (!FightRules.IsDm(m.Caller))
        {
            sender.Tell(new FightEnded(FightRefusal.NotAllowed, []));
            return;
        }

        // The save of the heroes' HP reads the rows, so they must be up to date; if they cannot be, the fight goes on.
        if (!await SyncAsync())
        {
            sender.Tell(new Status.Failure(new InvalidOperationException("The fight could not be saved; it goes on.")));
            return;
        }
        if (Expired(m)) return; // the sync took longer than the sender waited: the fight goes on

        var notSaved = _endNotSaved ?? [];
        try
        {
            // A fight whose row is no longer Active was ended by an earlier try that failed after it: do not run the end
            // again (it would refuse every hero's HP), finish it.
            if (await LoadFightAsync() is null)
            {
                LogEndedEarlier(_log, _combatId);
            }
            else
            {
                try
                {
                    notSaved = await ActorWork.RunAsync(async () =>
                    {
                        using var scope = _svc.Scopes.CreateScope();
                        using var user = _svc.Session.RunAsUser(m.Caller.UserId);
                        return await scope.ServiceProvider.GetRequiredService<CombatService>()
                            .EndCombatAsync(
                                _combatId, _campaignId, m.Caller.UserId, m.ApprovedHp, m.Defeated, m.KeptConditions);
                    });
                }
                catch (Exception ex) when (!_cts.IsCancellationRequested)
                {
                    // It may have gone through before it failed (the log entry comes last).
                    _endNotSaved = (ex as CombatLogFailedException)?.NotSaved;
                    if (await LoadFightAsync() is not null) throw;
                    notSaved = _endNotSaved ?? [];
                    LogEndLogMissing(_log, _combatId);
                }
                if (await LoadFightAsync() is not null)
                    throw new InvalidOperationException("The fight is still running after it was ended.");
            }
        }
        catch (Exception ex) when (!_cts.IsCancellationRequested)
        {
            LogEndFailed(_log, _combatId, ex);
            FightMetrics.WorkFailed(FightWork.End);
            sender.Tell(new Status.Failure(ex));
            return;
        }

        // Everything is saved, so the DM is answered now: clearing the journal can take seconds and concerns nobody.
        Ended();
        sender.Tell(new FightEnded(FightRefusal.None, notSaved));
        StartDeleting(() => Context.Stop(Self));
    }

    private async Task StopIdleAsync()
    {
        // A fight that is ending stops itself when its journal is gone.
        if (_ended) return;
        await SyncAsync();
        Context.Stop(Self);
    }

    // The campaign or the fight is gone: nothing to follow, nothing to keep.
    private void Gone()
    {
        Ended();
        StartDeleting(() => Context.Stop(Self));
    }

    private void Ended()
    {
        _ended = true;
        _dirty.Clear();
        _rowDirty = false;
        _syncTimer?.Cancel();
        _syncTimer = null;
        _parent.Tell(new FightGone(_combatId));
    }

    // ---- the journal of a fight that is over ----

    // Waits for both confirmations; a failure is logged and the fight is over anyway.
    private void StartDeleting(Action whenDone)
    {
        _afterDelete = whenDone;
        _deleteWait = 2;
        _deleteTimer = Context.System.Scheduler.ScheduleTellOnceCancelable(_svc.Timings.DeleteWait, Self, new DeleteTimeout(), Self);
        DeleteMessages(long.MaxValue);
        DeleteSnapshots(new SnapshotSelectionCriteria(long.MaxValue));
    }

    private void CleanupFailed()
    {
        LogDeleteFailed(_log, _combatId);
        FightMetrics.WorkFailed(FightWork.Cleanup);
    }

    private void OneDeleted()
    {
        if (_deleteWait == 0) return;
        if (--_deleteWait == 0) Finished();
    }

    // Akka keeps the last deleted event; it goes too, and then the fight is over.
    private void Finished()
    {
        _deleteTimer?.Cancel();
        FightJournal.PurgeAsync(_svc.JournalConnection, [PersistenceId], CancellationToken.None)
            .ContinueWith(t => new Purged(t.Exception?.GetBaseException()), TaskScheduler.Default)
            .PipeTo(Self);
    }

    private void AfterPurge(Purged purged)
    {
        if (purged.Failure is not null) CleanupFailed();
        var next = _afterDelete;
        _afterDelete = null;
        next?.Invoke();
    }

    [LoggerMessage(Level = LogLevel.Error, Message = "The journal of fight {CombatId} cannot be read; it starts again from its rows")]
    private static partial void LogJournalUnreadable(ILogger logger, long combatId, Exception ex);

    [LoggerMessage(Level = LogLevel.Warning, Message = "The journal of fight {CombatId} could not be read just now; it is kept and read again on the next message")]
    private static partial void LogJournalReadFailed(ILogger logger, long combatId, Exception ex);

    [LoggerMessage(Level = LogLevel.Information, Message = "Fight {CombatId} dropped an expired {Kind} message")]
    private static partial void LogExpired(ILogger logger, long combatId, string kind);

    [LoggerMessage(Level = LogLevel.Warning, Message = "Fight {CombatId} could not be loaded from its rows")]
    private static partial void LogLoadFailed(ILogger logger, long combatId, Exception ex);

    [LoggerMessage(Level = LogLevel.Warning, Message = "The journal could not store a change of fight {CombatId}; it was refused")]
    private static partial void LogPersistFailed(ILogger logger, long combatId, Exception ex);

    [LoggerMessage(Level = LogLevel.Warning, Message = "The tables could not be updated for fight {CombatId}; it is tried again")]
    private static partial void LogSyncFailed(ILogger logger, long combatId, Exception ex);

    [LoggerMessage(Level = LogLevel.Warning, Message = "Fight {CombatId} could not be compared with its rows; it is tried again")]
    private static partial void LogReconcileFailed(ILogger logger, long combatId, Exception ex);

    [LoggerMessage(Level = LogLevel.Warning, Message = "Adding to fight {CombatId} failed")]
    private static partial void LogAddFailed(ILogger logger, long combatId, Exception ex);

    [LoggerMessage(Level = LogLevel.Warning, Message = "Fight {CombatId} was ended but its log entry could not be written; it is finished as ended")]
    private static partial void LogEndLogMissing(ILogger logger, long combatId);

    [LoggerMessage(Level = LogLevel.Warning, Message = "Fight {CombatId} was already ended by an earlier try; it is finished as ended")]
    private static partial void LogEndedEarlier(ILogger logger, long combatId);

    [LoggerMessage(Level = LogLevel.Warning, Message = "Ending fight {CombatId} failed; the fight goes on")]
    private static partial void LogEndFailed(ILogger logger, long combatId, Exception ex);

    [LoggerMessage(Level = LogLevel.Warning, Message = "The journal or snapshots of the ended fight {CombatId} could not be deleted")]
    private static partial void LogDeleteFailed(ILogger logger, long combatId);

    [LoggerMessage(Level = LogLevel.Warning, Message = "A snapshot of fight {CombatId} could not be saved")]
    private static partial void LogSnapshotFailed(ILogger logger, long combatId);
}