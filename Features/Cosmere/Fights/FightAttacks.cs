using System.Globalization;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.RegularExpressions;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Cosmere.Heroes;
using DndMcpAICsharpFun.Features.Cosmere.Play;
using DndMcpAICsharpFun.Features.Dice;

namespace DndMcpAICsharpFun.Features.Cosmere.Fights;

/// <summary>What a page asks to roll. It holds no face and no result: those are the server's.</summary>
/// <param name="Skill">A hero's, whose modifier counts for the test and for the damage; null for none, and for an adversary.</param>
/// <param name="Bonus">To the test; an adversary's whole modifier.</param>
/// <param name="Dice">How many damage dice; 0 when the attack does no damage by dice.</param>
/// <param name="DamageBonus">To a hit's damage; an adversary's whole modifier.</param>
/// <param name="Type">The damage type, one of the handbook's.</param>
public sealed record AttackAsk(
    int Attacker, IReadOnlyList<int> Targets, string Name, string? Skill, int Bonus, int Dice, int Size, int DamageBonus, string Type,
    CosmereNumber Against = CosmereNumber.PhysicalDefense, Edge D20 = Edge.None, Edge Plot = Edge.None, bool Stakes = false,
    int MoreOpportunity = 0, int MoreComplication = 0);

/// <summary>An attack as it was rolled. What it does to a target follows from the test at that moment, since another face can
/// still be kept or an Opportunity spent; it reaches the target only when someone gives it.</summary>
/// <param name="Name">What the attacker used. It can be a secret item, so only its owner and the DMs read it.</param>
public sealed record FightAttack(
    int Id, int Attacker, string Name, TestRoll Test, DamageDice Damage, CosmereNumber Against, IReadOnlyList<AttackTarget> Targets);

/// <param name="Lessened">The target's deflect takes something off this type.</param>
public sealed record DamageDice(IReadOnlyList<int> Faces, int Size, int Modifier, string Type, bool Lessened);

/// <param name="Defense">What it had against the attack when it was rolled; null when it wasn't known: then nothing is compared.</param>
/// <param name="Taken">The damage it was given; null while it was given none.</param>
public sealed record AttackTarget(int Fighter, int? Defense, int? Taken = null);

public enum AttackResult { Miss, Hit, Critical }

/// <summary>Something a fighter can attack with, to fill the form.</summary>
/// <param name="Dice">0 when the book's words are no plain dice: <paramref name="Text"/> says them.</param>
public sealed record AttackChoice(
    string Name, string? Skill, int Bonus, int Dice, int Size, int DamageBonus, IReadOnlyList<string> Types,
    CosmereNumber Against = CosmereNumber.PhysicalDefense, string? Text = null);

/// <summary>Attacks by the handbook: the test against a defense, a graze for focus, a critical hit for an Opportunity, and what
/// deflect takes off. Pure but for the random source.</summary>
public static partial class FightAttacks
{
    public const int MostKept = 10;
    public const int MostTargets = 20;
    public const int MostDice = 40;
    public const int MostSides = 20;
    public const int MostBonus = 50;
    public const int MostDamage = 999;
    public const int LongestName = 80;

    public static bool IsPossible(AttackAsk ask, AttackRules rules) =>
        ask.Targets.Count is > 0 and <= MostTargets && ask.Targets.Distinct().Count() == ask.Targets.Count
        && ask.Dice is >= 0 and <= MostDice && (ask.Dice == 0 || ask.Size is >= 1 and <= MostSides)
        && Math.Abs(ask.Bonus) <= MostBonus && Math.Abs(ask.DamageBonus) <= MostBonus && ask.Name.Length <= LongestName
        && ask.MoreOpportunity is >= 0 and <= CosmereRollService.MostRange && ask.MoreComplication is >= 0 and <= CosmereRollService.MostRange
        && rules.Types.Any(t => t.Name == ask.Type)
        && ask.Against is CosmereNumber.PhysicalDefense or CosmereNumber.CognitiveDefense or CosmereNumber.SpiritualDefense;

    /// <summary>Rolls the test and the damage dice together, as the book does.</summary>
    /// <param name="skill">The modifier of the hero's skill.</param>
    /// <param name="tired">What exhaustion takes off the test.</param>
    /// <param name="defense">The defense of a target, by its id.</param>
    public static FightAttack Roll(AttackAsk ask, int skill, int tired, bool stakes, Func<int, int?> defense, PlayRules play, AttackRules rules,
        IRandomSource random)
    {
        var test = CosmereDice.Roll(
            ask.Skill, new(skill, ask.Bonus, tired, stakes || ask.Stakes, ask.D20, ask.Plot, ask.MoreOpportunity, ask.MoreComplication), play, random);
        var damage = new DamageDice(
            [.. Enumerable.Range(0, ask.Dice).Select(_ => random.Next(1, ask.Size + 1))], ask.Size, skill + ask.DamageBonus, ask.Type,
            rules.Types.First(t => t.Name == ask.Type).Deflected);
        return new(0, ask.Attacker, ask.Name.Trim(), test, damage, ask.Against, [.. ask.Targets.Select(t => new AttackTarget(t, defense(t)))]);
    }

