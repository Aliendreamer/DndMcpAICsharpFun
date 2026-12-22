using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;

using AwesomeAssertions;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Domain.Entities;
using DndMcpAICsharpFun.Domain.Entities.Fields;
using DndMcpAICsharpFun.Features.CharacterAdvice;
using DndMcpAICsharpFun.Features.Equipment;
using DndMcpAICsharpFun.Features.LevelUp;
using DndMcpAICsharpFun.Tests.Resolution;

namespace DndMcpAICsharpFun.Tests.LevelUp;

/// <summary>
/// The safety net for moving level-up code around: every level-up plan of every class at levels 1 to 20 in both
/// editions, the answers given and the sheet they lead to, compared with a recorded file. The keys are written as
/// plain text on purpose: they are stored in saved heroes, so a changed constant must show here.
/// To record again, after a change that is meant: <c>UPDATE_RECORDING=1 dotnet test ... --filter ~LevelPlanRecording</c>.
/// </summary>
public sealed partial class LevelPlanRecordingTests
{
    private const string Recording = "DndMcpAICsharpFun.Tests/LevelUp/Recorded/level-plans.txt";

    private static readonly string[] Keys =
    [
        "skills", "multiclassSkills", "multiclassTools", "maneuvers", "fightingStyle", "subclass", "asi", "epicBoon",
        "metamagic", "expertise", "invocations", "weaponMastery", "cantrips", "spells", "mysticArcanum",
    ];

    private static readonly string[] Classes =
    [
        "Barbarian", "Bard", "Cleric", "Druid", "Fighter", "Monk", "Paladin", "Ranger", "Rogue", "Sorcerer", "Warlock", "Wizard",
    ];

    /// <param name="Levels">The class taken at each character level.</param>
    private sealed record Walk(
        string Name, string Subclass, IReadOnlyList<string> Levels, bool Feats = false, bool Weapons = true,
        bool Rolls = false, bool Swaps = false);

    private static IReadOnlyList<string> Only(string cls) => [.. Enumerable.Repeat(cls, 20)];

    private static IEnumerable<Walk> Walks(DndVersion edition)
    {
        foreach (var cls in Classes)
            // The Barbarian's subclass is one the data does not carry: the "not in the books" note.
            yield return new Walk(cls, cls == "Barbarian" ? "Unwritten Path" : "Plain Path", Only(cls), Swaps: cls == "Warlock");
        yield return new Walk("Fighter / Battle Master", "Battle Master", Only("Fighter"), Rolls: true);
        // The books on file give the Battle Master's features and no maneuver count.
        yield return new Walk("Fighter / Battle Master without a count", "Uncounted Master", [.. Enumerable.Repeat("Fighter", 10)]);
        yield return new Walk("Fighter / Eldritch Knight", "Eldritch Knight", Only("Fighter"));
        yield return new Walk("Rogue / Arcane Trickster", "Arcane Trickster", Only("Rogue"));
        yield return new Walk("Bard / College of Swords", "College of Swords", Only("Bard"));
        // Maneuvers asked for by a feature name, with no progression on file.
        yield return new Walk("Fighter / Old Tactician", "Old Tactician", Only("Fighter"));
        // A subclass held before level 3 (the 2014 Sorcerer picks at 1), for the count a feature name gives there.
        yield return new Walk("Sorcerer / Old Tactician", "Old Tactician", [.. Enumerable.Repeat("Sorcerer", 3)]);
        // A table and a feature name ask for maneuvers at once, with different counts: the table's wins.
        yield return new Walk("Fighter / Drill Master", "Drill Master", [.. Enumerable.Repeat("Fighter", 7)]);
        yield return new Walk("Fighter taking feats", "Plain Path", Only("Fighter"), Feats: true);
        yield return new Walk("Fighter 1, Rogue 6, Bard 6, Warlock 7", "Plain Path",
        [
            "Fighter", .. Enumerable.Repeat("Rogue", 6), .. Enumerable.Repeat("Bard", 6), .. Enumerable.Repeat("Warlock", 7),
        ]);
        if (edition == DndVersion.Edition2024)
            yield return new Walk("Rogue without a weapon list", "Plain Path", Only("Rogue"), Weapons: false);
    }

