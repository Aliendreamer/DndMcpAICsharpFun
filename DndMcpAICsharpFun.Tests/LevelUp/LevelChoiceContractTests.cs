using System.Reflection;
using System.Text.Json;

using AwesomeAssertions;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Domain.Entities.Fields;
using DndMcpAICsharpFun.Features.CharacterAdvice;
using DndMcpAICsharpFun.Features.Equipment;
using DndMcpAICsharpFun.Features.LevelUp;
using DndMcpAICsharpFun.Features.LevelUp.Choices;

namespace DndMcpAICsharpFun.Tests.LevelUp;

/// <summary>
/// What every kind of choice guarantees, one case per key: offered options are accepted and change the sheet, a wrong
/// number of picks is refused, and so is what the hero already has and the same pick twice. A new kind needs a case.
/// </summary>
public sealed class LevelChoiceContractTests
{
    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    /// <param name="Hero">The hero before the level.</param>
    /// <param name="OnSheet">True when the pick is on the sheet.</param>
    /// <param name="Subclass">The subclass picked in this step, for a kind the subclass decides.</param>
    /// <param name="HasTaken">The hero already has something this choice could give.</param>
    /// <param name="ListsTaken">What the hero has stays among the options, shown as taken.</param>
    private sealed record Case(
        DndVersion Edition, string Class, Func<CharacterSheet> Hero, Func<CharacterSheet, string, bool> OnSheet,
        string? Subclass = null, bool HasTaken = true, bool ListsTaken = true);

    private static bool Feature(CharacterSheet s, string name) => s.Features.Any(f => f.Name == name);

    private static Case Named(DndVersion edition, string cls, Func<CharacterSheet> hero, string? subclass = null) =>
        new(edition, cls, hero, Feature, subclass);

    private static readonly Dictionary<string, Case> Cases = new()
    {
        ["skills"] = new(DndVersion.Edition2014, "Fighter", () => Newcomer("Athletics"),
            (s, p) => s.SkillProficiencies.Contains(p)),
        ["multiclassSkills"] = new(DndVersion.Edition2014, "Bard", () => Held("Fighter", "", 1, s => s.SkillProficiencies = ["Stealth", "Insight"]),
            (s, p) => s.SkillProficiencies.Contains(p)),
        ["multiclassTools"] = new(DndVersion.Edition2014, "Bard", () => Held("Fighter", "", 1, s => s.ToolProficiencies = ["Lute"]),
            (s, p) => s.ToolProficiencies.Contains(p), ListsTaken: false),
        ["maneuvers"] = Named(DndVersion.Edition2014, "Fighter", () => Held("Fighter", "", 2, With("Parry")), "Battle Master"),
        ["fightingStyle"] = Named(DndVersion.Edition2014, "Paladin", () => Held("Paladin", "", 1, With("Defense"))),
        ["subclass"] = new(DndVersion.Edition2014, "Fighter", () => Held("Fighter", "", 2),
            (s, p) => s.Classes.Any(c => c.Subclass == p), HasTaken: false),
        ["asi"] = new(DndVersion.Edition2014, "Fighter", () => Held("Fighter", "Champion", 3, With("Alert")),
            (s, p) => s.Strength == 17),
        ["epicBoon"] = new(DndVersion.Edition2024, "Fighter", () => Held("Fighter", "Champion", 18, With("Boon of Fate")),
            (s, p) => Feature(s, p.Split('|')[0]) && s.Strength == 16),
        ["metamagic"] = Named(DndVersion.Edition2024, "Sorcerer", () => Held("Sorcerer", "", 1, With("Careful Spell"))),
        ["expertise"] = new(DndVersion.Edition2014, "Rogue", () => Held("Rogue", "Thief", 5, s =>
            {
                s.SkillProficiencies = ["Stealth", "Perception", "Acrobatics", "Insight", "Arcana"];
                With("Expertise: Stealth")(s);
            }),
            (s, p) => Feature(s, $"Expertise: {p}")),
        ["invocations"] = Named(DndVersion.Edition2014, "Warlock", () => Held("Warlock", "", 1, With("Agonizing Blast"))),
        ["weaponMastery"] = new(DndVersion.Edition2024, "Fighter", () => Held("Wizard", "", 1, With("Weapon Mastery: Longsword")),
            (s, p) => Feature(s, $"Weapon Mastery: {p}"), ListsTaken: false),
        ["cantrips"] = new(DndVersion.Edition2014, "Wizard", () => Held("Fighter", "", 1, s => s.SpellsKnown = ["Cantrip 1"]),
            (s, p) => s.SpellsKnown.Contains(p)),
        ["spells"] = new(DndVersion.Edition2014, "Wizard", () => Held("Fighter", "", 1, s => s.SpellsKnown = ["Spell 1"]),
            (s, p) => s.SpellsKnown.Contains(p)),
        ["mysticArcanum"] = new(DndVersion.Edition2014, "Warlock", () => Held("Warlock", "", 10, s => s.SpellsKnown = ["Spell 1"]),
            (s, p) => s.SpellsKnown.Contains(p)),
    };

