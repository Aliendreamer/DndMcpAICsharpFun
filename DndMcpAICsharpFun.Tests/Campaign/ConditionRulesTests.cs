using AwesomeAssertions;
using AwesomeAssertions.Execution;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Campaigns.State;
using DndMcpAICsharpFun.Features.Combat;
using DndMcpAICsharpFun.Features.Dice;

using static DndMcpAICsharpFun.Domain.DndVersion;
using static DndMcpAICsharpFun.Features.Combat.Condition;
using static DndMcpAICsharpFun.Features.Dice.RollPurposeKind;

using Score = DndMcpAICsharpFun.Features.Dice.Ability;

namespace DndMcpAICsharpFun.Tests.Campaign;

public class ConditionRulesTests
{
    private static readonly DndVersion[] Both = [Edition2014, Edition2024];

    private static HashSet<Condition> Set(params Condition[] conditions) => [.. conditions];

    [Fact]
    public void WithAddsWhatConditionsBringAndUnconsciousAtZeroHp()
    {
        using var scope = new AssertionScope();
        ConditionRules.With([Poisoned, Exhaustion], false).Should().BeEquivalentTo([Poisoned]);
        ConditionRules.With([], true).Should().BeEquivalentTo([Unconscious, Incapacitated, Prone]);
        ConditionRules.With([Unconscious], false).Should().BeEquivalentTo([Unconscious, Incapacitated, Prone]);
        foreach (var bringer in new[] { Paralyzed, Petrified, Stunned })
            ConditionRules.With([bringer], false).Should().BeEquivalentTo([bringer, Incapacitated]);
    }

    [Fact]
    public void RollsFollowTheConditions()
    {
        // marked, edition, kind, save ability, advantage, disadvantage, fails
        var rows = new List<(Condition[] On, DndVersion[] Editions, RollPurposeKind Kind, Score? Save, Condition[] Adv, Condition[] Dis, Condition[] Fails)>();
        void Row(Condition[] on, DndVersion[] editions, RollPurposeKind kind, Score? save = null,
            Condition[]? adv = null, Condition[]? dis = null, Condition[]? fails = null) =>
            rows.Add((on, editions, kind, save, adv ?? [], dis ?? [], fails ?? []));

        foreach (var attack in new[] { WeaponAttack, SpellAttack })
        {
            foreach (var bad in new[] { Poisoned, Blinded, Prone, Restrained })
                Row([bad], Both, attack, dis: [bad]);
            Row([Invisible], Both, attack, adv: [Invisible]);
            Row([Invisible, Poisoned], Both, attack, adv: [Invisible], dis: [Poisoned]);
            Row([Unconscious], Both, attack, dis: [Unconscious]);
            Row([Unconscious, Prone], Both, attack, dis: [Prone]);
        }

        foreach (var check in new[] { Skill, RollPurposeKind.Ability, Initiative })
        {
            Row([Poisoned], Both, check, dis: [Poisoned]);
            Row([Blinded, Restrained, Prone], Both, check);
        }

        Row([Invisible], [Edition2024], Initiative, adv: [Invisible]);
        Row([Invisible], [Edition2014], Initiative);
        Row([Invisible], Both, Skill);
        Row([Incapacitated], [Edition2024], Initiative, dis: [Incapacitated]);
        Row([Stunned], [Edition2024], Initiative, dis: [Stunned]);
        Row([Incapacitated, Stunned], [Edition2024], Initiative, dis: [Incapacitated]);
        Row([Incapacitated], [Edition2014], Initiative);
        Row([Incapacitated], Both, Skill);

        Row([Poisoned, Blinded], Both, Save, Score.Dexterity);
        Row([Restrained], Both, Save, Score.Dexterity, dis: [Restrained]);
        Row([Restrained], Both, Save, Score.Strength);
        foreach (var bad in new[] { Stunned, Paralyzed, Petrified, Unconscious })
        {
            Row([bad], Both, Save, Score.Strength, fails: [bad]);
            Row([bad], Both, Save, Score.Dexterity, fails: [bad]);
            Row([bad], Both, Save, Score.Wisdom);
            Row([bad], Both, Save);
        }

        foreach (var none in new[] { Free, Dm, WeaponDamage })
            Row([Poisoned, Paralyzed, Invisible], Both, none, Score.Dexterity);

        using var scope = new AssertionScope();
        foreach (var row in rows)
        {
            foreach (var edition in row.Editions)
            {
                var got = ConditionRules.ForRoll(edition, Set(row.On), row.Kind, row.Save);
                var because = $"{string.Join("+", row.On)} {edition} {row.Kind} {row.Save}";
                got.Advantage.Should().BeEquivalentTo(row.Adv, because);
                got.Disadvantage.Should().BeEquivalentTo(row.Dis, because);
                got.Fails.Should().BeEquivalentTo(row.Fails, because);
            }
        }
    }

