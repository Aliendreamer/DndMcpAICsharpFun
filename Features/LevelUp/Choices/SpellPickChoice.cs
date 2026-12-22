using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.CharacterAdvice;
using DndMcpAICsharpFun.Features.Resolution;

namespace DndMcpAICsharpFun.Features.LevelUp.Choices;

/// <summary>A pick of spells that go on the hero's list.</summary>
internal abstract class SpellPickChoice(string key) : ILevelChoice
{
    public string Key => key;

    public abstract Task<ChoiceOffer> OfferAsync(LevelChoiceContext ctx, CancellationToken ct);

    protected StepChoice Choice(LevelChoiceContext ctx, string label, int count, IReadOnlyList<CitedOption> options) =>
        new(key, OpenChoiceKind.Spells, label, count, options, options.Count == 0, [.. ctx.Sheet.SpellsKnown]);

    public string? Refuse(StepChoice choice, string answer) =>
        PickRules.Refuse(choice, answer, name => $"{name} is already known; pick another.");

    public Task ApplyAsync(ApplyContext ctx, StepChoice choice, string answer, CancellationToken ct)
    {
        foreach (var s in SheetEdits.Split(answer)) SheetEdits.AddUnique(ctx.Sheet.SpellsKnown, s);
        return Task.CompletedTask;
    }
}

internal sealed class CantripsChoice() : SpellPickChoice(ChoiceKeys.Cantrips)
{
    public override async Task<ChoiceOffer> OfferAsync(LevelChoiceContext ctx, CancellationToken ct)
    {
        // The 5etools cantrip count of Arcane Trickster excludes Mage Hand (both editions): picks are the data count.
        var count = ctx.SpellsFromSubclass
            ? (ctx.SubclassTable?.CantripsKnown(ctx.ClassLevel) ?? 0) - (ctx.SubclassTable?.CantripsKnown(ctx.ClassLevel - 1) ?? 0)
            : ctx.Diff(r => r.Cantrips);
        if (count <= 0) return ChoiceOffer.None;
        var options = await ctx.OptionsAsync(ChoiceListKind.Cantrip, ct, listClass: ctx.SpellListClass);
        return new ChoiceOffer(Choice(ctx, $"New cantrips ({count})", count, options), []);
    }
}

/// <summary>Also says where a subclass's cantrip and spell counts come from, and when they are not on file.</summary>
internal sealed class SpellsChoice() : SpellPickChoice(ChoiceKeys.Spells)
{
    private static readonly HashSet<string> PreparedCasters2024 =
        new(["Bard", "Ranger", "Sorcerer", "Warlock"], StringComparer.OrdinalIgnoreCase);

    public override async Task<ChoiceOffer> OfferAsync(LevelChoiceContext ctx, CancellationToken ct)
    {
        List<ChoiceNote> notes = [];
        var count = Count(ctx, notes);
        if (count <= 0) return new ChoiceOffer(null, notes);
        var highest = Math.Max(1, ctx.HighestSpellLevel);
        var all = new List<CitedOption>();
        var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        for (var level = 1; level <= highest; level++)
            foreach (var option in await ctx.OptionsAsync(ChoiceListKind.Spell, ct, level, ctx.SpellListClass))
                if (seen.Add(option.Id)) all.Add(option);
        return new ChoiceOffer(Choice(ctx, $"New spells ({count})", count, all), notes);
    }

    private static int Count(LevelChoiceContext ctx, List<ChoiceNote> notes)
    {
        var className = ctx.ClassName;
        if (ctx.SpellsFromSubclass)
        {
            var subclass = ctx.CasterClass.Subclass;
            if (ctx.SubclassTable is not { } table)
            {
                notes.Add(new ChoiceNote($"The {subclass} cantrip and spell counts are not on file; none are offered", false));
                return 0;
            }
            notes.Add(new ChoiceNote($"Counts from the {table.Source} {subclass} table", true));
            if (SubclassSpellTable.SchoolNote(subclass, ctx.Edition) is { } school)
                notes.Add(new ChoiceNote(school, true));
            return table.SpellsKnown(ctx.ClassLevel) - table.SpellsKnown(ctx.ClassLevel - 1);
        }
        if (!ctx.IsCaster) return 0;

        var count = 0;
        if (string.Equals(className, "Wizard", StringComparison.OrdinalIgnoreCase))
            count = ctx.ClassLevel == 1 ? 6 : 2;
        else if (!LevelUpEngine.NoPickCasters.Contains(className))
            count = ctx.Edition == DndVersion.Edition2024
                ? PreparedCasters2024.Contains(className) ? ctx.Diff(r => r.Prepared) : 0
                : ctx.Diff(r => r.SpellsKnown);
        if (ctx.Class.Table.Count == 0)
            notes.Add(new ChoiceNote($"The {className} progression table is not on file; cantrip and spell counts are not offered", false));
        return count;
    }
}

internal sealed class MysticArcanumChoice() : SpellPickChoice(ChoiceKeys.MysticArcanum)
{
    public override async Task<ChoiceOffer> OfferAsync(LevelChoiceContext ctx, CancellationToken ct)
    {
        if (MysticArcanum.SpellLevelAt(ctx.ClassName, ctx.ClassLevel) is not { } spellLevel) return ChoiceOffer.None;
        var options = await ctx.OptionsAsync(ChoiceListKind.Spell, ct, spellLevel);
        return new ChoiceOffer(Choice(ctx, $"Mystic Arcanum: one level-{spellLevel} spell", 1, options), []);
    }
}