    public static TheoryData<string> Kinds()
    {
        var engine = Engine();
        return [.. ChoiceKeys.Choices.Union(engine.Kinds.Select(k => k.Key))];
    }

    [Theory]
    [MemberData(nameof(Kinds))]
    public Task EveryKindOfChoice_KeepsItsGuarantees(string key) => CheckAsync(Engine(), key);

    [Fact]
    public void EveryKeyInChoiceKeys_IsAChoiceOrAKnownOtherAnswer()
    {
        var keys = typeof(ChoiceKeys).GetFields(BindingFlags.Public | BindingFlags.Static)
            .Where(f => f.IsLiteral).Select(f => (string)f.GetRawConstantValue()!);

        keys.Should().BeEquivalentTo([.. ChoiceKeys.Choices, "swapOut", "swapIn", "hpRoll"]);
    }

    [Fact]
    public void EachKey_HasOneClass() =>
        Engine().Kinds.Select(k => k.Key).Should().BeEquivalentTo(ChoiceKeys.Choices);

    // The shared check itself: it must notice a kind that breaks a guarantee.
    [Theory]
    [InlineData(true, "*maneuvers: offered options must be accepted*")]
    [InlineData(false, "*maneuvers: * must be on the sheet*")]
    public async Task ABrokenKind_FailsTheSharedCheck_ByName(bool refusesItsOptions, string failure)
    {
        var good = Engine();
        var engine = new LevelUpEngine(Data(), new LevelUpPlanner(), new Weapons())
        {
            Kinds = [.. good.Kinds.Where(k => k.Key != "maneuvers"), new Broken(refusesItsOptions)],
        };

        var act = () => CheckAsync(engine, "maneuvers");

        (await act.Should().ThrowAsync<Exception>()).WithMessage(failure);
    }

    private sealed class Broken(bool refusesItsOptions) : ILevelChoice
    {
        public string Key => "maneuvers";

        public async Task<ChoiceOffer> OfferAsync(LevelChoiceContext ctx, CancellationToken ct)
        {
            var options = await ctx.OptionsAsync(ChoiceListKind.Maneuver, ct);
            return new ChoiceOffer(
                new StepChoice(Key, OpenChoiceKind.ClassSpecific, "Maneuvers", 3, options, true, ctx.Owned(options)), []);
        }

        public string? Refuse(StepChoice choice, string answer) => refusesItsOptions ? "no" : null;

        public Task ApplyAsync(ApplyContext ctx, StepChoice choice, string answer, CancellationToken ct) => Task.CompletedTask;
    }

    // ---------------------------------------------------------------- the check

