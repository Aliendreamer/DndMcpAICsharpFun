using System.Text.Json;

using AwesomeAssertions;
using AwesomeAssertions.Execution;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Cosmere;
using DndMcpAICsharpFun.Features.Cosmere.Fights;
using DndMcpAICsharpFun.Tests.Cosmere.Heroes;

namespace DndMcpAICsharpFun.Tests.Cosmere.Fights;

/// <summary>Reading a stat block and saying how hard a fight is, by made-up rules, and the real books' blocks by their count.</summary>
public sealed class FightRatingTests
{
    private static Adversary Foe(AdversaryRole? role, int? tier) => new("a.foe", "Foe", role, tier, 10, 2, 0, 0, null, 12, 12, 12, []);

    [Fact]
    public void The_threat_follows_the_table_and_past_its_ends_doubles_or_halves()
    {
        using var scope = new AssertionScope();
        foreach (var (role, tier, party, threat) in new[]
                 {
                     (AdversaryRole.Rival, 2, 2, 2m), (AdversaryRole.Boss, 3, 2, 10m), (AdversaryRole.Minion, 1, 2, 0.5m),
                     (AdversaryRole.Rival, 4, 1, 16m), (AdversaryRole.Boss, 1, 3, 1.25m), (AdversaryRole.Minion, 1, 4, 0m),
                 })
            FightRating.Threat(Foe(role, tier), party, MadeUpRulebook.Fight).Should().Be(threat, "{0} of tier {1} against tier {2}", role, tier, party);
        FightRating.Threat(Foe(AdversaryRole.Rival, null), 1, MadeUpRulebook.Fight).Should().BeNull();
    }

    [Fact]
    public void A_fight_gets_the_nearest_difficulty_and_names_who_is_not_counted()
    {
        using var scope = new AssertionScope();
        foreach (var (rivals, name) in new[] { (0, null), (1, "Calm"), (2, "Calm"), (4, "Rough"), (7, "Wild"), (8, null) })
            FightRating.Of([(Foe(AdversaryRole.Rival, 1), rivals)], 1, 4, MadeUpRulebook.Fight)!.Name.Should().Be(name, "{0} rivals", rivals);
        var rating = FightRating.Of([(Foe(AdversaryRole.Boss, 1), 1), (Foe(null, 1) with { Name = "Pet" }, 1)], 1, 4, MadeUpRulebook.Fight)!;
        (rating.Total, rating.Unrated.Single()).Should().Be((5m, "Pet"));
        rating.Marks.Should().Equal(("Calm", 4m), ("Rough", 8m), ("Wild", 12m));
        FightRating.Of([(Foe(AdversaryRole.Boss, 1), 1)], 1, 0, MadeUpRulebook.Fight).Should().BeNull("nobody plays");
    }

    [Fact]
    public void An_attack_is_read_as_the_books_print_it_and_never_guessed()
    {
        using var scope = new AssertionScope();
        foreach (var (text, attack) in new (string, AdversaryAttack?)[]
                 {
                     ("Attack +4, reach 5 ft., one target. Graze: 4 (1d8) keen damage. Hit: 8 (1d8 + 4) keen damage, and more.", new(4, 1, 8, 4, ["keen"])),
                     ("Attack: +8 to hit, reach 20 ft., one target. Graze: 7 (2d6) impact or keen damage. Hit: 15 (2d6 + 8) impact or keen damage.",
                         new(8, 2, 6, 8, ["impact", "keen"])),
                     ("Attack +5, reach 5 ft. or range 20/60 ft., 1d4 + 5 keen damage. On a hit, an extra 2d4 damage.", new(5, 1, 4, 5, ["keen"])),
                     ("Attack +2, reach 5 ft., one target. Graze: 3 (1d6) keen damage. Hit: 7 (2d6) keen damage.", null),
                     ("Attack +9*, range 30 ft., one target. Graze: 4 (1d8) keen damage. Hit: 13 (1d8 + 9*) keen damage.",
                         new(9, 1, 8, 9, ["keen"], AtTimes: true)),
                     ("Attack +6 vs. Spiritual, reach 5 ft., one target. Graze: 13 (3d8) spirit damage. Hit: 19 (3d8+ 6) spirit damage, and more.",
                         new(6, 3, 8, 6, ["spirit"], CosmereNumber.SpiritualDefense)),
                     ("Attack: +4 vs. Physical defense, range 20 ft., 1d6 + 4 impact damage.", new(4, 1, 6, 4, ["impact"])),
                     ("Attack +4 vs. Luck, reach 5 ft., 1d6 + 4 impact damage.", null),
                     ("Attack +7, reach 5 ft., one target. Graze: no effect. Hit: The target takes no damage.", null),
                     ("The foe moves and deals 1d6 + 2 keen damage.", null),
                 })
            Adversary.AttackOf(text).Should().BeEquivalentTo(attack, text);
    }

    [Fact]
    public void A_block_without_its_numbers_is_refused_and_a_deflect_with_a_condition_is_said()
    {
        static CosmereRecord Block(string fields) =>
            new("a.block", Adversary.Kind, "Block", [], 1, [], JsonDocument.Parse(fields).RootElement, "", []);
        const string numbers = """ "tier":2,"role":"Boss","health":"22 (18–26)","focus":5,"investiture":0 """;
        const string defenses = """ "defenses":{"physical":14,"cognitive":13,"spiritual":12} """;

        using var scope = new AssertionScope();
        var plain = Adversary.Of(Block($$"""{{{numbers}},{{defenses}},"deflect":"2 (shell)"}"""))!;
        (plain.Health, plain.Role, plain.Tier, plain.Deflect, plain.DeflectNote, plain.Cognitive).Should().Be((22, AdversaryRole.Boss, 2, 2, null, 13));
        Adversary.Of(Block($$"""{{{numbers}},{{defenses}},"deflect":"5 against heat only (odd)"}"""))!.DeflectNote.Should().NotBeNull();
        Adversary.Of(Block($$"""{{{numbers}},{{defenses}}}"""))!.Deflect.Should().Be(0);
        Adversary.Of(Block($$"""{{{numbers}}}""")).Should().BeNull();
    }

    [Fact]
    public void Every_stat_block_of_the_real_books_is_read()
    {
        var blocks = RealHeroBooks.AllRecords().Where(r => r.Kind == Adversary.Kind).ToList();
        var read = blocks.Select(Adversary.Of).OfType<Adversary>().ToList();
        var attacks = read.SelectMany(a => a.Actions).Where(a => a.Text.StartsWith("Attack", StringComparison.Ordinal)).ToList();

        using var scope = new AssertionScope();
        (blocks.Count, read.Count).Should().Be((209, 209));
        // One prints other dice for the graze than for the hit, one does no damage.
        (attacks.Count, attacks.Count(a => a.Attack is null)).Should().Be((333, 2));
    }
}