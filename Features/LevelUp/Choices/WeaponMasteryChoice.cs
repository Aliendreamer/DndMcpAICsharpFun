using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.CharacterAdvice;
using DndMcpAICsharpFun.Features.Equipment;
using DndMcpAICsharpFun.Features.Resolution;

namespace DndMcpAICsharpFun.Features.LevelUp.Choices;

/// <summary>2024 Weapon Mastery. The class table's column says how many kinds are known (the new ones are picked at this
/// level). Without the column the pick is asked for on the level whose features name it, and the feature's text says how
/// many.</summary>
internal sealed class WeaponMasteryChoice(IEquipmentCatalog? equipment, ILogger? log) : ILevelChoice
{
    private const string Feature = "Weapon Mastery";
    private const string FeaturePrefix = "Weapon Mastery: ";

    public string Key => ChoiceKeys.WeaponMastery;

    public async Task<ChoiceOffer> OfferAsync(LevelChoiceContext ctx, CancellationToken ct)
    {
        if (ctx.Edition != DndVersion.Edition2024) return ChoiceOffer.None;
        var diff = ctx.Diff(r => r.WeaponMastery);
        // The class's own features only, not those of a subclass picked in this level.
        var named = ctx.Delta.FeaturesGained.Any(f => f.Name.Contains(Feature, StringComparison.OrdinalIgnoreCase));
        var hasColumn = ctx.Class.Table.Any(r => r.WeaponMastery is not null);
        if (diff <= 0 && !(named && !hasColumn)) return ChoiceOffer.None;

        var weapons = await OptionsAsync(ctx, ct);
        var kinds = hasColumn ? diff
            : WeaponMasteryOptions.KindsIn(WeaponMasteryOptions.FeatureText(ctx.Class.Fields.Entries, Feature)) ?? 1;
        // A catalog that is down must not block the level: with no list the pick is typed.
        var choice = new StepChoice(
            Key, OpenChoiceKind.ClassSpecific, Feature, Math.Max(1, kinds), weapons, weapons.Count == 0, [.. Known(ctx.Sheet)]);
        return new ChoiceOffer(choice, []);
    }

    public string? Refuse(StepChoice choice, string answer) =>
        PickRules.Refuse(choice, answer, name => $"{name} is already on the hero; pick another.");

    public Task ApplyAsync(ApplyContext ctx, StepChoice choice, string answer, CancellationToken ct)
    {
        foreach (var s in SheetEdits.Split(answer)) SheetEdits.AddFeature(ctx.Sheet, $"{FeaturePrefix}{s}", ctx.Source);
        return Task.CompletedTask;
    }

    private static IEnumerable<string> Known(CharacterSheet sheet) =>
        sheet.Features.Where(f => f.Name.StartsWith(FeaturePrefix, StringComparison.OrdinalIgnoreCase))
            .Select(f => f.Name[FeaturePrefix.Length..].Trim());

    // The weapons of the edition's catalog that have a mastery property and that the class is proficient with, less the
    // masteries the hero already has. The data has no per-class mastery list (the Barbarian's melee-only and the Rogue's
    // finesse/light limits are prose), so those limits are not applied. An unavailable catalog gives an empty list.
    private async Task<IReadOnlyList<CitedOption>> OptionsAsync(LevelChoiceContext ctx, CancellationToken ct)
    {
        if (equipment is null) return [];
        try
        {
            var items = await equipment.GetAsync(ctx.Edition, ct);
            return [.. WeaponMasteryOptions.For(
                    items, ctx.Class.Fields.StartingProficiencies,
                    WeaponMasteryOptions.FeatureText(ctx.Class.Fields.Entries, Feature), Known(ctx.Sheet))
                .Select(n => new CitedOption(n, n, ""))];
        }
        catch (Exception ex)
        {
            log?.LogError(ex, "Loading the weapon mastery list for {Class} failed", ctx.Class.Name);
            return [];
        }
    }
}