    private static async Task CheckAsync(LevelUpEngine engine, string key)
    {
        Cases.Should().ContainKey(key, $"every kind of choice needs a case here; {key} has none");
        var c = Cases[key];
        var hero = c.Hero();
        var plan = await engine.PlanStepAsync(hero, c.Class, c.Edition, Ct, c.Subclass);
        var choice = plan.Choices.Should().ContainSingle(x => x.Key == key, $"{key}: the case must ask for it").Subject;
        var answers = Answers(plan, hero, c);

        var picks = answers[key].Split(',');
        var result = await FluentActions.Awaiting(() => ApplyAsync(engine, c, hero, answers))
            .Should().NotThrowAsync($"{key}: offered options must be accepted");
        foreach (var pick in picks)
        {
            c.OnSheet(hero, pick).Should().BeFalse($"{key}: {pick} must be new to the hero");
            c.OnSheet(result.Which.Sheet, pick).Should().BeTrue($"{key}: {pick} must be on the sheet");
        }

        if (key is "asi" or "epicBoon")
        {
            var feat = choice.Taken!.Single();
            await RefusedAsync(key == "asi" ? "STR+2,CON+1" : "Boon of Skill|STR+1,CON+1", "too many", "*");
            await RefusedAsync("", "too few", "Missing choice*");
            await RefusedAsync(key == "asi" ? $"feat:{feat}" : $"{feat}|STR+1", "already on the hero", "*already on the hero*");
            return;
        }

        var count = choice.Count;
        var open = Open(choice);
        var names = open.Count > 0 ? open : [.. Enumerable.Range(1, count + 1).Select(i => $"Typed {i}")];
        await RefusedAsync(string.Join(",", names.Take(count - 1)), "too few",
            count == 1 ? "Missing choice*" : $"{choice.Label} needs {count} pick(s), got {count - 1}.");
        await RefusedAsync(string.Join(",", names.Take(count + 1)), "too many",
            $"{choice.Label} needs {count} pick(s), got {count + 1}.");
        // The right number of picks with one of them twice; a single pick can only be doubled.
        await RefusedAsync(count > 1 ? string.Join(",", picks.Skip(1).Prepend(picks[1])) : $"{picks[0]},{picks[0]}",
            "the same pick twice", "*");

        if (!c.HasTaken) return;
        var offered = choice.Options.Select(o => o.Name).ToHashSet(StringComparer.OrdinalIgnoreCase);
        var taken = (choice.Taken ?? []).FirstOrDefault(t => !c.ListsTaken || offered.Contains(t));
        taken.Should().NotBeNull($"{key}: what the hero has must be shown as taken");
        await RefusedAsync(string.Join(",", picks.Skip(1).Prepend(taken!)), "already on the hero", $"*{taken}*");

        async Task RefusedAsync(string answer, string why, string message)
        {
            var changed = new Dictionary<string, string>(answers) { [key] = answer };
            var act = () => ApplyAsync(engine, c, hero, changed);
            (await act.Should().ThrowAsync<ArgumentException>($"{key}: {why} must be refused ('{answer}')"))
                .WithMessage(message);
        }
    }

    private static Task<ReplayResult> ApplyAsync(
        LevelUpEngine engine, Case c, CharacterSheet hero, IReadOnlyDictionary<string, string> answers) =>
        engine.ApplyStepAsync(hero, new LevelStep { Class = c.Class, Choices = new(answers) }, c.Edition, Ct);

    private static List<string> Open(StepChoice choice) =>
        [.. choice.Options.Select(o => o.Name).Where(n => choice.Taken?.Contains(n, StringComparer.OrdinalIgnoreCase) != true)];