    public static FightState Add(FightState fight, FightAttack attack) => fight with
    {
        NextId = fight.NextId + 1,
        Attacks = [.. (fight.Attacks ?? []).TakeLast(MostKept - 1), attack with { Id = fight.NextId }],
    };

    /// <summary>Null while the plot die is open, and when the defense isn't known.</summary>
    public static AttackResult? Result(FightAttack attack, AttackTarget target, AttackRules rules) =>
        attack.Test.Total is not { } total || target.Defense is not { } against ? null
        : total < against ? AttackResult.Miss
        : attack.Test.Spent?.Any(s => s.Id == rules.CriticalHit) == true ? AttackResult.Critical : AttackResult.Hit;

    /// <summary>A hit can become critical, but never a minion's.</summary>
    public static bool MayBeCritical(Fighter? attacker, FightAttack attack, AttackRules rules) =>
        attacker?.Foe?.Role != AdversaryRole.Minion && attack.Targets.Any(t => Result(attack, t, rules) == AttackResult.Hit);

    /// <summary>The damage before deflect. A graze is the dice alone, a critical hit has every die at its highest.</summary>
    public static int Damage(DamageDice damage, AttackResult result) => Math.Max(0, result switch
    {
        AttackResult.Miss => damage.Faces.Sum(),
        AttackResult.Hit => damage.Faces.Sum() + damage.Modifier,
        AttackResult.Critical => damage.Faces.Count * damage.Size + damage.Modifier,
        _ => throw new ArgumentOutOfRangeException(nameof(result), result, null),
    });

    public static int Left(int damage, DamageDice of, int deflect) => of.Lessened ? Math.Max(0, damage - deflect) : damage;

    public static int DefenseOf(FoeNumbers foe, CosmereNumber against) => against switch
    {
        CosmereNumber.CognitiveDefense => foe.Cognitive,
        CosmereNumber.SpiritualDefense => foe.Spiritual,
        _ => foe.Physical,
    };

    /// <summary>What a hero can attack with: its weapons, the weapons of its body, and what the player says.</summary>
    public static IReadOnlyList<AttackChoice> Choices(CosmereSheet sheet, WorkedSheet worked, HeroRulebook book)
    {
        var rules = book.Rules.Fight.Attacks;
        var choices = new List<AttackChoice>();
        foreach (var item in sheet.Equipment.Where(i => i is { RecordId: not null, Quantity: > 0, Carried: true }).DistinctBy(i => i.RecordId))
        {
            if (book.Records.GetValueOrDefault(item.RecordId!) is not { Kind: HeroRecords.Weapon } record) continue;
            var says = Words(record, "damage");
            var plain = PlainDamage().Match(says ?? "");
            var known = plain.Success && rules.Types.Any(t => t.Name == plain.Groups["type"].Value);
            choices.Add(new(
                item.Name, SkillOf(record, worked), 0, known ? Number(plain, "dice") : 0, known ? Number(plain, "size") : 0, 0,
                known ? [plain.Groups["type"].Value] : [], Text: known ? null : says));
        }

        var strength = worked.Attributes.GetValueOrDefault(CosmereAttribute.Strength);
        if (rules.Unarmed.LastOrDefault(u => u.Strength <= strength) is { } unarmed)
            choices.Add(new("Unarmed", rules.UnarmedSkill, 0, unarmed.Dice, unarmed.Size, 0, [unarmed.Type]));
        return choices;
    }

    // The entry's own word, else the group of weapons it stands in; of two that are possible the better one.
    private static string? SkillOf(CosmereRecord weapon, WorkedSheet worked)
    {
        var says = Words(weapon, "skill");
        var group = weapon.Id.Split('.');
        return worked.Skills
            .Where(s => says is null
                ? group.Contains(s.Name.ToLowerInvariant().Replace(' ', '-'))
                : says.Split(" or ").Contains(s.Name))
            .MaxBy(s => s.Modifier)?.Name;
    }

