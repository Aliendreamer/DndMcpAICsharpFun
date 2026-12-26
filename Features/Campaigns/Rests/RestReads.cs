using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Campaigns.State;
using DndMcpAICsharpFun.Features.Resolution;

namespace DndMcpAICsharpFun.Features.Campaigns.Rests;

/// <summary>What a hero's rest buttons and dialogs show. <see cref="StateStamp"/> is handed back to a long rest.</summary>
public sealed record HeroRestRead(
    OpenShortRest? Open, DateTime? LastLongRestAt, DateTime StateStamp, int HitDiceBack, DndVersion Edition,
    RestGains LongPreview, RestGains ShortPreview, RestRefusal LongRefusal, RestRefusal ShortRefusal,
    IReadOnlyList<SlotChoice> SlotChoices, IReadOnlyList<PointChoice> PointChoices, ExtraDieChoice? ExtraDie)
{
    /// <summary>Whether "Rested in the Bastion" changes anything for a long or a short rest, so is worth asking.
    /// </summary>
    public bool BastionGivesLong { get; init; }

    public bool BastionGivesShort { get; init; }

    /// <summary><see cref="LongPreview"/> and <see cref="ShortPreview"/> of a hero that rests in its Bastion.</summary>
    public RestGains? LongThere { get; init; }

    public RestGains? ShortThere { get; init; }
}

internal static class RestReads
{
    public static HeroRestRead Of(
        HeroInfo hero, HeroState state, HeroBooks books, bool inFight, LongRestOptions options,
        ExtraDieChoice? extraDie)
    {
        bool Matters(RestKind kind) => BoonRules.RestingThereMatters(
            kind, state, books.Bonuses ?? BastionBonusBook.Empty, books.Day, hero.Sheet.Level, books.Facilities);

        // Everything here is shown to the caller, so it is worked out from the sheet the caller may see.
        var sheet = hero.Seen;
        var longRest = RestRules.Long(sheet, state, books, hero.Edition, options);
        // What finishing would give, also before a rest is started.
        var open = HeroStateRules.Copy(state);
        open.ShortRest ??= new OpenShortRest(default, [], null);
        var shortRest = RestRules.FinishShort(sheet, open, books, hero.Edition, new ShortRestOptions(), 0, 0);
        var shortRefusal = state.ShortRest is null
            ? RestRules.CanStart(RestKind.Short, HeroStateRules.Read(sheet, state, books), hero.Edition)
            : shortRest.Refusal;

        // Why no rest at all, whatever the rules would give.
        RestRefusal? closed = hero.Standing == HeroStanding.Dead ? RestRefusal.MarkedDead
            : inFight ? RestRefusal.InFight
            : null;

        return new HeroRestRead(
            state.ShortRest, state.LastLongRestAt, state.UpdatedAt,
            RestRules.HitDiceBack(sheet, state, books, hero.Edition), hero.Edition,
            longRest.Gains, shortRest.Gains,
            closed ?? longRest.Refusal,
            closed ?? shortRefusal,
            RestRules.SlotChoices(sheet, state, books), RestRules.PointChoices(sheet, state, books), extraDie)
        {
            BastionGivesLong = Matters(RestKind.Long),
            BastionGivesShort = Matters(RestKind.Short),
            LongThere = RestRules.Long(sheet, state, books, hero.Edition, options with { InBastion = true }).Gains,
            ShortThere = RestRules.FinishShort(
                sheet, open, books, hero.Edition, new ShortRestOptions(InBastion: true), 0, 0).Gains,
        };
    }
}