    [Fact]
    public async Task EveryLevelUpPlan_IsAsRecorded()
    {
        var text = await RecordAsync();

        foreach (var key in Keys)
            text.Should().Contain($"choice {key} ", $"the recording must reach the {key} choice");

        var path = TestPaths.RepoFile(Recording);
        if (Environment.GetEnvironmentVariable("UPDATE_RECORDING") == "1")
        {
            Directory.CreateDirectory(Path.GetDirectoryName(path)!);
            await File.WriteAllTextAsync(path, text, TestContext.Current.CancellationToken);
            return;
        }

        var recorded = (await File.ReadAllTextAsync(path, TestContext.Current.CancellationToken)).ReplaceLineEndings("\n");
        FirstDifference(recorded, text).Should().BeEmpty();
    }

    private static string FirstDifference(string recorded, string now)
    {
        var before = recorded.Split('\n');
        var after = now.Split('\n');
        var walk = "";
        for (var i = 0; i < Math.Max(before.Length, after.Length); i++)
        {
            var was = i < before.Length ? before[i] : "(end of file)";
            var line = i < after.Length ? after[i] : "(end of file)";
            if (was != line) return $"line {i + 1} ({walk}): recorded '{was}', now '{line}'";
            if (was.StartsWith("== ", StringComparison.Ordinal)) walk = was[3..];
        }
        return "";
    }

    private static async Task<string> RecordAsync()
    {
        var books = new[] { ("phb14", DndVersion.Edition2014), ("phb24", DndVersion.Edition2024) };
        var classes = new Dictionary<(string, DndVersion), ClassData>();
        foreach (var (book, edition) in books) Load(classes, book, edition);

        var text = new StringBuilder();
        foreach (var (book, edition) in books)
            foreach (var walk in Walks(edition))
            {
                text.Append($"== {book} | {walk.Name}\n");
                await WalkAsync(text, walk, edition, classes);
            }
        return text.ToString();
    }

