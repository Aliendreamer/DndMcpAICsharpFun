using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Campaigns.State;

namespace DndMcpAICsharpFun.Features.Campaigns.Rests;

/// <summary>What a hero's rest buttons and dialogs show. <see cref="StateStamp"/> is handed back to a long rest.</summary>
public sealed record HeroRestRead(
    OpenShortRest? Open, DateTime? LastLongRestAt, DateTime StateStamp, int HitDiceBack, DndVersion Edition,
    RestGains LongPreview, RestGains ShortPreview, RestRefusal LongRefusal, RestRefusal ShortRefusal);

internal static class RestReads
{
    public static HeroRestRead Of(
        HeroInfo hero, HeroState state, IReadOnlyDictionary<string, int?> dice, bool inFight, LongRestOptions options)
    {
        var longRest = RestRules.Long(hero.Sheet, state, dice, hero.Edition, options);
        // What finishing would give, also before a rest is started.
        var open = HeroStateRules.Copy(state);
        open.ShortRest ??= new OpenShortRest(default, [], null);
        var shortRest = RestRules.FinishShort(hero.Sheet, open, dice);
        var shortRefusal = state.ShortRest is null
            ? RestRules.CanStart(RestKind.Short, HeroStateRules.Read(hero.Sheet, state, dice), hero.Edition)
            : shortRest.Refusal;

        return new HeroRestRead(
            state.ShortRest, state.LastLongRestAt, state.UpdatedAt,
            RestRules.HitDiceBack(hero.Sheet, state, dice, hero.Edition), hero.Edition,
            longRest.Gains, shortRest.Gains,
            inFight ? RestRefusal.InFight : longRest.Refusal,
            inFight ? RestRefusal.InFight : shortRefusal);
    }
}
