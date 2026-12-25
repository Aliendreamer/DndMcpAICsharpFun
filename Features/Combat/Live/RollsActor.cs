using Akka.Actor;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Campaigns;
using DndMcpAICsharpFun.Features.Dice;
using DndMcpAICsharpFun.Features.Live;

namespace DndMcpAICsharpFun.Features.Combat.Live;

/// <summary>
/// The dice of one campaign's table: a plain child of <see cref="TableActor"/>. It takes one message at a time (the async
/// handlers hold the mailbox until they finish), so one allowance gives one reroll however the presses interleave. It
/// writes each roll's final result to the campaign log, then announces. The allowances and the pools to roll again live
/// only here: a restart, or the table's idle stop, ends them. It trusts the role in the message, which
/// <c>RollService</c> read just before. Never logs a face, a purpose or a name.
/// </summary>
public sealed partial class RollsActor : ReceiveActor
{
    private readonly long _campaignId;
    private readonly FightServices _svc;
    private readonly ILogger _log;

    // A player's latest roll (user id → log entry id), what rolling it again needs, and the entries with an unused allowance.
    private readonly Dictionary<long, long> _latest = [];
    private readonly Dictionary<long, (DicePool Pool, RollLogPayload Payload, IReadOnlyList<RollBuff>? Buffs)> _again = [];
    private readonly HashSet<long> _allowed = [];

    public RollsActor(long campaignId, FightServices svc)
    {
        _campaignId = campaignId;
        _svc = svc;
        _log = svc.Loggers.CreateLogger<RollsActor>();

        ReceiveAsync<RollDice>(RollAsync);
        Receive<AllowReroll>(Allow);
        ReceiveAsync<Reroll>(RerollAsync);
        Receive<GetRerolls>(_ => Sender.Tell(new RerollsReply(_allowed.ToHashSet(), _again.Keys.ToHashSet())));
    }

    private async Task RollAsync(RollDice message)
    {
        var sender = Sender;
        try
        {
            if (Expired(message)) return;
            if (message.Caller.Role is not (CampaignRole.Owner or CampaignRole.CoDm or CampaignRole.Player))
            {
                sender.Tell(new RollReply(RollRefusal.NotAllowed, null));
                return;
            }

            var result = message.NoDice
                ? new PoolResult(message.Pool, [], message.Pool.Bonus, 0)
                : _svc.Dice.Roll(message.Pool, message.Buffs);
            var id = await ActorWork.RunAsync(() => _svc.Logs.AddTableRollAsync(
                _campaignId, message.Caller.UserId, result, message.Payload, message.Label, message.Hidden));

            // Only a player's roll can be rerolled; their newer roll takes the place of the older one. A user who now
            // rolls as a DM has rolled again too, so the old allowance ends.
            if (_latest.Remove(message.Caller.UserId, out var older))
            {
                _allowed.Remove(older);
                _again.Remove(older);
            }
            if (message.Caller.Role == CampaignRole.Player && !message.NoDice && !message.Final)
            {
                _latest[message.Caller.UserId] = id;
                _again[id] = (message.Pool, message.Payload, message.Buffs);
            }

            _svc.Live.CampaignChanged(_campaignId, CampaignPart.Rolls, id);
            sender.Tell(new RollReply(RollRefusal.None, id, result));
        }
        catch (Exception ex)
        {
            LogFailed(_log, _campaignId, ex);
            sender.Tell(new Status.Failure(ex));
        }
    }

    private void Allow(AllowReroll message)
    {
        if (Expired(message)) return;
        if (!FightRules.IsDm(message.Caller))
        {
            Sender.Tell(new RollReply(RollRefusal.NotAllowed, null));
            return;
        }
        // Only a player's latest roll can be allowed: a DM's roll, an older one, or one from before a restart is not here.
        if (!_again.ContainsKey(message.EntryId))
        {
            Sender.Tell(new RollReply(RollRefusal.NoReroll, null));
            return;
        }

        _allowed.Add(message.EntryId);
        _svc.Live.CampaignChanged(_campaignId, CampaignPart.Rolls, message.EntryId);
        Sender.Tell(new RollReply(RollRefusal.None, message.EntryId));
    }

    private async Task RerollAsync(Reroll message)
    {
        var sender = Sender;
        try
        {
            if (Expired(message)) return;
            if (message.Caller.Role != CampaignRole.Player)
            {
                sender.Tell(new RollReply(RollRefusal.NotAllowed, null));
                return;
            }
            if (!_latest.TryGetValue(message.Caller.UserId, out var latest) || latest != message.EntryId
                || !_allowed.Contains(message.EntryId) || !_again.TryGetValue(message.EntryId, out var again))
            {
                sender.Tell(new RollReply(RollRefusal.NoReroll, null));
                return;
            }

            var result = _svc.Dice.Roll(again.Pool, again.Buffs);
            // No row changed: the DM deleted the entry meanwhile. Nothing to spend, nothing to announce.
            if (!await ActorWork.RunAsync(() => _svc.Logs.UpdateTableRollAsync(message.EntryId, _campaignId, result, again.Payload)))
            {
                sender.Tell(new RollReply(RollRefusal.NoReroll, null));
                return;
            }

            // The allowance is spent only once the new result is saved: a failed write leaves it for the next press.
            _allowed.Remove(message.EntryId);
            _svc.Live.CampaignChanged(_campaignId, CampaignPart.Rolls, message.EntryId);
            sender.Tell(new RollReply(RollRefusal.None, message.EntryId));
        }
        catch (Exception ex)
        {
            LogFailed(_log, _campaignId, ex);
            sender.Tell(new Status.Failure(ex));
        }
    }

    private bool Expired(object message)
    {
        if (!FightDeadline.Passed(message, _svc.Clock)) return false;
        LogExpired(_log, _campaignId, message.GetType().Name);
        return true;
    }

    [LoggerMessage(Level = LogLevel.Information, Message = "The rolls of campaign {CampaignId} dropped an expired {Kind} message")]
    private static partial void LogExpired(ILogger logger, long campaignId, string kind);

    [LoggerMessage(Level = LogLevel.Warning, Message = "The rolls of campaign {CampaignId} could not handle a message")]
    private static partial void LogFailed(ILogger logger, long campaignId, Exception ex);
}