using System.Text.Json;
using System.Text.RegularExpressions;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.CharacterAdvice;
using DndMcpAICsharpFun.Features.Resolution;

namespace DndMcpAICsharpFun.Features.LevelUp;

/// <summary>
/// The deterministic level-up engine: plans one step (the due choices with cited options) and replays a level
/// history into a sheet. No language model; every option comes from <see cref="IClassDataSource"/>. Replay is pure:
/// it returns a new sheet and never touches the input or any store.
/// </summary>
public sealed partial class LevelUpEngine(
    IClassDataSource data, LevelUpPlanner planner, DndMcpAICsharpFun.Features.Equipment.IEquipmentCatalog? equipment = null,
    ILogger<LevelUpEngine>? log = null)
{
    public const int MaxLevel = 20;

    private static readonly HashSet<string> ClassSpecificKeys =
        new(["fightingStyle", "maneuvers", "metamagic", "invocations", "weaponMastery"], StringComparer.Ordinal);
    private static readonly HashSet<string> PreparedCasters2024 =
        new(["Bard", "Ranger", "Sorcerer", "Warlock"], StringComparer.OrdinalIgnoreCase);
    internal static readonly HashSet<string> NoPickCasters =
        new(["Cleric", "Druid", "Paladin", "Artificer"], StringComparer.OrdinalIgnoreCase);

    [GeneratedRegex(@"^(STR|DEX|CON|INT|WIS|CHA)\s*\+\s*(\d)$", RegexOptions.IgnoreCase)]
    private static partial Regex IncreaseRegex();

    /// <param name="Informational">Plan notes that only explain a count; replay does not repeat them as warnings.</param>
    private sealed record PlanContext(StepPlan Plan, ClassData? Data, int Faces, IReadOnlySet<string>? Informational = null);

    /// <param name="Cap">The highest score this increase can reach.</param>
    private sealed record AbilityIncrease(string Key, int Amount, int Cap, string Source = "");

    private const int ScoreCap = 20;
    private const int EpicBoonCap = 30;

    // The level 20 class features that raise two scores by 4. PHB 2014 Primal Champion: "Your maximum for those scores
    // is now 24"; PHB 2024 Primal Champion and Body and Mind: "to a maximum of 25".
    private static IEnumerable<AbilityIncrease> Capstone(string feature, DndVersion edition)
    {
        var cap = edition == DndVersion.Edition2024 ? 25 : 24;
        string[] keys = feature switch
        {
            "Primal Champion" => ["STR", "CON"],
            "Body and Mind" when edition == DndVersion.Edition2024 => ["DEX", "WIS"],
            _ => [],
        };
        return keys.Select(k => new AbilityIncrease(k, 4, cap, feature));
    }

    // ---------------------------------------------------------------- planning

    /// <param name="chosenSubclass">The subclass already picked for this step, when the page re-plans after that pick.</param>
    public async Task<StepPlan> PlanStepAsync(
        CharacterSheet sheet, string className, DndVersion edition, CancellationToken ct, string? chosenSubclass = null)
    {
        if (sheet.Level >= MaxLevel)
            throw new ArgumentException($"The hero is already level {MaxLevel}; there is no next level.", nameof(sheet));
        return (await PlanCoreAsync(sheet, className, edition, ct, chosenSubclass)).Plan;
    }

    /// <summary>Offered feats the hero already has and the corpus does not mark repeatable.</summary>
    private static List<string> OwnedFeats(CharacterSheet sheet, IReadOnlyList<CitedOption> options) =>
    [
        .. options.Where(o => !o.Repeatable
                && sheet.Features.Any(f => string.Equals(f.Name, o.Name, StringComparison.OrdinalIgnoreCase)))
            .Select(o => o.Name),
    ];

    private static string Label(DndVersion edition) => edition == DndVersion.Edition2024 ? "2024" : "2014";

    private async Task<PlanContext> PlanCoreAsync(
        CharacterSheet sheet, string className, DndVersion edition, CancellationToken ct, string? chosenSubclass = null)
    {
        var existing = sheet.Classes.FirstOrDefault(c => string.Equals(c.Class, className, StringComparison.OrdinalIgnoreCase));
        var chosen = chosenSubclass?.Trim() ?? "";
        var classLevel = (existing?.Level ?? 0) + 1;
        var totalLevel = sheet.Level + 1;

        var cd = string.IsNullOrWhiteSpace(className) ? null : await data.GetClassAsync(className, edition, ct);
        if (cd is null)
            return new PlanContext(
                new StepPlan(totalLevel, className, classLevel, 0, [], [], [$"{className} is not in the {Label(edition)} books on file"]),
                null, 8);

        var notes = new List<string>();
        Domain.Entities.Fields.SubclassFields? sub = null;
        if (existing is not null && !string.IsNullOrWhiteSpace(existing.Subclass))
        {
            sub = await data.GetSubclassAsync(existing.Subclass, edition, ct);
            if (sub is null) notes.Add($"{existing.Subclass} is not in the {Label(edition)} books on file");
        }

        // A subclass picked in this very step already decides the spell picks (Eldritch Knight at Fighter 3).
        var spellSub = sub;
        if (spellSub is null && string.IsNullOrWhiteSpace(existing?.Subclass) && chosen.Length > 0)
            spellSub = await data.GetSubclassAsync(chosen, edition, ct);
        var subTable = SubclassSpellTable.From(spellSub, edition);
        var effectiveSubclass = !string.IsNullOrWhiteSpace(existing?.Subclass) ? existing!.Subclass
            : chosen.Length > 0 && (subTable is not null
                || MulticlassSpellcasting.Classify(new ClassLevel { Class = className, Level = classLevel, Subclass = chosen }) == CasterType.Third)
                ? chosen : "";
        var informational = new HashSet<string>(StringComparer.Ordinal);

        var delta = planner.Plan(sheet, className, cd.Fields, sub, edition);
        var faces = cd.Fields.Hd?.Faces ?? 8;
        var startCon = sheet.Constitution;
        if (sheet.Level == 0 && sheet.Baseline is null && sheet.BaseScores is not null)
            startCon = Math.Min(20, sheet.BaseScores.Con + (sheet.Origin?.Increases.GetValueOrDefault("CON") ?? 0));
        var hp = sheet.Level == 0
            ? Math.Max(1, faces + CharacterSheet.Modifier(startCon))
            : delta.HpAverageGain;

        var choices = new List<StepChoice>();
        void Add(StepChoice c)
        {
            if (choices.All(x => x.Key != c.Key)) choices.Add(c);
        }
        StepChoice Make(string key, OpenChoiceKind kind, string label, int count, IReadOnlyList<CitedOption> options) =>
            new(key, kind, label, count, options, ClassSpecificKeys.Contains(key) || options.Count == 0);
        Task<IReadOnlyList<CitedOption>> Opts(ChoiceListKind kind, int spellLevel = 0, string? listClass = null) =>
            data.OptionsAsync(kind, listClass ?? className, spellLevel, edition, ct);

        var row = cd.Table.FirstOrDefault(r => r.Level == classLevel);
        var prev = cd.Table.FirstOrDefault(r => r.Level == classLevel - 1);
        int Diff(Func<ProgressionRow, int?> f) => (row is null ? 0 : f(row) ?? 0) - (prev is null ? 0 : f(prev) ?? 0);

        // Skills: only the hero's very first level.
        var (skillCount, skillFrom) = sheet.Level == 0 ? SkillChoose(cd) : (0, []);
        if (skillCount > 0)
        {
            var taken = sheet.SkillProficiencies.Concat(sheet.Origin?.Skills ?? []).Distinct(StringComparer.OrdinalIgnoreCase).ToList();
            Add(Make("skills", OpenChoiceKind.ClassSpecific, $"Choose {skillCount} class skills", skillCount,
                [.. skillFrom.Select(s => new CitedOption(s.ToLowerInvariant(), TitleCase(s), $"{cd.Name} class skills"))])
                with { Taken = taken });
        }

        // Taking a class the hero lacks while already having another: the book's skill and tool picks for that class.
        if (existing is null && sheet.Classes.Count > 0 && MulticlassRules.Parse(cd.Fields, edition) is { } multiclass)
        {
            if (multiclass.Skills is { Count: > 0 } skillPick)
            {
                var owned = sheet.SkillProficiencies.Concat(sheet.Origin?.Skills ?? []).Distinct(StringComparer.OrdinalIgnoreCase).ToList();
                Add(Make("multiclassSkills", OpenChoiceKind.ClassSpecific,
                    $"Choose {skillPick.Count} skill{(skillPick.Count == 1 ? "" : "s")} (multiclassing into {cd.Name})", skillPick.Count,
                    [.. skillPick.From.Select(s => new CitedOption(s.ToLowerInvariant(), TitleCase(s), $"{cd.Name} multiclass skills"))])
                    with { Taken = owned });
            }
            var toolCount = multiclass.ToolPicks.Sum(p => p.Count);
            if (toolCount > 0)
                Add(Make("multiclassTools", OpenChoiceKind.ClassSpecific,
                    $"Choose {toolCount} {string.Join(" / ", multiclass.ToolPicks.Select(p => p.Kind))} (multiclassing into {cd.Name})", toolCount, []));
        }

        var epicBoon = edition == DndVersion.Edition2024
            && (classLevel == 19 || delta.FeaturesGained.Any(f => f.Name.Contains("Epic Boon", StringComparison.OrdinalIgnoreCase)));

        // The picks the subclass's own table gives (Battle Master maneuvers), also for a subclass picked in this step.
        // Added first, so it decides the count where a feature name would ask for the same pick.
        var subName = !string.IsNullOrWhiteSpace(existing?.Subclass) ? existing!.Subclass : chosen;
        foreach (var (code, count) in SubclassPicks(spellSub, classLevel))
        {
            if (code.StartsWith("MV:", StringComparison.OrdinalIgnoreCase))
                AddPick("maneuvers", "Maneuvers", count, await Opts(ChoiceListKind.Maneuver));
            else if (code.StartsWith("FS:", StringComparison.OrdinalIgnoreCase))
                AddPick("fightingStyle", "Fighting Style", count, await Opts(ChoiceListKind.FightingStyle, 0, subName));
        }

        foreach (var open in delta.OpenChoices)
        {
            switch (open.Kind)
            {
                case OpenChoiceKind.Subclass:
                    Add(Make("subclass", OpenChoiceKind.Subclass, open.Label, 1, await Opts(ChoiceListKind.Subclass)));
                    break;
                case OpenChoiceKind.AbilityScoreOrFeat when !epicBoon:
                {
                    var feats = await Opts(ChoiceListKind.Feat);
                    Add(Make("asi", OpenChoiceKind.AbilityScoreOrFeat, open.Label, 1, feats) with { Taken = OwnedFeats(sheet, feats) });
                }
                    break;
                case OpenChoiceKind.ClassSpecific:
                    await AddClassSpecificAsync(open.Label);
                    break;
                // Spells: counts come from the progression table below, not from the planner's marker.
            }
        }

        if (epicBoon)
        {
            var boons = await Opts(ChoiceListKind.EpicBoon);
            Add(Make("epicBoon", OpenChoiceKind.AbilityScoreOrFeat, "Choose an Epic Boon", 1, boons) with { Taken = OwnedFeats(sheet, boons) });
        }

        var casterClass = new ClassLevel { Class = className, Level = classLevel, Subclass = effectiveSubclass };
        var highest = Math.Max(1, SpellAccess.For(casterClass, edition).HighestLevel);
        var isCaster = SpellAccess.For(casterClass, edition).HighestLevel > 0;

        var invocationDiff = Diff(r => r.InvocationsKnown);
        if (invocationDiff > 0)
            AddPick("invocations", "Eldritch Invocation", invocationDiff, await Opts(ChoiceListKind.Invocation));

        // 2024 Weapon Mastery: the class table's column says how many kinds are known (the new ones this level);
        // there are no weapon-property entities to cite, so the picks are typed. Without the column the pick is
        // asked for on the level whose features name it, and the feature's text says how many.
        if (edition == DndVersion.Edition2024)
        {
            var masteryDiff = Diff(r => r.WeaponMastery);
            var masteryFeature = delta.FeaturesGained.Any(f => f.Name.Contains("Weapon Mastery", StringComparison.OrdinalIgnoreCase));
            var hasColumn = cd.Table.Any(r => r.WeaponMastery is not null);
            if (masteryDiff > 0 || (masteryFeature && !hasColumn))
            {
                var weapons = await MasteryOptionsAsync(sheet, cd, edition, ct);
                var kinds = hasColumn ? masteryDiff
                    : WeaponMasteryOptions.KindsIn(WeaponMasteryOptions.FeatureText(cd.Fields.Entries, "Weapon Mastery")) ?? 1;
                Add(Make(ChoiceKeys.WeaponMastery, OpenChoiceKind.ClassSpecific,
                    "Weapon Mastery", Math.Max(1, kinds), weapons) with { FreeText = weapons.Count == 0 }); // a catalog that is down must not block the level
            }
        }

        var thirdCaster = MulticlassSpellcasting.Classify(casterClass) == CasterType.Third;
        var listClass = thirdCaster ? "Wizard" : null; // third casters pick from the Wizard list
        // Class tables keep priority; a class whose table has no spell columns (Fighter, Rogue) reads its subclass data.
        var classTableHasSpells = cd.Table.Any(r => r.Cantrips is not null || r.SpellsKnown is not null || r.Prepared is not null);
        var fromSubclass = !classTableHasSpells && (subTable is not null || thirdCaster);
        // The 5etools cantrip count of Arcane Trickster excludes Mage Hand (both editions): picks are the data count.
        var cantrips = fromSubclass
            ? (subTable?.CantripsKnown(classLevel) ?? 0) - (subTable?.CantripsKnown(classLevel - 1) ?? 0)
            : Diff(r => r.Cantrips);
        if (cantrips > 0)
            Add(Make("cantrips", OpenChoiceKind.Spells, $"New cantrips ({cantrips})", cantrips, await Opts(ChoiceListKind.Cantrip, 0, listClass))
                with { Taken = [.. sheet.SpellsKnown] });

        var spellCount = 0;
        if (fromSubclass)
        {
            if (subTable is null)
                notes.Add($"The {casterClass.Subclass} cantrip and spell counts are not on file; none are offered");
            else
            {
                spellCount = subTable.SpellsKnown(classLevel) - subTable.SpellsKnown(classLevel - 1);
                var source = $"Counts from the {subTable.Source} {casterClass.Subclass} table";
                notes.Add(source);
                informational.Add(source);
                if (SubclassSpellTable.SchoolNote(casterClass.Subclass, edition) is { } school)
                {
                    notes.Add(school);
                    informational.Add(school);
                }
            }
        }
        else if (isCaster)
        {
            if (string.Equals(className, "Wizard", StringComparison.OrdinalIgnoreCase))
                spellCount = classLevel == 1 ? 6 : 2;
            else if (!NoPickCasters.Contains(className))
                spellCount = edition == DndVersion.Edition2024
                    ? PreparedCasters2024.Contains(className) ? Diff(r => r.Prepared) : 0
                    : Diff(r => r.SpellsKnown);
            if (cd.Table.Count == 0)
                notes.Add($"The {className} progression table is not on file; cantrip and spell counts are not offered");
        }
        if (spellCount > 0)
        {
            var all = new List<CitedOption>();
            var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            for (var level = 1; level <= highest; level++)
                foreach (var option in await Opts(ChoiceListKind.Spell, level, listClass))
                    if (seen.Add(option.Id)) all.Add(option);
            Add(Make("spells", OpenChoiceKind.Spells, $"New spells ({spellCount})", spellCount, all)
                with { Taken = [.. sheet.SpellsKnown] });
        }
        if (MysticArcanum.SpellLevelAt(className, classLevel) is { } arcanumLevel)
            Add(Make(MysticArcanum.ChoiceKey, OpenChoiceKind.Spells, $"Mystic Arcanum: one level-{arcanumLevel} spell", 1,
                    await Opts(ChoiceListKind.Spell, arcanumLevel))
                with { Taken = [.. sheet.SpellsKnown] });

        // What the level gives: the class features plus the subclass's own features at this class level (the existing
        // subclass, or the one picked in this very step).
        var gains = delta.FeaturesGained.ToList();
        var gainSub = sub ?? (string.IsNullOrWhiteSpace(existing?.Subclass) && chosen.Length > 0 ? spellSub : null);
        var gainName = !string.IsNullOrWhiteSpace(existing?.Subclass) ? existing!.Subclass : chosen;
        if (gainSub is not null)
            foreach (var f in ClassFeatureRefParser.Parse(gainSub.SubclassFeatures, "subclassFeature").Where(f => f.Level == classLevel))
                if (!gains.Any(g => string.Equals(g.Name, f.Name, StringComparison.OrdinalIgnoreCase)))
                    gains.Add(new FeatureGain(f.Name, gainName));

        var plan = new StepPlan(totalLevel, className, classLevel, hp, gains, choices, notes, faces);
        return new PlanContext(plan, cd, faces, informational);

        // A named option the hero already has is shown as taken and refused, unless it can be taken again.
        void AddPick(string key, string label, int count, IReadOnlyList<CitedOption> options) =>
            Add(Make(key, OpenChoiceKind.ClassSpecific, label, count, options) with { Taken = OwnedFeats(sheet, options) });

        async Task AddClassSpecificAsync(string marker)
        {
            if (marker.Contains("Invocation", StringComparison.OrdinalIgnoreCase)) return; // table-driven above
            if (marker.Contains("Fighting Style", StringComparison.OrdinalIgnoreCase))
                AddPick("fightingStyle", "Fighting Style", 1, await Opts(ChoiceListKind.FightingStyle));
            else if (marker.Contains("Metamagic", StringComparison.OrdinalIgnoreCase))
            {
                var first = ClassFeatureRefParser.Parse(cd.Fields.ClassFeatures, "classFeature")
                    .Where(f => f.Name.Contains("Metamagic", StringComparison.OrdinalIgnoreCase)).Select(f => f.Level).DefaultIfEmpty(classLevel).Min();
                AddPick("metamagic", "Metamagic", edition == DndVersion.Edition2024 || classLevel == first ? 2 : 1, await Opts(ChoiceListKind.Metamagic));
            }
            else if (marker.Contains("Maneuver", StringComparison.OrdinalIgnoreCase))
                AddPick("maneuvers", "Maneuvers", classLevel <= 3 ? 3 : 2, await Opts(ChoiceListKind.Maneuver));
            else if (marker.Contains("Expertise", StringComparison.OrdinalIgnoreCase))
            {
                var names = sheet.SkillProficiencies.Concat(sheet.Level == 0 ? skillFrom.Select(TitleCase) : [])
                    .Distinct(StringComparer.OrdinalIgnoreCase);
                Add(Make("expertise", OpenChoiceKind.ClassSpecific, "Expertise", 2,
                    [.. names.Select(n => new CitedOption(n.ToLowerInvariant(), n, "Your skill proficiencies"))]) with
                {
                    Taken =
                    [
                        .. sheet.Features.Where(f => f.Name.StartsWith(ExpertisePrefix, StringComparison.OrdinalIgnoreCase))
                            .Select(f => f.Name[ExpertisePrefix.Length..]),
                    ],
                });
            }
        }
    }

    private static (int Count, IReadOnlyList<string> From) SkillChoose(ClassData cd)
    {
        var sp = cd.Fields.StartingProficiencies;
        if (sp is not { ValueKind: JsonValueKind.Object } obj
            || !obj.TryGetProperty("skills", out var skills) || skills.ValueKind != JsonValueKind.Array)
            return (0, []);
        foreach (var entry in skills.EnumerateArray())
        {
            if (entry.ValueKind != JsonValueKind.Object || !entry.TryGetProperty("choose", out var choose)) continue;
            var count = choose.TryGetProperty("count", out var c) && c.ValueKind == JsonValueKind.Number ? c.GetInt32() : 1;
            var from = choose.TryGetProperty("from", out var f) && f.ValueKind == JsonValueKind.Array
                ? f.EnumerateArray().Where(e => e.ValueKind == JsonValueKind.String).Select(e => e.GetString()!).ToList()
                : [];
            return (count, from);
        }
        return (0, []);
    }

    private static string TitleCase(string s) => string.Join(' ', s.Split(' ', StringSplitOptions.RemoveEmptyEntries)
        .Select(w => w == "of" ? w : char.ToUpperInvariant(w[0]) + w[1..]));

    // ---------------------------------------------------------------- apply

    public async Task<ReplayResult> ApplyStepAsync(CharacterSheet sheet, LevelStep step, DndVersion edition, CancellationToken ct)
    {
        if (sheet.Level >= MaxLevel)
            throw new ArgumentException($"The hero is already level {MaxLevel}; there is no next level.", nameof(sheet));

        var plan = (await PlanCoreAsync(sheet, step.Class, edition, ct, step.Choices.GetValueOrDefault("subclass"))).Plan;
        var missing = plan.Choices.Where(c => string.IsNullOrWhiteSpace(step.Choices.GetValueOrDefault(c.Key))).Select(c => c.Label).ToList();
        if (missing.Count > 0)
            throw new ArgumentException($"Missing choice(s) for this level: {string.Join(", ", missing)}.");

        foreach (var c in plan.Choices.Where(c => (!c.FreeText || c.Key == "multiclassTools") && c.Key is not ("asi" or "epicBoon")))
        {
            var given = Split(step.Choices[c.Key]).Count();
            if (given != c.Count)
                throw new ArgumentException($"{c.Label} needs {c.Count} pick(s), got {given}.");
        }

        RefuseRepeatedPicks(plan.Choices, step.Choices);

        var next = Clone(sheet);
        next.LevelHistory.Add(new LevelStep
        {
            Level = plan.Level,
            Class = step.Class,
            ClassLevel = plan.ClassLevel,
            Choices = new Dictionary<string, string>(step.Choices),
            HpRoll = step.HpRoll,
        });
        var result = await ReplayAsync(next, edition, ct);
        var bad = result.Dropped.Where(d => d.Level == plan.Level).ToList();
        if (bad.Count > 0)
            throw new ArgumentException(
                $"Choice(s) refused: {string.Join("; ", bad.Select(d => $"{d.Key} '{d.Value}': {d.Reason}"))}.");
        return result;
    }

    // ---------------------------------------------------------------- replay

    /// <summary>Refuses a pick the hero already has, and the same pick twice in one answer. New answers only: a replay
    /// keeps what was saved.</summary>
    private void RefuseRepeatedPicks(IReadOnlyList<StepChoice> choices, IReadOnlyDictionary<string, string> answers)
    {
        foreach (var c in choices)
        {
            if (c.Key is "asi" or "epicBoon")
            {
                // A feat the hero already has can only be picked again when the corpus says it is repeatable.
                if (c.Taken is not null
                    && TryParseAsi(answers[c.Key], c.Key == "epicBoon", out var pickedFeat, out _, out _, out _)
                    && pickedFeat is not null && c.Taken.Contains(pickedFeat, StringComparer.OrdinalIgnoreCase))
                    throw new ArgumentException($"{pickedFeat} is already on the hero and can't be taken again; pick another.");
                continue;
            }
            var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            foreach (var given in Split(answers[c.Key]))
            {
                if (c.Taken?.Contains(given, StringComparer.OrdinalIgnoreCase) == true)
                    throw new ArgumentException(c.Key switch
                    {
                        "spells" or "cantrips" or MysticArcanum.ChoiceKey => $"{given} is already known; pick another.",
                        "skills" or "multiclassSkills" => $"{given} is already granted by your background or species; pick another.",
                        _ => $"{given} is already on the hero; pick another.",
                    });
                if (!seen.Add(given)) throw new ArgumentException($"{given} is picked twice; pick another.");
            }
        }
    }

    /// <summary>The new picks a subclass's <c>optionalfeatureProgression</c> gives at <paramref name="classLevel"/>, by
    /// feature type code. The table holds the total known at each level, so the pick is the difference.</summary>
    private static IEnumerable<(string Code, int Count)> SubclassPicks(Domain.Entities.Fields.SubclassFields? sub, int classLevel)
    {
        if (sub?.OptionalfeatureProgression is not { ValueKind: JsonValueKind.Array } entries) yield break;
        foreach (var entry in entries.EnumerateArray())
        {
            if (entry.ValueKind != JsonValueKind.Object || !entry.TryGetProperty("progression", out var progression)) continue;
            var count = Total(progression, classLevel) - Total(progression, classLevel - 1);
            if (count <= 0) continue;
            foreach (var code in ClassDataSource.FeatureTypes(entry))
                yield return (code, count);
        }

        // 5etools writes the totals by level as {"3": 3, "7": 5} or as one number per level.
        static int Total(JsonElement progression, int level)
        {
            if (progression.ValueKind == JsonValueKind.Array)
                return level >= 1 && level <= progression.GetArrayLength() ? progression[level - 1].GetInt32() : 0;
            if (progression.ValueKind != JsonValueKind.Object) return 0;
            return progression.EnumerateObject()
                .Select(p => (Level: int.TryParse(p.Name, out var l) ? l : int.MaxValue, Value: p.Value.GetInt32()))
                .Where(p => p.Level <= level)
                .OrderBy(p => p.Level)
                .Select(p => p.Value)
                .LastOrDefault();
        }
    }

    public async Task<ReplayResult> ReplayAsync(CharacterSheet sheet, DndVersion edition, CancellationToken ct)
    {
        var w = Clone(sheet);
        var dropped = new List<DroppedChoice>();
        var pending = new List<PendingChoice>();
        var warnings = new List<string>();

        var isBaseline = sheet.Baseline is not null;
        if (!isBaseline && sheet.Origin is null && sheet.BaseScores is null && sheet.LevelHistory.Count > 0)
            throw new InvalidOperationException("Sheet has a level history but no starting point.");
        if (!isBaseline && sheet.Origin is null && sheet.BaseScores is null)
            return new ReplayResult(w, dropped, pending, ["The hero has no origin or level history to replay."]);

        var totals = new Dictionary<string, int>();
        var startScores = new Dictionary<string, int>();
        var baselineHp = 0; var baselineLevel = 0; var baselineCon = 10;
        if (isBaseline)
        {
            var b = Clone(sheet.Baseline!);
            b.Baseline = null;
            b.LevelHistory = [];
            CopyEngineOwned(b, w);
            w.Baseline = b;
            SetTotals(totals, b);
            startScores = new Dictionary<string, int>(totals);
            baselineHp = b.MaxHitPoints; baselineLevel = b.Level; baselineCon = b.Constitution;
        }
        else
        {
            w.Classes = [];
            w.Features = [];
            w.ArmorProficiencies = [];
            w.WeaponProficiencies = [];
            w.ToolProficiencies = [];
            w.SkillProficiencies = [];
            w.Languages = [];
            w.SpellsKnown = [];
            w.SpellSlots = new int[9];
            var scores = w.BaseScores;
            if (scores is not null)
            {
                totals["STR"] = scores.Str; totals["DEX"] = scores.Dex; totals["CON"] = scores.Con;
                totals["INT"] = scores.Int; totals["WIS"] = scores.Wis; totals["CHA"] = scores.Cha;
            }
            else SetTotals(totals, w);
            startScores = new Dictionary<string, int>(totals);
            if (w.Origin is not null)
            {
                AbilityScoreRules.ApplyIncreases(totals, w.Origin.Increases);
                if (!string.IsNullOrWhiteSpace(w.Origin.OriginFeat))
                    w.Features.Add(new CharacterFeature { Name = w.Origin.OriginFeat!, Description = "Origin feat" });
                foreach (var s in w.Origin.Skills) AddUnique(w.SkillProficiencies, s);
                foreach (var l in w.Origin.Languages) AddUnique(w.Languages, l);
                foreach (var t in w.Origin.Tools) AddUnique(w.ToolProficiencies, t);
                foreach (var f in w.Origin.Features) AddFeature(w, f.Name, f.Description);
            }
        }

        var increases = new List<(int Level, AbilityIncrease Inc)>();
        var hpLevels = new List<(int Faces, bool First, int? Roll)>();
        var hpClasses = new List<string>();
        var missingClasses = new List<string>();
        // Feats the history gave the hero (and the origin feat): the ones whose books add hit points per level.
        var featsTaken = new List<string>();
        if (!isBaseline && !string.IsNullOrWhiteSpace(w.Origin?.OriginFeat)) featsTaken.Add(w.Origin!.OriginFeat!);
        // Feats picked at creation through an open origin grant sit in the origin's features.
        if (!isBaseline && w.Origin is not null)
            foreach (var f in w.Origin.Features.Where(f => f.Description == "Origin feat"))
                if (!featsTaken.Contains(f.Name, StringComparer.OrdinalIgnoreCase)) featsTaken.Add(f.Name);

        foreach (var step in w.LevelHistory)
        {
            if (w.Level >= MaxLevel)
            {
                warnings.Add($"Level history goes past level {MaxLevel}; the extra steps were ignored.");
                break;
            }

            var ctx = await PlanCoreAsync(w, step.Class, edition, ct, step.Choices.GetValueOrDefault("subclass"));
            var plan = ctx.Plan;
            var level = plan.Level;
            var cl = w.Classes.FirstOrDefault(c => string.Equals(c.Class, step.Class, StringComparison.OrdinalIgnoreCase));
            // Taking a class the hero does not have yet while already having another one is a multiclass step.
            var multiclassEntry = cl is null && w.Classes.Count > 0;
            if (multiclassEntry)
            {
                var infos = await MulticlassRules.LoadAsync(data, [step.Class, .. w.Classes.Select(c => c.Class)], edition, ct);
                var check = MulticlassRules.CanMulticlassInto(step.Class, ScoresAt(totals, increases, w.Classes), infos);
                if (!check.Allowed)
                    warnings.Add($"Level {level}: {step.Class} is taken without meeting its multiclass prerequisites ({check.Reason.TrimEnd('.')}).");
            }
            if (cl is null)
            {
                cl = new ClassLevel { Class = step.Class, Level = 0, Subclass = "" };
                w.Classes.Add(cl);
            }
            cl.Level++;
            // The history records where each step landed; the class level is recomputed on every replay.
            step.Level = level;
            step.ClassLevel = cl.Level;

            if (ctx.Data is null)
            {
                if (!missingClasses.Contains(step.Class, StringComparer.OrdinalIgnoreCase)) missingClasses.Add(step.Class);
                warnings.AddRange(plan.Notes);
                continue;
            }
            if (multiclassEntry && MulticlassRules.Parse(ctx.Data.Fields, edition) is { } gained)
                AddMulticlassProficiencies(w, gained);

            foreach (var n in plan.Notes.Where(n => ctx.Informational?.Contains(n) != true)) warnings.Add(n);
            var firstLevel = level == 1 && !isBaseline;
            int? roll = firstLevel ? null : step.HpRoll;
            if (roll is { } r && (r < 1 || r > ctx.Faces))
            {
                dropped.Add(new DroppedChoice(level, "hpRoll", r.ToString(), $"A d{ctx.Faces} roll is 1 to {ctx.Faces}"));
                roll = null;
            }
            hpLevels.Add((ctx.Faces, firstLevel, roll));
            hpClasses.Add(cl.Class);
            step.HpGain = firstLevel ? ctx.Faces : roll ?? ctx.Faces / 2 + 1;
            foreach (var f in plan.Features)
            {
                AddFeature(w, f.Name, string.IsNullOrEmpty(f.Source) ? $"{cl.Class} {cl.Level}" : $"{f.Source}, {cl.Class} {cl.Level}");
                increases.AddRange(Capstone(f.Name, edition).Select(inc => (level, inc)));
            }
            if (level == 1 && !isBaseline) AddStartingProficiencies(w, ctx.Data);

            var dueKeys = plan.Choices.Select(c => c.Key).ToHashSet();
            foreach (var choice in plan.Choices)
            {
                var value = step.Choices.GetValueOrDefault(choice.Key);
                if (string.IsNullOrWhiteSpace(value))
                {
                    pending.Add(new PendingChoice(level, choice.Key));
                    continue;
                }
                await ApplyChoiceAsync(w, cl, level, choice, value.Trim(), edition, increases, dropped, featsTaken, ct);
            }

            // Arcane Trickster always knows Mage Hand (2014 and 2024); it is granted, not one of the picks.
            if (cl.Subclass.Equals("Arcane Trickster", StringComparison.OrdinalIgnoreCase))
                AddUnique(w.SpellsKnown, "Mage Hand");

            var swapOut = step.Choices.GetValueOrDefault("swapOut");
            var swapIn = step.Choices.GetValueOrDefault("swapIn");
            if (!string.IsNullOrWhiteSpace(swapOut) && !string.IsNullOrWhiteSpace(swapIn))
            {
                if (w.SpellsKnown.RemoveAll(s => string.Equals(s, swapOut.Trim(), StringComparison.OrdinalIgnoreCase)) == 0)
                    dropped.Add(new DroppedChoice(level, "swapOut", swapOut, "Not a spell the hero knows"));
                else AddUnique(w.SpellsKnown, swapIn.Trim());
            }

            foreach (var (key, value) in step.Choices)
                if (!dueKeys.Contains(key) && key is not ("swapOut" or "swapIn"))
                    dropped.Add(new DroppedChoice(level, key, value, $"Not a choice at {cl.Class} level {cl.Level}"));
        }

        // Ability totals: starting scores plus every recorded increase, capped.
        foreach (var (level, inc) in increases)
        {
            if (!totals.ContainsKey(inc.Key)) continue;
            var wanted = totals[inc.Key] + inc.Amount;
            if (wanted > inc.Cap) warnings.Add($"Level {level}: {inc.Key} is capped at {inc.Cap}.");
            totals[inc.Key] = Math.Max(totals[inc.Key], Math.Min(inc.Cap, wanted));
        }
        w.Strength = totals["STR"]; w.Dexterity = totals["DEX"]; w.Constitution = totals["CON"];
        w.Intelligence = totals["INT"]; w.Wisdom = totals["WIS"]; w.Charisma = totals["CHA"];

        // Magic items the hero carries (attuned ones only when attuned) raise scores and the proficiency bonus; a campaign
        // hero's baseline is never touched.
        w.ItemProficiencyBonus = 0;
        var items = isBaseline ? new List<MagicItemBonuses>() : await ResolveItemsAsync(w, edition, warnings, ct);
        w.ItemProficiencyBonus = items.Sum(i => i.Proficiency);
        var abilityEffects = ApplyItemAbilities(w, items);

        // Hit points from the final CON modifier, for every level.
        var conMod = CharacterSheet.Modifier(w.Constitution);
        var hp = isBaseline ? baselineHp + (conMod - CharacterSheet.Modifier(baselineCon)) * baselineLevel : 0;
        hp += sheet.MaxHpAdjustment;
        foreach (var (faces, first, rolled) in hpLevels)
            hp += first ? Math.Max(1, faces + conMod) : Math.Max(1, (rolled ?? faces / 2 + 1) + conMod);
        var extraSources = new List<(string Name, int Amount, int Times)>();
        hp += await ExtraHitPointsAsync(w, featsTaken, edition, ct, extraSources);
        w.MaxHitPoints = hp;

        // How each shown value is worked out, from the same numbers (a text is kept only when its parts add up).
        var breakdowns = new Dictionary<string, string>();
        var originIncreases = isBaseline || w.Origin is null
            ? new Dictionary<string, int>()
            : w.Origin.Increases.GroupBy(kv => kv.Key.ToUpperInvariant()).ToDictionary(g => g.Key, g => g.Sum(kv => kv.Value));
        foreach (var key in totals.Keys)
        {
            var abilityText = startScores.TryGetValue(key, out var start)
                ? ValueBreakdown.AbilityText(key, totals[key], start, originIncreases.GetValueOrDefault(key),
                    [.. increases.Where(i => i.Inc.Key == key).Select(i => (i.Level, i.Inc.Source, i.Inc.Amount))])
                : null;
            if (abilityEffects.TryGetValue(key, out var effect))
                abilityText = ValueBreakdown.AbilityTextWithItems(key, effect.Before, effect.After, abilityText, effect.Adds, effect.Set);
            if (abilityText is not null) breakdowns[key] = abilityText;
        }
        var hpText = ValueBreakdown.MaxHpText(
            w.MaxHitPoints, conMod, [.. hpLevels.Select((l, i) => (hpClasses[i], l.Faces, l.First, l.First ? l.Faces : l.Roll ?? l.Faces / 2 + 1))],
            isBaseline ? baselineHp + (conMod - CharacterSheet.Modifier(baselineCon)) * baselineLevel : 0,
            sheet.MaxHpAdjustment, extraSources);
        if (hpText is not null) breakdowns["maxHp"] = hpText;

        // Experience follows the level: at least the book's amount for it; a higher typed amount is never lowered.
        if (w.Level > 0 && await data.GetAdvancementAsync(edition, ct) is { } advancement
            && advancement.TryGetValue(w.Level, out var levelXp))
            w.ExperiencePoints = Math.Max(w.ExperiencePoints, levelXp);

        HandEditSync.Apply(w);
        ApplySpellStats(w, edition);
        ApplyItemSpellStats(w, items);
        HandEditSync.ApplySpellAdjustments(w);
        RecordItemTexts(w, items, breakdowns);
        var itemAc = !isBaseline && w.Origin is not null ? ApplyBasics(w, items, breakdowns) : 0;
        w.Derived = HandEditSync.Snapshot(w);
        w.Derived.Breakdowns = breakdowns;
        w.Derived.ItemArmorClass = itemAc;
        return new ReplayResult(w, dropped, pending, warnings) { MissingClasses = missingClasses };
    }

    // ---------------------------------------------------------------- multiclass

    /// <summary>Every class of the edition, and whether the hero may take a level in it now: a class the hero already
    /// has is always open; any other needs the ability scores of the new class and of every current class.</summary>
    public async Task<IReadOnlyList<ClassOption>> ClassOptionsAsync(CharacterSheet sheet, DndVersion edition, CancellationToken ct)
    {
        var options = new List<ClassOption>();
        var known = MulticlassRules.KnownClassesFor(edition);
        var infos = await MulticlassRules.LoadAsync(data, [.. known, .. sheet.Classes.Select(c => c.Class)], edition, ct);
        foreach (var name in known)
        {
            if (sheet.Classes.Count == 0
                || sheet.Classes.Any(c => string.Equals(c.Class, name, StringComparison.OrdinalIgnoreCase)))
            {
                options.Add(new ClassOption(name, true, ""));
                continue;
            }
            var check = MulticlassRules.CanMulticlassInto(name, sheet, infos);
            var reason = check.Allowed ? "" : check.Reason.Replace("Requires ", "needs ", StringComparison.Ordinal).TrimEnd('.');
            options.Add(new ClassOption(name, check.Allowed, reason));
        }
        return options;
    }

    /// <summary>Makes the level-up step at <paramref name="level"/> a level of <paramref name="newClass"/> and replays.
    /// Only levels in the history can be edited, never the levels a hero was imported with. Pure: returns a new sheet.</summary>
    public async Task<ReplayResult> ChangeStepClassAsync(
        CharacterSheet sheet, int level, string newClass, DndVersion edition, CancellationToken ct)
    {
        var w = Clone(sheet);
        var step = w.LevelHistory.FirstOrDefault(s => s.Level == level)
            ?? throw new ArgumentException($"Level {level} can't be edited: it is not a level taken in this app.", nameof(level));
        var target = await ResolveClassNameAsync(newClass, edition, ct);
        await CheckPrerequisitesAsync(sheet, level, target, edition, ct);
        var old = step.Class;
        step.Class = target;
        var result = await ReplayAsync(w, edition, ct);
        return Forget(Relabel(result, new HashSet<int> { level }, old));
    }

    /// <summary>Sets (or clears, with null) the hit die roll of the step at <paramref name="level"/> and replays. A roll
    /// outside 1 to the die size, or a roll for the hero's first level, is refused. Pure: returns a new sheet.</summary>
    public async Task<ReplayResult> SetHpRollAsync(
        CharacterSheet sheet, int level, int? roll, DndVersion edition, CancellationToken ct)
    {
        var w = Clone(sheet);
        var step = w.LevelHistory.FirstOrDefault(s => s.Level == level)
            ?? throw new ArgumentException($"Level {level} can't be edited: it is not a level taken in this app.", nameof(level));
        if (roll is not null)
        {
            if (level == 1 && w.Baseline is null)
                throw new ArgumentException("The first level always takes the full hit die.", nameof(roll));
            var faces = (await data.GetClassAsync(step.Class, edition, ct))?.Fields.Hd?.Faces ?? 8;
            if (roll < 1 || roll > faces)
                throw new ArgumentException($"A d{faces} roll is 1 to {faces}.", nameof(roll));
        }
        step.HpRoll = roll;
        return await ReplayAsync(w, edition, ct);
    }

    /// <summary>Gives every level taken in <paramref name="removed"/> to <paramref name="reassignTo"/> and replays. Choices
    /// still due at the new (class, class level) are kept; the others are listed as dropped or pending.</summary>
    public async Task<ReplayResult> RemoveClassAsync(
        CharacterSheet sheet, string removed, string reassignTo, DndVersion edition, CancellationToken ct)
    {
        var w = Clone(sheet);
        var steps = w.LevelHistory.Where(s => string.Equals(s.Class, removed, StringComparison.OrdinalIgnoreCase)).ToList();
        var baselineLevels = w.Baseline?.Classes
            .Where(c => string.Equals(c.Class, removed, StringComparison.OrdinalIgnoreCase)).Sum(c => c.Level) ?? 0;
        if (steps.Count == 0 || baselineLevels > 0)
            throw new ArgumentException(
                $"{removed} can't be removed: {(steps.Count == 0 ? "the hero has no levels in it taken in this app" : "some of its levels are not levels taken in this app")}.", nameof(removed));
        if (string.Equals(removed, reassignTo, StringComparison.OrdinalIgnoreCase))
            throw new ArgumentException("Pick a different class for the removed levels.", nameof(reassignTo));
        var target = await ResolveClassNameAsync(reassignTo, edition, ct);
        await CheckPrerequisitesAsync(sheet, steps.Min(s => s.Level), target, edition, ct);
        var levels = steps.Select(s => s.Level).ToHashSet();
        var old = steps[0].Class;
        foreach (var s in steps) s.Class = target;
        var result = await ReplayAsync(w, edition, ct);
        return Forget(Relabel(result, levels, old));
    }

    /// <summary>The choices a recorded step at <paramref name="level"/> still owes (due at its class level, no answer
    /// recorded), planned from the hero as it stood just before that level. Pure; saves nothing.</summary>
    public async Task<StepPlan> PlanExistingStepAsync(
        CharacterSheet sheet, int level, DndVersion edition, CancellationToken ct, string? chosenSubclass = null)
    {
        var (before, step) = await BeforeStepAsync(sheet, level, edition, ct);
        var plan = (await PlanCoreAsync(before, step.Class, edition, ct,
            chosenSubclass ?? step.Choices.GetValueOrDefault("subclass"))).Plan;
        return plan with { Choices = [.. plan.Choices.Where(c => string.IsNullOrWhiteSpace(step.Choices.GetValueOrDefault(c.Key)))] };
    }

    /// <summary>Records answers for the choices a step at <paramref name="level"/> still owes and replays. A missing or
    /// refused answer throws <see cref="ArgumentException"/>; the input sheet is never changed.</summary>
    public async Task<ReplayResult> AnswerStepAsync(
        CharacterSheet sheet, int level, IReadOnlyDictionary<string, string> answers, DndVersion edition, CancellationToken ct)
    {
        var given = answers.Where(a => !string.IsNullOrWhiteSpace(a.Value)).ToDictionary(a => a.Key, a => a.Value);
        var plan = await PlanExistingStepAsync(sheet, level, edition, ct, given.GetValueOrDefault("subclass"));
        var unlisted = given.Keys.Where(k => plan.Choices.All(c => c.Key != k)).ToList();
        if (unlisted.Count > 0)
            throw new ArgumentException($"Not a choice this level owes: {string.Join(", ", unlisted)}.");
        var missing = plan.Choices.Where(c => !given.ContainsKey(c.Key)).Select(c => c.Label).ToList();
        if (missing.Count > 0)
            throw new ArgumentException($"Missing choice(s) for this level: {string.Join(", ", missing)}.");
        foreach (var c in plan.Choices.Where(c => (!c.FreeText || c.Key == "multiclassTools") && c.Key is not ("asi" or "epicBoon")))
        {
            var count = Split(given[c.Key]).Count();
            if (count != c.Count)
                throw new ArgumentException($"{c.Label} needs {c.Count} pick(s), got {count}.");
        }

        RefuseRepeatedPicks(plan.Choices, given);

        var w = Clone(sheet);
        var step = w.LevelHistory.First(s => s.Level == level);
        foreach (var (key, value) in given) step.Choices[key] = value;
        var result = await ReplayAsync(w, edition, ct);
        var bad = result.Dropped.Where(d => d.Level == level).ToList();
        if (bad.Count > 0)
            throw new ArgumentException(
                $"Choice(s) refused: {string.Join("; ", bad.Select(d => $"{d.Key} '{d.Value}': {d.Reason}"))}.");
        return Forget(result);
    }

    /// <summary>The classes the step at <paramref name="level"/> could be taken in, judged on the hero as it stood just
    /// before that level (what a class edit of that level is checked against).</summary>
    public async Task<IReadOnlyList<ClassOption>> ClassOptionsAtAsync(
        CharacterSheet sheet, int level, DndVersion edition, CancellationToken ct)
    {
        var (before, _) = await BeforeStepAsync(sheet, level, edition, ct);
        return await ClassOptionsAsync(before, edition, ct);
    }

    /// <summary>A class the hero had no levels in before <paramref name="level"/> can only be taken there when its
    /// multiclass prerequisites are met by the hero as it stood just before that level.</summary>
    private async Task CheckPrerequisitesAsync(
        CharacterSheet sheet, int level, string target, DndVersion edition, CancellationToken ct)
    {
        var (before, _) = await BeforeStepAsync(sheet, level, edition, ct);
        if (before.Classes.Count == 0
            || before.Classes.Any(c => string.Equals(c.Class, target, StringComparison.OrdinalIgnoreCase)))
            return;
        var infos = await MulticlassRules.LoadAsync(data, [target, .. before.Classes.Select(c => c.Class)], edition, ct);
        var check = MulticlassRules.CanMulticlassInto(target, before, infos);
        if (!check.Allowed)
            throw new ArgumentException(
                $"{target} can't be taken at level {level}: {check.Reason.Replace("Requires ", "needs ", StringComparison.Ordinal).TrimEnd('.')}.",
                nameof(level));
    }

    /// <summary>The hero as it stood before the step at <paramref name="level"/>, and that step.</summary>
    private async Task<(CharacterSheet Before, LevelStep Step)> BeforeStepAsync(
        CharacterSheet sheet, int level, DndVersion edition, CancellationToken ct)
    {
        var w = Clone(sheet);
        var step = w.LevelHistory.FirstOrDefault(s => s.Level == level)
            ?? throw new ArgumentException($"Level {level} can't be answered: it is not a level taken in this app.", nameof(level));
        w.LevelHistory = [.. w.LevelHistory.Where(s => s.Level < level)];
        return ((await ReplayAsync(w, edition, ct)).Sheet, step);
    }

    private async Task<string> ResolveClassNameAsync(string name, DndVersion edition, CancellationToken ct)
    {
        var known = MulticlassRules.KnownClassesFor(edition)
            .FirstOrDefault(k => string.Equals(k, name?.Trim(), StringComparison.OrdinalIgnoreCase));
        if (known is null || await data.GetClassAsync(known, edition, ct) is null)
            throw new ArgumentException($"{name} is not in the {Label(edition)} books on file.", nameof(name));
        return known;
    }

    /// <summary>A class edit reports the answers it could not keep once, then forgets them: they are removed from the
    /// returned sheet's level history, so later replays do not report them again and a class added back later starts
    /// fresh. Only the edit methods call this; a plain replay never prunes.</summary>
    private static ReplayResult Forget(ReplayResult result)
    {
        foreach (var d in result.Dropped)
        {
            if (result.Sheet.LevelHistory.FirstOrDefault(s => s.Level == d.Level)?.Choices is not { } choices) continue;
            if (d.Key == "swapOut")
            {
                // A swap is one answer in two keys: when the spell to swap out is refused, so is its replacement.
                choices.Remove("swapOut");
                choices.Remove("swapIn");
                continue;
            }
            if (!choices.TryGetValue(d.Key, out var stored)) continue;
            // Only the refused value goes; the key stays while other picks of the same answer are still valid.
            var kept = Split(stored).Where(v => !string.Equals(v, d.Value.Trim(), StringComparison.OrdinalIgnoreCase)).ToList();
            if (string.Equals(stored.Trim(), d.Value.Trim(), StringComparison.OrdinalIgnoreCase) || kept.Count == 0)
                choices.Remove(d.Key);
            else
                choices[d.Key] = string.Join(",", kept);
        }
        return result;
    }

    /// <summary>A choice dropped from a step whose class was changed says which class level was removed.</summary>
    private static ReplayResult Relabel(ReplayResult result, IReadOnlySet<int> changedLevels, string oldClass) =>
        result with
        {
            Dropped =
            [
                .. result.Dropped.Select(d => changedLevels.Contains(d.Level) && d.Reason.StartsWith("Not a choice", StringComparison.Ordinal)
                    ? d with { Reason = $"{oldClass} level removed" }
                    : d),
            ],
        };

    /// <summary>The ability scores as they stand before the next step: starting totals plus the increases recorded so far.</summary>
    private static CharacterSheet ScoresAt(
        Dictionary<string, int> totals, List<(int Level, AbilityIncrease Inc)> increases, List<ClassLevel> classes)
    {
        var t = new Dictionary<string, int>(totals);
        foreach (var (_, inc) in increases)
            if (t.TryGetValue(inc.Key, out var current))
                t[inc.Key] = Math.Max(current, Math.Min(inc.Cap, current + inc.Amount));
        return new CharacterSheet
        {
            Strength = t["STR"], Dexterity = t["DEX"], Constitution = t["CON"],
            Intelligence = t["INT"], Wisdom = t["WIS"], Charisma = t["CHA"],
            Classes = [.. classes],
        };
    }

    /// <summary>The fixed reduced proficiencies a class gives when it is not the hero's first class (armor, weapons, tools
    /// the book names). The skill and tool picks are step choices ("multiclassSkills", "multiclassTools").</summary>
    private static void AddMulticlassProficiencies(CharacterSheet w, MulticlassRules.MulticlassInfo gained)
    {
        foreach (var armor in gained.Armor) AddUnique(w.ArmorProficiencies, Cap(armor));
        foreach (var weapon in gained.Weapons) AddUnique(w.WeaponProficiencies, Cap(weapon));
        foreach (var tool in gained.Tools) AddUnique(w.ToolProficiencies, TitleCase(tool));

        static string Cap(string s) => char.ToUpperInvariant(s[0]) + s[1..];
    }

    // Speed, initiative and armour class of a practice hero, always worked out; a campaign hero's baseline sheet is
    // never touched (this is not called for it).
    private static int ApplyBasics(CharacterSheet w, IReadOnlyList<MagicItemBonuses> items, Dictionary<string, string> breakdowns)
    {
        var baseSpeed = ValueBreakdown.SpeedFor(w);
        w.Speed = ApplyItemSpeed(baseSpeed, items);
        if (w.Speed != baseSpeed && ValueBreakdown.SpeedTextWithItems(baseSpeed, w.Speed, items) is { } speedText)
            breakdowns["speed"] = speedText;
        w.Initiative = CharacterSheet.Modifier(w.Dexterity);
        // Always worked out from the worn armour; armour the catalog lacks keeps the value it had. Armour and shields that
        // are magic items are the worn armour's business (its magic bonus), so they add nothing here.
        if (ValueBreakdown.ArmorClassFor(w) is not { } ac) return 0;
        var acItems = Contributions(items.Where(i => !i.WornGear), i => i.Ac);
        w.ArmorClass = ac + acItems.Sum(i => i.Amount);
        if (acItems.Count > 0 && ValueBreakdown.ArmorClassTextWithItems(w, acItems) is { } acText) breakdowns["ac"] = acText;
        return acItems.Sum(i => i.Amount);
    }

    /// <summary>AC with no armor: 10 + DEX; a Barbarian adds CON, a Monk adds WIS (the better one counts).</summary>
    internal static int UnarmoredClass(CharacterSheet s)
    {
        var dex = CharacterSheet.Modifier(s.Dexterity);
        var best = 10 + dex;
        foreach (var c in s.Classes)
        {
            if (string.Equals(c.Class, "Barbarian", StringComparison.OrdinalIgnoreCase))
                best = Math.Max(best, 10 + dex + CharacterSheet.Modifier(s.Constitution));
            else if (string.Equals(c.Class, "Monk", StringComparison.OrdinalIgnoreCase))
                best = Math.Max(best, 10 + dex + CharacterSheet.Modifier(s.Wisdom));
        }
        return best;
    }

    private async Task ApplyChoiceAsync(
        CharacterSheet w, ClassLevel cl, int level, StepChoice choice, string value, DndVersion edition,
        List<(int Level, AbilityIncrease Inc)> increases, List<DroppedChoice> dropped, List<string> featsTaken, CancellationToken ct)
    {
        var source = $"{cl.Class} {cl.Level}";
        switch (choice.Key)
        {
            case "subclass":
                if (choice.Options.Count > 0 && !choice.Options.Any(o => string.Equals(o.Name, value, StringComparison.OrdinalIgnoreCase)))
                {
                    dropped.Add(new DroppedChoice(level, choice.Key, value, $"{value} is not in the {Label(edition)} books on file"));
                    return;
                }
                cl.Subclass = value;
                // The generic "<Class> Subclass" placeholder is replaced by the chosen subclass. The subclass's own
                // features of this level were already listed from the plan; the subclass shows once, with its source.
                w.Features.RemoveAll(f => f.Name.EndsWith(" Subclass", StringComparison.OrdinalIgnoreCase)
                    && string.Equals(f.Description, source, StringComparison.OrdinalIgnoreCase)
                    || string.Equals(f.Name, $"{cl.Class} Subclass", StringComparison.OrdinalIgnoreCase));
                if (!w.Features.Any(f => string.Equals(f.Name, value, StringComparison.OrdinalIgnoreCase)))
                {
                    var sub = await data.GetSubclassAsync(value, edition, ct);
                    AddFeature(w, value, string.IsNullOrEmpty(sub?.Source) ? $"Subclass, {source}" : $"{sub!.Source}, {source}");
                }
                break;

            case "asi":
            case "epicBoon":
                var epic = choice.Key == "epicBoon";
                if (!TryParseAsi(value, epic, out var feat, out var incs, out var alt, out var error))
                {
                    dropped.Add(new DroppedChoice(level, choice.Key, value, error));
                    return;
                }
                if (feat is not null)
                {
                    // A feat from the books brings its own ability increases (the canonical ability field).
                    var known = choice.Options.FirstOrDefault(o => string.Equals(o.Name, feat, StringComparison.OrdinalIgnoreCase));
                    // With a feat list on file the pick must be on it: a feat the list lacks would be applied without
                    // its ability increases. (With no list at all the form takes a typed name.)
                    if (known is null && choice.Options.Count > 0)
                    {
                        dropped.Add(new DroppedChoice(level, choice.Key, value, $"{feat} is not in the {Label(edition)} books on file"));
                        return;
                    }
                    if (!TryResolveFeatAbility(feat, known, alt, incs, out incs, out error))
                    {
                        dropped.Add(new DroppedChoice(level, choice.Key, value, error));
                        return;
                    }
                    AddFeature(w, feat, $"{(epic ? "Epic Boon" : "Feat")}, {source}");
                    featsTaken.Add(feat);
                }
                foreach (var (key, amount) in incs) increases.Add((level, new AbilityIncrease(key, amount, epic ? EpicBoonCap : ScoreCap, feat is null ? "ASI" : $"{feat} feat")));
                break;

            case "skills":
                foreach (var s in Split(value)) AddUnique(w.SkillProficiencies, s);
                break;

            case "multiclassSkills":
                foreach (var s in Split(value))
                {
                    if (choice.Options.Count > 0 && !choice.Options.Any(o => string.Equals(o.Name, s, StringComparison.OrdinalIgnoreCase)))
                        dropped.Add(new DroppedChoice(level, choice.Key, s, $"{s} is not a skill {cl.Class} offers when multiclassing"));
                    else if (w.SkillProficiencies.Contains(s, StringComparer.OrdinalIgnoreCase))
                        dropped.Add(new DroppedChoice(level, choice.Key, s, $"{s} is already a skill of the hero; pick another"));
                    else AddUnique(w.SkillProficiencies, s);
                }
                break;

            case "multiclassTools":
                foreach (var s in Split(value)) AddUnique(w.ToolProficiencies, s);
                break;

            case "cantrips":
            case "spells":
            case MysticArcanum.ChoiceKey:
                foreach (var s in Split(value)) AddUnique(w.SpellsKnown, s);
                break;

            case "expertise":
                // At level 1 the options list every class skill (the picks are made in the same step), so
                // the real check is against the skills the hero holds once this step's skills were applied.
                foreach (var s in Split(value))
                {
                    if (!w.SkillProficiencies.Contains(s, StringComparer.OrdinalIgnoreCase))
                        dropped.Add(new DroppedChoice(level, choice.Key, s, "Expertise needs a skill the hero is proficient in"));
                    else AddFeature(w, $"{ExpertisePrefix}{s}", source);
                }
                break;

            case "weaponMastery":
                foreach (var s in Split(value)) AddFeature(w, $"{WeaponMasteryPrefix}{s}", source);
                break;

            default: // fightingStyle, maneuvers, metamagic, invocations
                foreach (var s in Split(value)) AddFeature(w, s, $"{choice.Label}, {source}");
                break;
        }
    }

    private static IEnumerable<string> Split(string value) =>
        value.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

    private static void AddUnique(List<string> list, string value)
    {
        if (!list.Contains(value, StringComparer.OrdinalIgnoreCase)) list.Add(value);
    }

    // The weapons of the edition's catalog that have a mastery property and that the class is proficient with, less the
    // masteries the hero already has. The data has no per-class mastery list (the Barbarian's melee-only and the Rogue's
    // finesse/light limits are prose), so those limits are not applied. An unavailable catalog gives an empty list.
    private async Task<IReadOnlyList<CitedOption>> MasteryOptionsAsync(CharacterSheet sheet, ClassData cd, DndVersion edition, CancellationToken ct)
    {
        if (equipment is null) return [];
        try
        {
            var known = sheet.Features.Where(f => f.Name.StartsWith(WeaponMasteryPrefix, StringComparison.OrdinalIgnoreCase))
                .Select(f => f.Name[WeaponMasteryPrefix.Length..].Trim());
            var items = await equipment.GetAsync(edition, ct);
            return [.. WeaponMasteryOptions.For(
                items, cd.Fields.StartingProficiencies, WeaponMasteryOptions.FeatureText(cd.Fields.Entries, "Weapon Mastery"), known).Select(n => new CitedOption(n, n, ""))];
        }
        catch (Exception ex)
        {
            log?.LogError(ex, "Loading the weapon mastery list for {Class} failed", cd.Name);
            return [];
        }
    }

    internal const string WeaponMasteryPrefix = "Weapon Mastery: ";
    private const string ExpertisePrefix = "Expertise: ";

    private static void AddFeature(CharacterSheet w, string name, string description)
    {
        if (w.Features.Any(f => string.Equals(f.Name, name, StringComparison.OrdinalIgnoreCase)
                && string.Equals(f.Description, description, StringComparison.OrdinalIgnoreCase))) return;
        w.Features.Add(new CharacterFeature { Name = name, Description = description });
    }

    /// <summary>"STR+2", "STR+1,CON+1" or "feat:Name|CON+1" (Epic Boon: "Name|CON+1"). Error text when invalid.</summary>
    bool TryParseAsi(
        string value, bool epic, out string? feat, out List<(string Key, int Amount)> incs, out int? alt, out string error)
    {
        feat = null; incs = []; alt = null; error = "";
        var text = value.Trim();
        string? incText = text;
        if (epic || text.StartsWith("feat:", StringComparison.OrdinalIgnoreCase))
        {
            if (text.StartsWith("feat:", StringComparison.OrdinalIgnoreCase)) text = text[5..];
            var parts = text.Split('|', 2);
            feat = parts[0].Trim();
            incText = parts.Length > 1 ? parts[1].Trim() : null;
            if (feat.Length == 0) { error = "No feat name given"; return false; }
            // "#2:" in front of the picks names which of the feat's ability alternatives was taken (1-based).
            if (incText is { Length: > 0 } && incText[0] == '#')
            {
                var colon = incText.IndexOf(':');
                if (colon < 2 || !int.TryParse(incText[1..colon], out var n) || n < 1)
                { error = "The ability alternative is not valid"; return false; }
                alt = n;
                incText = incText[(colon + 1)..];
            }
        }
        if (incText is not null)
            foreach (var token in Split(incText))
            {
                var m = IncreaseRegex().Match(token);
                if (!m.Success) { error = $"'{token}' is not an ability increase like STR+2"; return false; }
                incs.Add((m.Groups[1].Value.ToUpperInvariant(), int.Parse(m.Groups[2].Value)));
            }
        if (feat is null && incs.Count == 0) { error = "No ability increase given"; return false; }
        if (feat is null && incs.Sum(i => i.Amount) > 2) { error = "At most +2 in total"; return false; }
        return true;
    }

    /// <summary>The ability increases a taken feat gives. A feat with ability data (its alternatives from the books)
    /// applies the chosen alternative: fixed increases, plus exactly <c>count</c> different picks from the
    /// <c>choose</c> list, each worth the block's amount. Any other feat keeps a typed pick of at most +1 in total.</summary>
    private static bool TryResolveFeatAbility(
        string feat, CitedOption? known, int? alt, List<(string Key, int Amount)> picked,
        out List<(string Key, int Amount)> result, out string error)
    {
        error = "";
        if (known?.Abilities is not { Count: > 0 } alternatives)
        {
            result = picked;
            if (picked.Sum(i => i.Amount) > 1) { error = "At most +1 in total"; return false; }
            return true;
        }
        result = [];
        if (alternatives.Count > 1 && alt is null)
        {
            error = $"{feat} needs a choice of ability increase: {string.Join(" / ", alternatives.Select(a => a.Describe()))}";
            return false;
        }
        var index = (alt ?? 1) - 1;
        if (index < 0 || index >= alternatives.Count)
        {
            error = $"{feat} has no ability alternative #{index + 1}";
            return false;
        }
        var chosen = alternatives[index];
        result.AddRange(chosen.Fixed.Select(kv => (kv.Key, kv.Value)));
        if (chosen.ChooseFrom.Count == 0) return true;

        var keys = picked.Select(p => p.Key).ToList();
        if (picked.Count != chosen.ChooseCount
            || keys.Distinct(StringComparer.OrdinalIgnoreCase).Count() != keys.Count
            || picked.Any(p => p.Amount != chosen.ChooseAmount || !chosen.ChooseFrom.Contains(p.Key, StringComparer.OrdinalIgnoreCase)))
        {
            error = $"{feat} needs {chosen.ChooseCount} different ability pick(s) from {string.Join(", ", chosen.ChooseFrom)}, +{chosen.ChooseAmount} each";
            return false;
        }
        result.AddRange(picked);
        return true;
    }

    // ---------------------------------------------------------------- derived

    /// <summary>The hit points the books add per level (the <c>hpPerLevel</c> field): a feat the hero took (Tough), the
    /// species and subrace (Dwarven Toughness), counted for every character level, even those before it was gained; and
    /// the subclass (Draconic Bloodline), counted for every level in its own class. Rebuilt on every replay from the
    /// recorded choices, so it never stacks on a saved maximum; the hand-edit difference is taken against the same value.</summary>
    private async Task<int> ExtraHitPointsAsync(
        CharacterSheet w, IEnumerable<string> feats, DndVersion edition, CancellationToken ct,
        List<(string Name, int Amount, int Times)>? sources = null)
    {
        // A baseline hero's hit points already hold what its imported levels earned: only the levels the history added count.
        var baselineClasses = w.Baseline?.Classes ?? [];
        var total = w.Level - (w.Baseline?.Level ?? 0);
        int HistoryLevels(ClassLevel cl) => cl.Level - baselineClasses
            .Where(b => string.Equals(b.Class, cl.Class, StringComparison.OrdinalIgnoreCase)).Sum(b => b.Level);
        async Task<int> Bonus(Domain.Entities.EntityType type, string name, int levels, int characterLevels)
        {
            if (string.IsNullOrWhiteSpace(name)) return 0;
            var found = await data.GetHpPerLevelAsync(type, name.Trim(), edition, ct);
            if (found is null || found.Amount == 0) return 0;
            var times = string.Equals(found.Per, "class", StringComparison.OrdinalIgnoreCase) ? levels : characterLevels;
            sources?.Add((name.Trim(), found.Amount, times));
            return found.Amount * times;
        }

        var extra = 0;
        // A feat the history gave counts every level, the imported ones too ("twice your level when you gain this feat").
        foreach (var feat in feats) extra += await Bonus(Domain.Entities.EntityType.Feat, feat, w.Level, w.Level);
        if (w.Origin is { } origin && !string.IsNullOrWhiteSpace(origin.Species))
        {
            // The species as the creator writes it: "Dwarf" or "Dwarf (Hill Dwarf)" (species and subrace).
            var open = origin.Species.IndexOf(" (", StringComparison.Ordinal);
            var species = open < 0 ? origin.Species : origin.Species[..open];
            extra += await Bonus(Domain.Entities.EntityType.Race, species, total, total);
            if (open >= 0 && origin.Species.EndsWith(')'))
                extra += await Bonus(Domain.Entities.EntityType.Subrace, origin.Species[(open + 2)..^1], total, total);
        }
        foreach (var cl in w.Classes) extra += await Bonus(Domain.Entities.EntityType.Subclass, cl.Subclass, Math.Max(0, HistoryLevels(cl)), total);
        return extra;
    }

    private static void ApplySpellStats(CharacterSheet w, DndVersion edition)
    {
        var slots = MulticlassSlotTableSeeder.SlotsForCasterLevel(MulticlassSpellcasting.ResolveSlotSource(w.Classes, edition), edition);
        var pact = MulticlassSpellcasting.WarlockPact(w.Classes);
        // Pact slots share the single SpellSlots array with the regular ones (existing behaviour; no separate pact field).
        if (pact is not null) slots[pact.SlotLevel - 1] += pact.SlotCount;
        w.SpellSlots = slots;

        string? ability = null;
        foreach (var c in w.Classes)
        {
            if (MulticlassSpellcasting.Classify(c) == CasterType.None) continue;
            ability = MulticlassSpellcasting.SpellcastingAbility(c.Class) ?? MulticlassSpellcasting.SpellcastingAbility(c.Subclass);
            if (ability is not null) break;
        }
        if (ability is null)
        {
            w.SpellcastingAbility = "";
            w.SpellSaveDC = 0;
            w.SpellAttackBonus = 0;
            return;
        }
        var mod = CharacterSheet.Modifier(ability switch
        {
            "Strength" => w.Strength, "Dexterity" => w.Dexterity, "Constitution" => w.Constitution,
            "Intelligence" => w.Intelligence, "Wisdom" => w.Wisdom, _ => w.Charisma,
        });
        w.SpellcastingAbility = ability;
        w.SpellSaveDC = 8 + w.ProficiencyBonus + mod;
        w.SpellAttackBonus = w.ProficiencyBonus + mod;
    }

    private static void AddStartingProficiencies(CharacterSheet w, ClassData cd)
    {
        if (cd.Fields.StartingProficiencies is not { ValueKind: JsonValueKind.Object } obj) return;
        foreach (var (property, list, suffix) in new (string, List<string>, string)[]
        {
            ("armor", w.ArmorProficiencies, " armor"),
            ("weapons", w.WeaponProficiencies, " weapons"),
            ("tools", w.ToolProficiencies, ""),
        })
        {
            if (!obj.TryGetProperty(property, out var arr) || arr.ValueKind != JsonValueKind.Array) continue;
            foreach (var e in arr.EnumerateArray().Where(e => e.ValueKind == JsonValueKind.String))
            {
                var raw = e.GetString()!;
                var name = raw.Equals("shield", StringComparison.OrdinalIgnoreCase) ? "Shields"
                    : property == "weapons" && raw is not ("simple" or "martial") ? TitleCase(raw)
                    : property == "tools" ? TitleCase(raw)
                    : TitleCase(raw) + suffix;
                AddUnique(list, name);
            }
        }
    }

    private static void SetTotals(Dictionary<string, int> totals, CharacterSheet s)
    {
        totals["STR"] = s.Strength; totals["DEX"] = s.Dexterity; totals["CON"] = s.Constitution;
        totals["INT"] = s.Intelligence; totals["WIS"] = s.Wisdom; totals["CHA"] = s.Charisma;
    }

    private static void CopyEngineOwned(CharacterSheet source, CharacterSheet to)
    {
        var from = Clone(source); // deep copy: the target must never share lists with the baseline
        to.Classes = from.Classes;
        to.Strength = from.Strength; to.Dexterity = from.Dexterity; to.Constitution = from.Constitution;
        to.Intelligence = from.Intelligence; to.Wisdom = from.Wisdom; to.Charisma = from.Charisma;
        to.MaxHitPoints = from.MaxHitPoints;
        to.SpellSlots = from.SpellSlots;
        to.SpellcastingAbility = from.SpellcastingAbility;
        to.SpellSaveDC = from.SpellSaveDC;
        to.SpellAttackBonus = from.SpellAttackBonus;
        to.SpellsKnown = from.SpellsKnown;
        to.Features = from.Features;
        to.ArmorProficiencies = from.ArmorProficiencies;
        to.WeaponProficiencies = from.WeaponProficiencies;
        to.ToolProficiencies = from.ToolProficiencies;
        to.SkillProficiencies = from.SkillProficiencies;
        to.Languages = from.Languages;
    }

    private static CharacterSheet Clone(CharacterSheet sheet) =>
        JsonSerializer.Deserialize<CharacterSheet>(JsonSerializer.Serialize(sheet))!;
}
