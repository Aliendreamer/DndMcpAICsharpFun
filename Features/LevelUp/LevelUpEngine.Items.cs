using DndMcpAICsharpFun.Domain;

namespace DndMcpAICsharpFun.Features.LevelUp;

/// <summary>The magic item bonuses of a practice hero: every equipment item is looked up in the books; an item that needs
/// attunement counts only while the hero is attuned to it (<see cref="CharacterSheet.AttunementLimit"/> items at most). The bonuses come from the item records,
/// never from a table in code.</summary>
public sealed partial class LevelUpEngine
{
    /// <summary>What items did to one ability score: the plain additions, the "becomes N" item that won, the score before.</summary>
    internal sealed record AbilityItemEffect(
        int Before, int After, IReadOnlyList<(string Item, int Amount)> Adds, (string Item, int Value)? Set);

    private static readonly string[] AbilityKeys = ["STR", "DEX", "CON", "INT", "WIS", "CHA"];

    private static bool SameName(string a, string b) => string.Equals(a.Trim(), b.Trim(), StringComparison.OrdinalIgnoreCase);

    // The level history names the classes even before a replay has rebuilt Classes; a hand-typed sheet has only Classes.
    private static IEnumerable<string> HeroClasses(CharacterSheet w) =>
        w.LevelHistory.Select(s => s.Class).Concat(w.Classes.Select(c => c.Class)).Distinct(StringComparer.OrdinalIgnoreCase);

    // A hero with a spellcasting ability casts spells (a full caster, or a third caster such as an Eldritch Knight).
    private static bool IsSpellcaster(CharacterSheet w) => !string.IsNullOrWhiteSpace(w.SpellcastingAbility);

    // The item in this edition's books, else the other edition's (a 2014 hero may carry a 2024-only item, and the reverse).
    private async Task<MagicItemBonuses?> LookupItemAsync(string name, DndVersion edition, CancellationToken ct)
    {
        var other = edition == DndVersion.Edition2024 ? DndVersion.Edition2014 : DndVersion.Edition2024;
        return await data.GetMagicItemAsync(name, edition, ct) ?? await data.GetMagicItemAsync(name, other, ct);
    }

    /// <summary>The items whose bonuses count now. Rewrites <c>AttunedItems</c> to the names that stand: attunement to an item
    /// that is gone from the equipment, or that needs none, is dropped, and a fourth attunement is left out with a warning.</summary>
    private async Task<List<MagicItemBonuses>> ResolveItemsAsync(
        CharacterSheet w, DndVersion edition, List<string> warnings, CancellationToken ct)
    {
        var names = w.Equipment.Select(e => e.Trim()).Where(e => e.Length > 0).Distinct(StringComparer.OrdinalIgnoreCase).ToList();
        var found = new Dictionary<string, MagicItemBonuses>(StringComparer.OrdinalIgnoreCase);
        foreach (var name in names)
            if (await LookupItemAsync(name, edition, ct) is { } bonuses) found[name] = bonuses;

        var attuned = new List<string>();
        foreach (var raw in w.AttunedItems)
        {
            var owned = names.FirstOrDefault(n => SameName(n, raw));
            if (owned is null || attuned.Any(a => SameName(a, owned))) continue;
            if (found.TryGetValue(owned, out var item) && !item.RequiresAttunement)
            {
                warnings.Add($"{owned} does not need attunement.");
                continue;
            }
            if (item?.AttuneRestriction(HeroClasses(w), IsSpellcaster(w)) is { } restriction)
            {
                warnings.Add($"{restriction} It is not attuned.");
                continue;
            }
            var limit = w.AttunementLimit(edition);
            if (attuned.Count >= limit)
            {
                warnings.Add($"{owned} is not attuned: a hero can be attuned to {limit} items at most.");
                continue;
            }
            attuned.Add(owned);
        }
        w.AttunedItems = attuned;

        return [.. found.Values.Where(i => i.HasEffect && (!i.RequiresAttunement || attuned.Any(a => SameName(a, i.Name))))];
    }

    private static int GetScore(CharacterSheet w, string key) => key switch
    {
        "STR" => w.Strength, "DEX" => w.Dexterity, "CON" => w.Constitution,
        "INT" => w.Intelligence, "WIS" => w.Wisdom, _ => w.Charisma,
    };

    private static void SetScore(CharacterSheet w, string key, int value)
    {
        switch (key)
        {
            case "STR": w.Strength = value; break;
            case "DEX": w.Dexterity = value; break;
            case "CON": w.Constitution = value; break;
            case "INT": w.Intelligence = value; break;
            case "WIS": w.Wisdom = value; break;
            default: w.Charisma = value; break;
        }
    }