    private static async Task WalkAsync(
        StringBuilder text, Walk walk, DndVersion edition, Dictionary<(string, DndVersion), ClassData> classes)
    {
        var ct = TestContext.Current.CancellationToken;
        var engine = new LevelUpEngine(new Data(classes, walk.Subclass), new LevelUpPlanner(), walk.Weapons ? new Weapons() : null);
        var sheet = new CharacterSheet
        {
            BaseScores = new AbilityScores(15, 14, 13, 12, 10, 14),
            // Six skills, so a class whose own skills are not asked for still has enough to take Expertise in twice.
            Origin = new HeroOrigin
            {
                Species = "Human", Background = "Soldier",
                Skills = ["Athletics", "Insight", "Arcana", "History", "Religion", "Nature"],
            },
        };
        ReplayResult? result = null;

        foreach (var cls in walk.Levels)
        {
            var plan = await engine.PlanStepAsync(sheet, cls, edition, ct);
            var step = new LevelStep { Class = cls };
            string? beforeSubclass = null;
            if (plan.Choices.FirstOrDefault(c => c.Key == "subclass") is { } pick)
            {
                // The page plans again once the subclass is picked: record what it asks for then.
                beforeSubclass = string.Join(", ", plan.Choices.Select(c => c.Key));
                plan = await engine.PlanStepAsync(sheet, cls, edition, ct, pick.Options[0].Name);
            }

            text.Append($"-- level {plan.Level}: {plan.Class} {plan.ClassLevel} | hp {plan.HpGain} | d{plan.HitDie}\n");
            if (beforeSubclass is not null) text.Append($"asked before the subclass: {beforeSubclass}\n");
            foreach (var f in plan.Features) text.Append($"gains {f.Name} | {f.Source}\n");
            foreach (var note in plan.Notes) text.Append($"note {note}\n");
            foreach (var choice in plan.Choices)
            {
                var answer = Answer(choice, sheet, step, walk);
                step.Choices[choice.Key] = answer;
                text.Append($"choice {choice.Key} | {choice.Kind} | {choice.Label} | count {choice.Count} | ")
                    .Append($"{(choice.FreeText ? "typed allowed" : "list only")}\n");
                text.Append($"  options: {Names(choice.Options.Select(o => o.Name))}\n");
                if (choice.Options.Count > 0)
                    text.Append($"  from: {string.Join("; ", choice.Options.Select(o => o.Source).Distinct())}\n");
                if (choice.Taken is not null) text.Append($"  taken: {Names(choice.Taken)}\n");
                text.Append($"  answer: {answer}\n");
            }

            if (walk.Rolls && plan.Level % 4 == 2)
            {
                step.HpRoll = 1 + plan.Level % plan.HitDie;
                text.Append($"hp roll {step.HpRoll}\n");
            }
            if (walk.Swaps && plan.Level % 5 == 0)
            {
                var swapOut = sheet.SpellsKnown.First(s => s.Contains(" spell ", StringComparison.Ordinal));
                step.Choices["swapOut"] = swapOut;
                step.Choices["swapIn"] = $"Swapped spell {plan.Level}";
                text.Append($"swap {swapOut} for Swapped spell {plan.Level}\n");
            }

            result = await engine.ApplyStepAsync(sheet, step, edition, ct);
            sheet = result.Sheet;
        }

        result!.Dropped.Should().BeEmpty(walk.Name);
        result.Pending.Should().BeEmpty(walk.Name);
        result.MissingClasses.Should().BeEmpty(walk.Name);

        text.Append("-- sheet\n");
        text.Append($"classes {string.Join("; ", sheet.Classes.Select(c => $"{c.Class} {c.Level} {c.Subclass}"))}\n");
        text.Append($"scores STR {sheet.Strength} DEX {sheet.Dexterity} CON {sheet.Constitution} ")
            .Append($"INT {sheet.Intelligence} WIS {sheet.Wisdom} CHA {sheet.Charisma}\n");
        text.Append($"max hp {sheet.MaxHitPoints}\n");
        text.Append($"spell slots {string.Join(' ', sheet.SpellSlots)} | {sheet.SpellcastingAbility} ")
            .Append($"DC {sheet.SpellSaveDC} attack {sheet.SpellAttackBonus}\n");
        text.Append($"armor {Names(sheet.ArmorProficiencies)}\n");
        text.Append($"weapons {Names(sheet.WeaponProficiencies)}\n");
        text.Append($"skills {Names(sheet.SkillProficiencies)}\n");
        text.Append($"tools {Names(sheet.ToolProficiencies)}\n");
        text.Append($"spells {Names(sheet.SpellsKnown)}\n");
        foreach (var f in sheet.Features) text.Append($"feature {f.Name} | {f.Description}\n");
        foreach (var warning in result.Warnings) text.Append($"warning {warning}\n");
    }

    // ---------------------------------------------------------------- answering

    private static readonly string[] Abilities = ["STR", "DEX", "CON", "INT", "WIS", "CHA"];

    private static int Score(CharacterSheet s, string ability) => ability switch
    {
        "STR" => s.Strength, "DEX" => s.Dexterity, "CON" => s.Constitution,
        "INT" => s.Intelligence, "WIS" => s.Wisdom, _ => s.Charisma,
    };

    private static IEnumerable<string> Picks(LevelStep step, params string[] keys) =>
        keys.SelectMany(k => step.Choices.GetValueOrDefault(k, "").Split(',', StringSplitOptions.RemoveEmptyEntries));

    /// <summary>The first options not taken, in the order a player answers: an earlier pick of the step counts.</summary>
    private static string Answer(StepChoice choice, CharacterSheet sheet, LevelStep step, Walk walk)
    {
        var taken = new HashSet<string>(choice.Taken ?? [], StringComparer.OrdinalIgnoreCase);
        var open = choice.Options.Where(o => !taken.Contains(o.Name)).ToList();

        if (choice.Key == "epicBoon")
            return $"{open[0].Name}|{Abilities.First(a => Score(sheet, a) < 30)}+1";
        if (choice.Key == "asi")
        {
            if (walk.Feats) return FeatAnswer(open[0].Name);
            var room = Abilities.Where(a => Score(sheet, a) <= 18).ToList();
            // Both shapes of an increase: two to one score, or one each to two.
            return sheet.Level % 8 == 3 ? $"{room[0]}+2" : $"{room[0]}+1,{room[1]}+1";
        }

        var names = open.Select(o => o.Name);
        if (choice.Key == "expertise")
        {
            // Only a skill the hero has once this step's skills are applied.
            var held = sheet.SkillProficiencies.Concat(sheet.Origin!.Skills).Concat(Picks(step, "skills", "multiclassSkills"))
                .ToHashSet(StringComparer.OrdinalIgnoreCase);
            names = names.Where(held.Contains);
        }
        var already = Picks(step, "skills", "multiclassSkills", "cantrips", "spells", "mysticArcanum")
            .ToHashSet(StringComparer.OrdinalIgnoreCase);
        if (choice.Key != "expertise") names = names.Where(n => !already.Contains(n));

        var picks = choice.Options.Count == 0
            ? Enumerable.Range(1, choice.Count).Select(i => $"Typed {choice.Key} {sheet.Level + 1}-{i}").ToList()
            : names.Take(choice.Count).ToList();
        picks.Should().HaveCount(choice.Count, $"the test data needs enough options for {choice.Key}");
        return string.Join(",", picks);
    }

