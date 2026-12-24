using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Campaigns.State;

namespace DndMcpAICsharpFun.Features.Campaigns.Rests;

/// <summary>What a hero's rest buttons and dialogs show. <see cref="StateStamp"/> is handed back to a long rest.</summary>
public sealed record HeroRestRead(
    OpenShortRest? Open, DateTime? LastLongRestAt, DateTime StateStamp, int HitDiceBack, DndVersion Edition,
    RestGains LongPreview, RestGains ShortPreview, RestRefusal LongRefusal, RestRefusal ShortRefusal,
    IReadOnlyList<SlotChoice> SlotChoices, IReadOnlyList<PointChoice> PointChoices, ExtraDieChoice? ExtraDie);

internal static class RestReads
{
    public static HeroRestRead Of(
        HeroInfo hero, HeroState state, HeroBooks books, bool inFight, LongRestOptions options,
        ExtraDieChoice? extraDie)
    {
        var longRest = RestRules.Long(hero.Sheet, state, books, hero.Edition, options);
        // What finishing would give, also before a rest is started.
        var open = HeroStateRules.Copy(state);
        open.ShortRest ??= new OpenShortRest(default, [], null);
        var shortRest = RestRules.FinishShort(hero.Sheet, open, books, hero.Edition, new ShortRestOptions(), 0, 0);
        var shortRefusal = state.ShortRest is null
            ? RestRules.CanStart(RestKind.Short, HeroStateRules.Read(hero.Sheet, state, books), hero.Edition)
            : shortRest.Refusal;

        // Why no rest at all, whatever the rules would give.
        RestRefusal? closed = hero.Standing == HeroStanding.Dead ? RestRefusal.MarkedDead
            : inFight ? RestRefusal.InFight
            : null;

        return new HeroRestRead(
            state.ShortRest, state.LastLongRestAt, state.UpdatedAt,
            RestRules.HitDiceBack(hero.Sheet, state, books, hero.Edition), hero.Edition,
            longRest.Gains, shortRest.Gains,
            closed ?? longRest.Refusal,
            closed ?? shortRefusal,
            RestRules.SlotChoices(hero.Sheet, state, books), RestRules.PointChoices(hero.Sheet, state, books), extraDie);
    }
}
