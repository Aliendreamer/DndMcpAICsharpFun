using DndMcpAICsharpFun.Features.Campaigns;
using DndMcpAICsharpFun.Features.Dice;

namespace DndMcpAICsharpFun.Features.Combat.Live;

/// <summary>A message for the table's rolls actor. <see cref="TableActor"/> hands it on before any fight logic.</summary>
public interface IRollMessage : ITableMessage
{
}

/// <summary>One roll. The pool, the bonus and the log text were made and checked by <c>RollService</c>; the actor
/// rolls the faces itself. <paramref name="NoDice"/> is an automatic failure: nothing is rolled. A roll that is
/// <paramref name="Final"/> can never be rerolled (a death save), and a <paramref name="Hidden"/> one is the DMs' only.
/// Answers <see cref="RollReply"/>.</summary>
public sealed record RollDice(
    long CampaignId, FightCaller Caller, DicePool Pool, RollLogPayload Payload, string Label,
    DateTimeOffset? Deadline = null, IReadOnlyList<RollBuff>? Buffs = null, bool NoDice = false, bool Final = false,
    bool Hidden = false) : IRollMessage, IExpiring;

/// <summary>The DM lets a player roll their latest roll again, once. Answers <see cref="RollReply"/>.</summary>
public sealed record AllowReroll(long CampaignId, FightCaller Caller, long EntryId, DateTimeOffset? Deadline = null)
    : IRollMessage, IExpiring;

/// <summary>A player uses an allowance on their latest roll. Answers <see cref="RollReply"/>.</summary>
public sealed record Reroll(long CampaignId, FightCaller Caller, long EntryId, DateTimeOffset? Deadline = null)
    : IRollMessage, IExpiring;

/// <summary>Which rolls have an unused allowance right now. Answers <see cref="RerollsReply"/>.</summary>
public sealed record GetRerolls(long CampaignId) : IRollMessage;

/// <summary><paramref name="Result"/> is what a <see cref="RollDice"/> rolled.</summary>
public sealed record RollReply(RollRefusal Refusal, long? EntryId, PoolResult? Result = null);

/// <summary>The entries with an unused allowance, and the entries the DM can still allow (the actor's latest player rolls).</summary>
public sealed record RerollsReply(IReadOnlySet<long> Allowed, IReadOnlySet<long> Allowable);