    // One answer for each shape a feat's ability data can have.
    private static string FeatAnswer(string feat) => feat switch
    {
        "Feat 03" => "feat:Feat 03|WIS+1",
        "Feat 04" => "feat:Feat 04|#2:CHA+1",
        "Feat 05" => "feat:Feat 05|CON+1",
        _ => $"feat:{feat}",
    };

    // ---------------------------------------------------------------- readable lists

    [GeneratedRegex(@"^(.*?)(\d+)$")]
    private static partial Regex Numbered();

    /// <summary>The names in order, with a run of numbered ones written as "Spell 01..40".</summary>
    private static string Names(IEnumerable<string> names)
    {
        var parts = new List<string>();
        var (prefix, width, first, last) = ("", 0, 0, 0);
        foreach (var name in names)
        {
            var m = Numbered().Match(name);
            var digits = m.Groups[2].Value;
            if (m.Success && parts.Count > 0 && width == digits.Length && prefix == m.Groups[1].Value && int.Parse(digits) == last + 1)
            {
                last++;
                parts[^1] = $"{prefix}{first.ToString().PadLeft(width, '0')}..{digits}";
                continue;
            }
            parts.Add(name);
            (prefix, width) = m.Success ? (m.Groups[1].Value, digits.Length) : ("", 0);
            first = last = m.Success ? int.Parse(digits) : 0;
        }
        return parts.Count == 0 ? "(none)" : string.Join("; ", parts);
    }

    // ---------------------------------------------------------------- data

    private static void Load(Dictionary<(string, DndVersion), ClassData> classes, string book, DndVersion edition)
    {
        using var doc = JsonDocument.Parse(File.ReadAllText(TestPaths.RepoFile($"books/canonical/{book}.json")));
        foreach (var e in doc.RootElement.GetProperty("entities").EnumerateArray())
        {
            if (e.GetProperty("type").GetString() != "Class") continue;
            var name = e.GetProperty("name").GetString()!;
            if (!Classes.Contains(name)) continue;
            var rules = MulticlassFixtures.Fields(name, edition);
            var fields = e.GetProperty("fields").Deserialize<ClassFields>()! with
            {
                Multiclassing = rules?.Multiclassing, PrimaryAbility = rules?.PrimaryAbility,
            };
            classes[(name, edition)] = new ClassData(name, edition, fields, Table(name, edition));
        }
        classes.Keys.Count(k => k.Item2 == edition).Should().Be(Classes.Length, $"{book} must have every class");
    }

    private static int[] N(string counts) => [.. counts.Split(' ').Select(int.Parse)];