    /// <summary>Applies the items' ability scores: plain additions first (capped at 20, or at the cap the item names), then the
    /// "becomes N" items, which only ever raise a score. Returns what changed, by ability key.</summary>
    private static Dictionary<string, AbilityItemEffect> ApplyItemAbilities(CharacterSheet w, IReadOnlyList<MagicItemBonuses> items)
    {
        var result = new Dictionary<string, AbilityItemEffect>();
        foreach (var key in AbilityKeys)
        {
            var before = GetScore(w, key);
            var adding = items.Where(i => i.AbilityAdds.ContainsKey(key)).ToList();
            var adds = adding.Select(i => (i.Name, i.AbilityAdds[key])).ToList();
            var cap = adding.Select(i => i.AbilityMax).Append(20).Max();
            var afterAdds = adds.Count == 0 ? before : Math.Max(before, Math.Min(cap, before + adds.Sum(a => a.Item2)));

            (string Item, int Value)? set = items.Where(i => i.AbilitySets.ContainsKey(key))
                .Select(i => ((string Item, int Value)?)(i.Name, i.AbilitySets[key])).OrderByDescending(s => s!.Value.Value).FirstOrDefault();
            var after = set is { } s && s.Value > afterAdds ? s.Value : afterAdds;
            if (after == before) continue;

            SetScore(w, key, after);
            result[key] = new AbilityItemEffect(before, after, adds, set);
        }
        return result;
    }

    // Spell save DC and spell attack: the items add to what the casting ability and proficiency give (a hero who casts nothing has none).
    private static void ApplyItemSpellStats(CharacterSheet w, IReadOnlyList<MagicItemBonuses> items)
    {
        if (string.IsNullOrEmpty(w.SpellcastingAbility)) return;
        w.SpellSaveDC += items.Sum(i => i.SpellSaveDc);
        w.SpellAttackBonus += items.Sum(i => i.SpellAttack);
    }

    private static List<(string Item, int Amount)> Contributions(IEnumerable<MagicItemBonuses> items, Func<MagicItemBonuses, int> amount) =>
        [.. items.Select(i => (i.Name, amount(i))).Where(c => c.Item2 != 0)];

    // Static first (a higher walking speed), then additions, then multipliers: the order the breakdown text reads in.
    private static int ApplyItemSpeed(int baseSpeed, IReadOnlyList<MagicItemBonuses> items)
    {
        var speed = baseSpeed;
        foreach (var i in items.Where(i => i.WalkSet is not null))
            speed = Math.Max(speed, i.WalkSet!.Value);
        speed += items.Sum(i => i.WalkAdd);
        foreach (var i in items.Where(i => i.WalkMultiply > 1))
            speed *= i.WalkMultiply;
        return speed;
    }

    // The ⓘ texts the replay records for the values items changed (a text is kept only when its parts add up).
    private static void RecordItemTexts(CharacterSheet w, IReadOnlyList<MagicItemBonuses> items, Dictionary<string, string> breakdowns)
    {
        if (!string.IsNullOrEmpty(w.SpellcastingAbility))
        {
            if (Contributions(items, i => i.SpellSaveDc) is { Count: > 0 } dc && ValueBreakdown.SaveDcText(w, dc) is { } dcText)
                breakdowns["saveDc"] = dcText;
            if (Contributions(items, i => i.SpellAttack) is { Count: > 0 } attack && ValueBreakdown.SpellAttackText(w, attack) is { } attackText)
                breakdowns["spellAttack"] = attackText;
        }
    }

    /// <summary>Why the hero cannot attune to <paramref name="item"/> now (not carried, not a magic item on file, needs no
    /// attunement, or already attuned to three items); null when it can. An item the hero is attuned to already is fine.</summary>
    public async Task<string?> AttuneErrorAsync(CharacterSheet sheet, string item, DndVersion edition, CancellationToken ct)
    {
        var owned = sheet.Equipment.FirstOrDefault(e => SameName(e, item));
        if (owned is null) return $"{item.Trim()} is not in the equipment.";
        if (sheet.AttunedItems.Any(a => SameName(a, owned))) return null;
        var bonuses = await LookupItemAsync(owned.Trim(), edition, ct);
        if (bonuses is null) return $"{owned.Trim()} is not a magic item in the books on file.";
        if (!bonuses.RequiresAttunement) return $"{owned.Trim()} does not need attunement.";
        if (bonuses.AttuneRestriction(HeroClasses(sheet), IsSpellcaster(sheet)) is { } restriction) return restriction;
        var standing = sheet.AttunedItems.Count(a => sheet.Equipment.Any(e => SameName(e, a)));
        var limit = sheet.AttunementLimit(edition);
        return standing >= limit ? $"The hero is already attuned to {limit} items; end one attunement first." : null;
    }

    /// <summary>Attunes the hero to (or releases it from) an equipment item and replays. A refused attunement throws
    /// <see cref="ArgumentException"/> with the reason.</summary>
    public async Task<ReplayResult> AttuneAsync(
        CharacterSheet sheet, string item, bool attuned, DndVersion edition, CancellationToken ct)
    {
        var w = Clone(sheet);
        if (attuned)
        {
            if (await AttuneErrorAsync(w, item, edition, ct) is { } error) throw new ArgumentException(error, nameof(item));
            var owned = w.Equipment.First(e => SameName(e, item)).Trim();
            if (!w.AttunedItems.Any(a => SameName(a, owned))) w.AttunedItems.Add(owned);
        }
        else w.AttunedItems.RemoveAll(a => SameName(a, item));
        return await ReplayAsync(w, edition, ct);
    }
}
