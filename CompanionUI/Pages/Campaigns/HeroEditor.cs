using System.Text.Json;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Equipment;
using DndMcpAICsharpFun.Features.LevelUp;
using DndMcpAICsharpFun.Features.Resolution;

namespace DndMcpAICsharpFun.CompanionUI.Pages.Campaigns;

/// <summary>Everything made ready before the editor opens, so a copy that is no longer wanted changes nothing.</summary>
public sealed record EditorCopy(
    CharacterSheet Sheet, Func<string, MulticlassRules.MulticlassInfo?> Rules, IReadOnlyList<SpellOptionGroup> SpellGroups,
    IReadOnlyList<CatalogItem> Catalog, IReadOnlyList<string> ArmorOptions, IReadOnlyList<string> WeaponOptions,
    IReadOnlyList<string> ToolOptions);

/// <summary>
/// The copy of the sheet being edited, the lists the editor offers and the save prompt. <see cref="HeroPageModel"/> says
/// when it opens, saves and closes.
/// </summary>
public sealed class HeroEditor(IHeroPageSource source, ILogger log)
{
    private long _copies; // only the sheet the question was asked about takes the answer

    public CharacterSheet Sheet { get; private set; } = new();

    // The class data is being read; cold (minutes after a restart) it takes a while.
    public bool Opening { get; private set; }

    /// <summary>The multiclass rules of the edition's classes, from the class data in the books (empty when it can't be read).</summary>
    public Func<string, MulticlassRules.MulticlassInfo?> Rules { get; private set; } = _ => null;

    /// <summary>The spells the hero's classes can take.</summary>
    public IReadOnlyList<SpellOptionGroup> SpellGroups { get; private set; } = [];

    // The items of the edition for the equipment picker, and the proficiency choices derived from them.
    public IReadOnlyList<CatalogItem> Catalog { get; private set; } = [];
    public IReadOnlyList<string> ArmorOptions { get; private set; } = [];
    public IReadOnlyList<string> WeaponOptions { get; private set; } = [];
    public IReadOnlyList<string> ToolOptions { get; private set; } = [];

    // Attunement: the engine says whether the hero may attune to an item; the change is saved (and every bonus worked out) on Save.
    public string AttuneError { get; private set; } = "";

    public bool PromptOpen { get; private set; }
    public int SessionNumber { get; set; }
    public string SessionLabel { get; set; } = "";

    // The level-up engine manages this hero (it has a level history): what it computes is read-only while editing.
    public bool Managed => HandEditSync.IsEngineManaged(Sheet);

    // A practice hero the engine built (it has an origin): speed, initiative and armour class are worked out too.
    public bool BasicsManaged => IsBasicsManaged(Sheet);

    // What the app works out for the armour worn in the copy: the armour class (null while the catalog lacks the armour)
    // and Unarmored Movement. The fields hold that plus what was typed.
    private int? _wornArmorClass;
    private int _wornMovement;

    /// <summary>The armour or the shield changed: the armour class and speed fields move with what the app works out, so
    /// what was typed over them stays a difference, and a change of armour alone is no hand edit.</summary>
    public void FollowArmor()
    {
        if (!BasicsManaged) return;
        if (WornArmorClass(Sheet) is { } ac)
        {
            var shift = ac - _wornArmorClass;
            Sheet.ArmorClass = shift is { } by ? Sheet.ArmorClass + by : ac + Sheet.ArmorClassAdjustment;
            if (Sheet.Derived is { ArmorClass: { } recorded } d) d.ArmorClass = shift is { } s ? recorded + s : Sheet.ArmorClass;
            _wornArmorClass = ac;
        }
        var movement = WornMovement(Sheet);
        Sheet.Speed += movement - _wornMovement;
        if (Sheet.Derived is { Speed: { } speed } derived) derived.Speed = speed + movement - _wornMovement;
        _wornMovement = movement;
    }

    public IReadOnlyList<string> ArmorNames => BasicsManaged
        ? ValueBreakdown.ArmorOptions(Sheet.EquipmentNames, Sheet.WornArmor.ArmorName)
        : ArmorCatalog.Names;

    // A managed practice hero wears a shield only when one is in the equipment.
    public bool ShieldLocked => BasicsManaged && !Sheet.WornArmor.Shield && !ValueBreakdown.HasShield(Sheet.EquipmentNames);

    public void ShowPrompt() => PromptOpen = true;

    public void HidePrompt() => PromptOpen = false;

    public void AddFeature() => Sheet.Features.Add(new CharacterFeature());