    public static IReadOnlyList<AttackChoice> Choices(Adversary adversary) =>
    [
        .. adversary.Actions.Select(a => a.Attack is { } attack
            ? new AttackChoice(a.Name, null, attack.Bonus, attack.Dice, attack.Size, attack.Modifier, attack.DamageTypes, attack.Against, a.Text)
            : new AttackChoice(a.Name, null, 0, 0, 0, 0, [], Text: a.Text)),
    ];

    private static string? Words(CosmereRecord record, string name) =>
        record.Fields.TryGetProperty(name, out var value) && value.ValueKind == JsonValueKind.String ? value.GetString() : null;

    private static int Number(Match match, string group) => int.Parse(match.Groups[group].Value, CultureInfo.InvariantCulture);

    [GeneratedRegex(@"^(?<dice>\d+)d(?<size>\d+) (?<type>[a-z]+)$")]
    private static partial Regex PlainDamage();

    /// <summary>Gives the damage of an attack to one of its targets.</summary>
    /// <param name="graze">The attacker pays focus to graze a target it missed.</param>
    /// <param name="typed">What a DM says it is instead, deflect included.</param>
    /// <param name="deflect">The target's, for a hero from its sheet.</param>
    /// <param name="focus">What the attacker has.</param>
    public static GivenDamage Give(
        FightState fight, int attackId, int target, bool graze, int? typed, int deflect, int focus, AttackRules rules)
    {
        if (fight.Attacks?.FirstOrDefault(a => a.Id == attackId) is not { } attack
            || attack.Targets.FirstOrDefault(t => t.Fighter == target) is not { Taken: null } aimed
            || fight.Fighters.FirstOrDefault(f => f.Id == target) is not { } hurt
            || fight.Fighters.FirstOrDefault(f => f.Id == attack.Attacker) is not { } attacker)
            return new(null, CosmereAttacks.GivenAlready);

        var result = Result(attack, aimed, rules);
        if (graze && result is not AttackResult.Miss) return new(null, CosmereAttacks.NoGraze);
        if (graze && focus < rules.GrazeFocus) return new(null, CosmereAttacks.NoFocus);
        if (typed is null && (result is null || result == AttackResult.Miss && !graze)) return new(null, CosmereAttacks.NoDamage);

        var full = typed ?? Damage(attack.Damage, result!.Value);
        var left = typed ?? Left(full, attack.Damage, deflect);
        var paid = graze ? rules.GrazeFocus : 0;
        var next = fight with
        {
            Attacks =
            [
                .. fight.Attacks.Select(a => a.Id != attackId ? a
                    : a with { Targets = [.. a.Targets.Select(t => t.Fighter == target ? t with { Taken = left } : t)] }),
            ],
        };
        var secret = attacker.Hidden || hurt.Hidden;
        var how = graze ? "grazes" : result == AttackResult.Critical ? "critically hits" : "hits";
        // Players read an amount only where it hurts a hero: an adversary's would give away its deflect.
        next = FightTurns.Say(next, $"{attacker.Name} {how} {hurt.Name}{(hurt.HeroId is null ? "" : $" for {left} damage")}.", secret);
        if (hurt.Foe is not null)
        {
            next = FightTurns.Say(next, $"{hurt.Name} takes {left} damage{(left == full ? "" : $" ({full} less deflect)")}.", secret: true);
            next = FightTurns.Apply(next, new ChangeNumber(target, CosmereNumber.Health, -left));
        }

        if (paid > 0 && attacker.Foe is not null) next = FightTurns.Apply(next, new ChangeNumber(attacker.Id, CosmereNumber.Focus, -paid));
        return new(next, null, hurt.HeroId is null ? 0 : left, attacker.HeroId is null ? 0 : paid);
    }

    /// <summary>The attack with another test; null when it is gone, or when its damage was given by the old one.</summary>
    public static FightState? WithTest(FightState fight, int attackId, Func<TestRoll, TestRoll?> change, bool evenIfGiven = false)
    {
        if (fight.Attacks?.FirstOrDefault(a => a.Id == attackId) is not { } attack) return null;
        if (!evenIfGiven && attack.Targets.Any(t => t.Taken is not null)) return null;
        return change(attack.Test) is { } test
            ? fight with { Attacks = [.. fight.Attacks.Select(a => a.Id == attackId ? a with { Test = test } : a)] }
            : null;
    }
}

/// <param name="Next">Null when nothing was given; <paramref name="Problem"/> says why.</param>
/// <param name="HeroLoses">The health the target loses, when it is a hero.</param>
/// <param name="AttackerPays">The focus the attacker pays, when it is a hero.</param>
public sealed record GivenDamage(FightState? Next, string? Problem, int HeroLoses = 0, int AttackerPays = 0);