    private static IReadOnlyList<ProgressionRow> Table(string name, DndVersion edition)
    {
        var is2024 = edition == DndVersion.Edition2024;
        var cantrips = name switch
        {
            "Bard" or "Druid" or "Warlock" => N("2 2 2 3 3 3 3 3 3 4 4 4 4 4 4 4 4 4 4 4"),
            "Cleric" or "Wizard" => N("3 3 3 4 4 4 4 4 4 5 5 5 5 5 5 5 5 5 5 5"),
            "Sorcerer" => N("4 4 4 5 5 5 5 5 5 6 6 6 6 6 6 6 6 6 6 6"),
            _ => null,
        };
        var known = is2024 ? null : name switch
        {
            "Bard" => N("4 5 6 7 8 9 10 11 12 14 15 15 16 18 19 19 20 22 22 22"),
            "Ranger" => N("0 2 3 3 4 4 5 5 6 6 7 7 8 8 9 9 10 10 11 11"),
            "Sorcerer" => N("2 3 4 5 6 7 8 9 10 11 12 12 13 13 14 14 15 15 15 15"),
            "Warlock" => N("2 3 4 5 6 7 8 9 10 10 11 11 12 12 13 13 14 14 15 15"),
            _ => null,
        };
        var prepared = !is2024 ? null : name switch
        {
            "Bard" or "Cleric" or "Druid" or "Wizard" => N("4 5 6 7 9 10 11 12 14 15 16 16 17 17 18 18 19 20 21 22"),
            "Sorcerer" => N("2 4 6 7 9 10 11 12 14 15 16 16 17 17 18 18 19 20 21 22"),
            "Paladin" or "Ranger" => N("2 3 4 5 6 6 7 7 9 9 10 10 11 11 12 12 14 14 15 15"),
            "Warlock" => N("2 3 4 5 6 7 8 9 10 10 11 11 12 12 13 13 14 14 15 15"),
            _ => null,
        };
        var invocations = name != "Warlock" ? null
            : is2024 ? N("1 3 3 3 5 5 6 6 7 7 7 8 8 8 9 9 9 10 10 10")
            : N("0 2 2 2 3 3 4 4 5 5 5 6 6 6 7 7 7 8 8 8");
        // The 2024 Paladin, Ranger and Rogue have no column: the feature's text gives their count.
        var mastery = !is2024 ? null : name switch
        {
            "Fighter" => N("3 3 3 4 4 4 4 4 4 5 5 5 5 5 5 6 6 6 6 6"),
            "Barbarian" => N("2 2 2 3 3 3 3 3 3 4 4 4 4 4 4 4 4 4 4 4"),
            _ => null,
        };
        if (cantrips is null && known is null && prepared is null && invocations is null && mastery is null) return [];
        return
        [
            .. Enumerable.Range(1, 20).Select(l => new ProgressionRow(
                l, cantrips?[l - 1], known?[l - 1], prepared?[l - 1], invocations?[l - 1], mastery?[l - 1])),
        ];
    }

    /// <summary>Forty weapons with a mastery, mixed so each class's proficiencies keep a different part.</summary>
    private sealed class Weapons : IEquipmentCatalog
    {
        public Task<IReadOnlyList<CatalogItem>> GetAsync(DndVersion edition, CancellationToken ct) =>
            Task.FromResult<IReadOnlyList<CatalogItem>>(
            [
                .. Enumerable.Range(1, 40).Select(i => new CatalogItem(
                    $"Weapon {i:00}", i % 5 == 0 ? "Ranged Weapon" : "Melee Weapon", "Mundane", "XPHB",
                    WeaponCategory: i % 2 == 0 ? "martial" : "simple", HasMastery: true,
                    Properties: i % 3 == 0 ? ["F"] : i % 4 == 0 ? ["L"] : [])),
            ]);
    }

    private sealed class Data(Dictionary<(string, DndVersion), ClassData> classes, string walkSubclass) : IClassDataSource
    {
        public Task<ClassData?> GetClassAsync(string className, DndVersion edition, CancellationToken ct) =>
            Task.FromResult(classes.GetValueOrDefault((className, edition)));

        public Task<SubclassFields?> GetSubclassAsync(string subclass, DndVersion edition, CancellationToken ct) =>
            Task.FromResult(Subclass(subclass, edition));

        public Task<HpPerLevel?> GetHpPerLevelAsync(EntityType type, string name, DndVersion edition, CancellationToken ct) =>
            Task.FromResult(type == EntityType.Feat && name == "Feat 02" ? new HpPerLevel(2, "character") : null);

        public Task<IReadOnlyList<CitedOption>> OptionsAsync(
            ChoiceListKind kind, string className, int spellLevel, DndVersion edition, CancellationToken ct)
        {
            IReadOnlyList<CitedOption> options = kind switch
            {
                // Names carry the class (and spell level) the engine asked with, so a changed argument shows.
                ChoiceListKind.Cantrip => Forty($"{className} cantrip "),
                ChoiceListKind.Spell => Forty($"{className} spell {spellLevel}-"),
                ChoiceListKind.FightingStyle => Forty($"{className} style "),
                ChoiceListKind.Subclass => [Option(walkSubclass), .. Forty("Subclass ").Skip(1)],
                ChoiceListKind.Feat => [.. Forty("Feat ").Select(WithAbilities)],
                _ => Forty($"{kind} "),
            };
            return Task.FromResult(options);
        }