    /// <summary>Answers for every choice of the step, in their order, as a player gives them: a later pick can lean on
    /// an earlier one.</summary>
    private static Dictionary<string, string> Answers(StepPlan plan, CharacterSheet hero, Case c)
    {
        var answers = new Dictionary<string, string>();
        var used = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach (var choice in plan.Choices)
        {
            var names = Open(choice);
            if (choice.Key == "subclass" && c.Subclass is not null) names = [c.Subclass];
            if (choice.Key == "expertise")
                names = [.. names.Where(n => hero.SkillProficiencies.Contains(n) || used.Contains(n))];
            else names = [.. names.Where(n => !used.Contains(n))];

            var picks = choice.Key switch
            {
                "asi" => ["STR+2"],
                "epicBoon" => [$"{names[0]}|STR+1"],
                _ when choice.Options.Count == 0 => [.. Enumerable.Range(1, choice.Count).Select(i => $"Typed {i}")],
                _ => names.Take(choice.Count).ToList(),
            };
            picks.Should().HaveCount(choice.Count, $"{choice.Key}: the test data needs enough options");
            used.UnionWith(picks);
            answers[choice.Key] = string.Join(",", picks);
        }
        return answers;
    }

    // ---------------------------------------------------------------- heroes and books

    private static CharacterSheet Newcomer(params string[] skills) => new()
    {
        BaseScores = new AbilityScores(15, 14, 14, 13, 12, 14),
        Origin = new HeroOrigin { Species = "Human", Background = "Soldier", Skills = [.. skills] },
    };

    private static CharacterSheet Held(string cls, string subclass, int level, Action<CharacterSheet>? more = null)
    {
        var s = new CharacterSheet { Strength = 15, Dexterity = 14, Constitution = 14, Intelligence = 13, Wisdom = 13, Charisma = 16 };
        s.SetSingleClass(cls, subclass, level);
        more?.Invoke(s);
        // An imported hero levels up from a copy of its sheet, as HeroLevelUpService prepares it.
        s.Baseline = JsonSerializer.Deserialize<CharacterSheet>(JsonSerializer.Serialize(s));
        return s;
    }

    private static Action<CharacterSheet> With(string feature) =>
        s => s.Features.Add(new CharacterFeature { Name = feature, Description = "earlier" });

    private static MulticlassEngineTests.FakeClassData Data()
    {
        static IReadOnlyList<CitedOption> Listed(params string[] names) => [.. names.Select(n => new CitedOption(n, n, "PHB"))];
        var data = new MulticlassEngineTests.FakeClassData();
        data.Subclasses["Battle Master"] = JsonSerializer.Deserialize<SubclassFields>(
            """{"className":"Fighter","optionalfeatureProgression":[{"featureType":["MV:B"],"progression":{"3":3}}]}""")!;
        data.Options[ChoiceListKind.Subclass] = Listed("Champion", "Battle Master");
        data.Options[ChoiceListKind.Maneuver] = Listed("Parry", "Rally", "Riposte", "Brace", "Ambush");
        data.Options[ChoiceListKind.FightingStyle] = Listed("Defense", "Dueling", "Archery");
        data.Options[ChoiceListKind.Metamagic] = Listed("Careful Spell", "Distant Spell", "Subtle Spell", "Twinned Spell");
        data.Options[ChoiceListKind.Invocation] = Listed("Agonizing Blast", "Devil's Sight", "Mask", "Eyes", "Voice");
        data.Options[ChoiceListKind.EpicBoon] = Listed("Boon of Fate", "Boon of Skill");
        data.Options[ChoiceListKind.Spell] = Listed([.. Enumerable.Range(1, 10).Select(i => $"Spell {i}")]);
        return data;
    }

    private static LevelUpEngine Engine() => new(Data(), new LevelUpPlanner(), new Weapons());

    private sealed class Weapons : IEquipmentCatalog
    {
        public Task<IReadOnlyList<CatalogItem>> GetAsync(DndVersion edition, CancellationToken ct) =>
            Task.FromResult<IReadOnlyList<CatalogItem>>(
            [
                .. new[] { "Longsword", "Battleaxe", "Flail", "Glaive", "Lance" }.Select(n => new CatalogItem(
                    n, "Melee Weapon", "Mundane", "XPHB", WeaponCategory: "martial", HasMastery: true)),
            ]);
    }
}