    [Fact]
    public void SpeedIsZeroWhileAConditionStopsIt()
    {
        using var scope = new AssertionScope();
        foreach (var edition in Both)
        {
            foreach (var condition in Enum.GetValues<Condition>())
            {
                var stops = condition is Grappled or Restrained or Paralyzed or Petrified or Unconscious
                            || (condition == Stunned && edition == Edition2014);
                var on = ConditionRules.With([condition], false);
                ConditionRules.Speed(on, edition, 30).Should().Be(stops ? 0 : 30, $"{condition} {edition}");
                ConditionRules.SpeedStopper(on, edition).Should().Be(stops ? condition : null, $"{condition} {edition}");
            }
        }
    }

    [Fact]
    public void RemindersNameTheConditionsThatApply()
    {
        using var scope = new AssertionScope();
        var mine = Set(Blinded, Deafened, Frightened, Grappled);
        Named(ConditionRules.RollReminders(Edition2014, mine, Skill)).Should().BeEquivalentTo([Blinded, Deafened, Frightened]);
        Named(ConditionRules.RollReminders(Edition2024, mine, Initiative)).Should().BeEquivalentTo([Blinded, Deafened, Frightened]);
        Named(ConditionRules.RollReminders(Edition2014, mine, WeaponAttack)).Should().BeEquivalentTo([Frightened]);
        Named(ConditionRules.RollReminders(Edition2024, mine, SpellAttack)).Should().BeEquivalentTo([Frightened, Grappled]);
        Named(ConditionRules.RollReminders(Edition2014, Set(Charmed), WeaponAttack)).Should().BeEquivalentTo([Charmed]);
        Named(ConditionRules.RollReminders(Edition2024, Set(Charmed), SpellAttack)).Should().BeEquivalentTo([Charmed]);
        ConditionRules.RollReminders(Edition2024, Set(Charmed), Skill).Should().BeEmpty();
        foreach (var none in new[] { Save, Free, Dm, WeaponDamage })
            ConditionRules.RollReminders(Edition2024, mine, none).Should().BeEmpty($"{none}");

        foreach (var edition in Both)
        {
            foreach (var condition in new[] { Blinded, Restrained, Paralyzed, Petrified, Stunned, Unconscious, Invisible, Prone, Charmed })
                Named(ConditionRules.AgainstReminders(edition, Set(condition))).Should().Contain(condition, $"{edition}");
            // Unconscious is prone too, so both lines apply to whoever attacks it.
            Named(ConditionRules.AgainstReminders(edition, Set(Unconscious))).Should().Contain(Prone);
            ConditionRules.AgainstReminders(edition, Set(Poisoned, Deafened, Frightened, Grappled, Incapacitated))
                .Should().BeEmpty($"{edition}");
        }
    }

    private static IEnumerable<Condition> Named(IReadOnlyList<string> reminders) =>
        reminders.SelectMany(r => Enum.GetValues<Condition>().Where(c => r.StartsWith($"{c}:", StringComparison.Ordinal))).Distinct();
}