        private static CitedOption Option(string name) => new(name, name, "Test book");

        private static IReadOnlyList<CitedOption> Forty(string prefix) =>
            [.. Enumerable.Range(1, 40).Select(i => Option($"{prefix}{i:00}"))];

        private static CitedOption WithAbilities(CitedOption feat) => feat.Name switch
        {
            "Feat 02" => feat with { Abilities = [Fixed("STR")] },
            "Feat 03" => feat with { Abilities = [Choose("INT", "WIS")] },
            "Feat 04" => feat with { Abilities = [Fixed("CON"), Choose("CHA", "DEX")] },
            _ => feat,
        };

        private static FeatAbility Fixed(string key) => new(new Dictionary<string, int> { [key] = 1 }, [], 0);

        private static FeatAbility Choose(params string[] from) => new(new Dictionary<string, int>(), from, 1);

        private static SubclassFields? Subclass(string name, DndVersion edition)
        {
            var source = edition == DndVersion.Edition2024 ? "XPHB" : "PHB";
            SubclassFields Make(string cls, string extra, params (string Feature, int Level)[] features)
            {
                var refs = string.Join(",", features.Select(f => $"\"{f.Feature}|{cls}|{source}|{name}|{source}|{f.Level}\""));
                var json = $$"""{"className":"{{cls}}","source":"{{source}}","subclassFeatures":[{{refs}}]{{extra}}}""";
                return JsonSerializer.Deserialize<SubclassFields>(json)!;
            }

            // Third casters: 2014 has the two progressions, 2024 the "Spells Prepared" table column.
            string Casting() => edition == DndVersion.Edition2024
                ? ",\"cantripProgression\":[0,0,2,2,2,2,2,2,2,3,3,3,3,3,3,3,3,3,3,3],\"subclassTableGroups\":[{\"colLabels\":[\"Spells Prepared\"],"
                    + "\"rows\":[[0],[0],[3],[4],[4],[4],[5],[6],[6],[7],[8],[8],[9],[10],[10],[11],[11],[11],[12],[13]]}]"
                : ",\"cantripProgression\":[0,0,2,2,2,2,2,2,2,3,3,3,3,3,3,3,3,3,3,3],"
                    + "\"spellsKnownProgression\":[0,0,3,4,4,4,5,6,6,7,8,8,9,10,10,11,11,11,12,13]";

            return name switch
            {
                "Plain Path" => Make("Any", "", ("Path Start", 1), ("Path Start", 2), ("Path Start", 3), ("Path Step", 7), ("Path End", 15)),
                "Battle Master" => Make(
                    "Fighter", ",\"optionalfeatureProgression\":[{\"featureType\":[\"MV:B\"],\"progression\":{\"3\":3,\"7\":5,\"10\":7,\"15\":9}}]",
                    ("Combat Superiority", 3), ("Know Your Enemy", 7)),
                "Uncounted Master" => Make("Fighter", "", ("Battle Master", 3), ("Improved Combat Superiority", 10)),
                "Eldritch Knight" => Make("Fighter", Casting(), ("Weapon Bond", 3), ("War Magic", 7)),
                "Arcane Trickster" => Make("Rogue", Casting(), ("Mage Hand Legerdemain", 3), ("Magical Ambush", 9)),
                "College of Swords" => Make(
                    "Bard", ",\"optionalfeatureProgression\":[{\"featureType\":[\"FS:B\"],\"progression\":{\"3\":1}}]",
                    ("Blade Flourish", 3), ("Extra Attack", 6)),
                "Old Tactician" => Make("Fighter", "", ("Extra Maneuvers", 3), ("Extra Maneuvers", 7), ("Extra Maneuvers", 10)),
                "Drill Master" => Make(
                    "Fighter", ",\"optionalfeatureProgression\":[{\"featureType\":[\"MV:B\"],\"progression\":{\"7\":3}}]",
                    ("Extra Maneuvers", 7)),
                _ => null,
            };
        }
    }
}