    public void AddClass(DndVersion edition) =>
        Sheet.Classes.Add(new ClassLevel { Class = MulticlassRules.KnownClassesFor(edition)[0], Level = 1 });

    public void RemoveClass(int index) => Sheet.Classes.RemoveAt(index);

    /// <summary>The editor was left. The session number and label being typed stay.</summary>
    public void Close()
    {
        PromptOpen = false;
        AttuneError = "";
    }

    /// <summary>Another hero: an opening still running is no longer wanted.</summary>
    public void Forget()
    {
        Close();
        Opening = false;
        _copies++;
    }

    public void BeginOpening() => Opening = true;

    public void EndOpening() => Opening = false;

    public async Task<Func<string, MulticlassRules.MulticlassInfo?>> ReadRulesAsync(DndVersion edition, long heroId)
    {
        try
        {
            return await source.ClassRulesAsync(MulticlassRules.KnownClassesFor(edition), edition, CancellationToken.None);
        }
        catch (Exception ex)
        {
            log.LogWarning(ex, "Hero page: reading the class rules for hero {HeroId} failed", heroId);
            return _ => null;
        }
    }

    /// <summary>A copy of the saved sheet with what the editor offers for it.</summary>
    public async Task<EditorCopy> PrepareAsync(
        CharacterSheet? saved, Func<string, MulticlassRules.MulticlassInfo?> rules, DndVersion edition, long heroId)
    {
        var sheet = JsonSerializer.Deserialize<CharacterSheet>(JsonSerializer.Serialize(saved ?? new CharacterSheet()))!;
        sheet.WornArmor ??= new();
        if (IsBasicsManaged(sheet)) sheet.WornArmor.MagicBonus = 0; // read from the +N items instead
        await FillBreakdownsAsync(sheet, edition, heroId);
        await FillBasicsAsync(sheet, edition, heroId);
        IReadOnlyList<SpellOptionGroup> groups = [];
        try
        {
            groups = await SpellGroupsAsync(sheet, edition);
        }
        catch (Exception ex)
        {
            log.LogWarning(ex, "Hero page: reading the spell lists for hero {HeroId} failed", heroId);
        }
        IReadOnlyList<CatalogItem> catalog = [];
        try
        {
            catalog = await source.CatalogAsync(edition, CancellationToken.None);
        }
        catch (Exception ex)
        {
            log.LogWarning(ex, "Hero page: reading the equipment list for hero {HeroId} failed", heroId);
        }
        return new EditorCopy(sheet, rules, groups, catalog,
            ProficiencyOptions.Armor(catalog), ProficiencyOptions.Weapons(catalog), ProficiencyOptions.Tools(catalog));
    }

    public void Take(EditorCopy copy)
    {
        _copies++;
        Sheet = copy.Sheet;
        _wornArmorClass = WornArmorClass(Sheet);
        _wornMovement = WornMovement(Sheet);
        Rules = copy.Rules;
        SpellGroups = copy.SpellGroups;
        Catalog = copy.Catalog;
        ArmorOptions = copy.ArmorOptions;
        WeaponOptions = copy.WeaponOptions;
        ToolOptions = copy.ToolOptions;
    }

    public async Task ToggleAttuneAsync(string item, DndVersion edition)
    {
        AttuneError = "";
        var sheet = Sheet;
        bool Same(string a) => string.Equals(a.Trim(), item.Trim(), StringComparison.OrdinalIgnoreCase);
        if (sheet.AttunedItems.Any(Same))
        {
            sheet.AttunedItems.RemoveAll(Same);
            return;
        }
        var copy = _copies;
        var error = await source.AttuneErrorAsync(sheet, item, edition, CancellationToken.None);
        if (copy != _copies) return;
        if (error is not null) AttuneError = error;
        else sheet.AttunedItems.Add(item.Trim());
    }

    /// <summary>
    /// The sheet as it is to be saved, against the saved one. A practice hero's equipment and attunement change here, so
    /// every worked-out value (magic item bonuses included) is recomputed before the snapshot is saved.
    /// </summary>
    public async Task<CharacterSheet> FinishAsync(CharacterSheet? saved, DndVersion edition)
    {
        var copy = _copies;
        var sheet = Sheet;
        // Classes, subclasses and levels of a hero with a level history are the history itself: kept as saved.
        HandEditSync.LockClasses(sheet, saved);
        if (!IsBasicsManaged(sheet)) return sheet;
        // An engine-managed hero's magic bonus comes from the +N items, never from the typed field.
        sheet.WornArmor.MagicBonus = 0;
        FollowArmor();
        var recomputed = await source.RecomputeAsync(sheet, edition, CancellationToken.None);
        if (copy == _copies) Sheet = recomputed;
        return recomputed;
    }

    private static bool IsBasicsManaged(CharacterSheet sheet) =>
        HandEditSync.IsEngineManaged(sheet) && sheet.Origin is not null;

    // Magic items the last replay found add their armour class bonus on top; their names are written again on Save.
    private static int? WornArmorClass(CharacterSheet sheet) => ValueBreakdown.ArmorClassFor(sheet) is { } worn
        ? worn + (sheet.Derived?.ItemArmorClass ?? 0)
        : null;

    private static int WornMovement(CharacterSheet sheet) =>
        SheetNumberRules.UnarmoredMovement(sheet, sheet.Derived?.UnarmoredMovement ?? 0);

    // A hero saved before the app recorded these numbers: show what it works out now (nothing is saved) and measure what
    // is typed against that, so an older number is never taken for a hand edit.
    private async Task FillBasicsAsync(CharacterSheet sheet, DndVersion edition, long heroId)
    {
        if (!IsBasicsManaged(sheet) || sheet.Derived is not { Initiative: null } derived) return;
        try
        {
            var worked = await source.RecomputeAsync(sheet, edition, CancellationToken.None);
            if (worked.Derived is { Initiative: not null } now)
            {
                (sheet.ArmorClass, sheet.Speed, sheet.Initiative) = (worked.ArmorClass, worked.Speed, worked.Initiative);
                (derived.ArmorClass, derived.Speed, derived.Initiative) = (now.ArmorClass, now.Speed, now.Initiative);
                derived.UnarmoredMovement = now.UnarmoredMovement;
                derived.ItemArmorClass = now.ItemArmorClass;
                derived.Breakdowns = now.Breakdowns;
                return;
            }
        }
        catch (Exception ex)
        {
            log.LogWarning(ex, "Hero page: working out the numbers of hero {HeroId} failed", heroId);
        }
        sheet.ArmorClass = WornArmorClass(sheet) ?? sheet.ArmorClass;
        (derived.ArmorClass, derived.Speed, derived.Initiative) = (sheet.ArmorClass, sheet.Speed, sheet.Initiative);
    }

    // A hero saved before the engine wrote its breakdown texts: replay a copy (nothing is saved) and take the texts only
    // when the replay gives the very same numbers.
    private async Task FillBreakdownsAsync(CharacterSheet sheet, DndVersion edition, long heroId)
    {
        if (!HandEditSync.IsEngineManaged(sheet) || sheet.Derived?.Breakdowns is { Count: > 0 }) return;
        try
        {
            var replayed = (await source.ReplayAsync(sheet, edition, CancellationToken.None)).Sheet;
            if (replayed.MaxHitPoints != sheet.MaxHitPoints || replayed.Strength != sheet.Strength
                || replayed.Dexterity != sheet.Dexterity || replayed.Constitution != sheet.Constitution
                || replayed.Intelligence != sheet.Intelligence || replayed.Wisdom != sheet.Wisdom
                || replayed.Charisma != sheet.Charisma || replayed.Derived is null) return;
            sheet.Derived ??= new();
            sheet.Derived.Breakdowns = replayed.Derived.Breakdowns;
        }
        catch (Exception ex)
        {
            // no breakdown texts: the short lines show instead
            log.LogWarning(ex, "Hero page: replaying hero {HeroId} for its breakdown texts failed", heroId);
        }
    }

    // Cantrips and each spell level the hero has a slot for, per class of the sheet; sorted by name.
    private async Task<IReadOnlyList<SpellOptionGroup>> SpellGroupsAsync(CharacterSheet sheet, DndVersion edition)
    {
        var classes = sheet.Classes.Select(c => c.Class).Where(c => !string.IsNullOrWhiteSpace(c))
            .Distinct(StringComparer.OrdinalIgnoreCase).ToList();
        var groups = new List<SpellOptionGroup>();
        for (var level = 0; level <= 9; level++)
        {
            if (level > 0 && sheet.SpellSlots[level - 1] <= 0) continue;
            var lists = await Task.WhenAll(classes.Select(c => source.SpellOptionsAsync(
                level == 0 ? ChoiceListKind.Cantrip : ChoiceListKind.Spell, c, level, edition, CancellationToken.None)));
            var names = lists.SelectMany(l => l).Select(o => o.Name).Distinct(StringComparer.OrdinalIgnoreCase)
                .Order(StringComparer.OrdinalIgnoreCase).ToList();
            if (names.Count > 0)
                groups.Add(new(level == 0 ? "Cantrips" : $"Level {level}", names));
        }
        return groups;
    }
}
