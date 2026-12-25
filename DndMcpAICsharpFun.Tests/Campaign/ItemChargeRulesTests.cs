using System.Text.Json;

using AwesomeAssertions;
using AwesomeAssertions.Execution;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Domain.Entities;
using DndMcpAICsharpFun.Features.Campaigns.State;
using DndMcpAICsharpFun.Features.Resolution;

namespace DndMcpAICsharpFun.Tests.Campaign;

public sealed class ItemChargeRulesTests
{
    internal const string Wand = "Wand of Testing", Staff = "Staff of Testing", Gem = "Gem of Testing",
        Rod = "Rod of Testing", Cane = "Cane of Testing";

    /// <summary>A made-up wand (d20, a 1 destroys), staff (a 20 gives back), gem (no die) and a rod only 2024 has.</summary>
    internal static ItemChargeBook Book() => new(
    [
        Row(Wand, "Edition2014", 7, new LastCharge(20, [new ChargeResult(ChargeOutcome.Destroyed, 1)]),
            ["The wand has 7 charges.", "If you expend the last charge, roll a d20.", "On a 1, the wand crumbles."],
            attunement: true, regain: "1d6+1"),
        Row(Staff, "Edition2014", 10, new LastCharge(20,
            [
                new ChargeResult(ChargeOutcome.LosesMagic, 1),
                new ChargeResult(ChargeOutcome.Regains, 20, "1d8+2"),
            ]),
            ["The staff has 10 charges.", "On a 1, the staff is a stick.", "On a 20, the staff regains 1d8 + 2."]),
        Row(Gem, "Edition2014", 3, new LastCharge(null, [new ChargeResult(ChargeOutcome.Changes)]),
            ["The gem has 3 charges.", "The last charge turns it to glass."]),
        Row(Rod, "Edition2024", 4, null, ["The rod has 4 charges."]),
        Row(Cane, "Edition2014", 5, new LastCharge(20, [new ChargeResult(ChargeOutcome.Regains, 20, "1d3")]),
            ["The cane has 5 charges.", "On a 20, the cane regains 1d3."]),
    ]);

    private static ItemChargeRow Row(
        string name, string edition, int charges, LastCharge? last, string[] sentences, bool attunement = false,
        string? regain = null) => new()
        {
            Name = name,
            Edition = edition,
            SourceBook = "DMG",
            NeedsAttunement = attunement,
            RuleJson = JsonSerializer.Serialize(
            new CanonicalItemCharge("x", charges, sentences, regain, LastCharge: last)),
        };

    private static readonly HeroBooks Books =
        new(new Dictionary<string, int?>(), [], DndVersion.Edition2014, Book());

    private static CharacterSheet Sheet(params EquipmentLine[] lines) => new() { Equipment = [.. lines] };

    private static HeroState State(params ItemChargeState[] items) => new() { ItemCharges = [.. items] };

    private static ItemChargeState Entry(string name, params CopyCharges[] copies) => new(name, false, [.. copies]);

    private static (HeroState Next, StepRefusal Refusal) Apply(CharacterSheet sheet, HeroState state, HeroStep step) =>
        HeroStateRules.Apply(sheet, state, step, Books);

    private static IEnumerable<string> Shown(CharacterSheet sheet, HeroState state) =>
        ItemChargeRules.Read(sheet, state, Books).Select(c =>
            $"{c.Name}{(c.Secret ? " (secret)" : "")} {c.Copy}: {c.Left}/{c.Max}{(c.Gone ? " gone" : "")}"
            + (c.NotAttuned ? " not attuned" : ""));

    [Fact]
    public void Each_copy_of_the_sheet_has_a_counter_and_secret_copies_are_numbered_apart()
    {
        var sheet = Sheet(
            new(Wand, 1), new("wand of testing", 1, Carried: false), new(Wand, 1, Secret: true), "Rope",
            new(Rod, 1));
        var state = State(Entry("WAND OF TESTING", new CopyCharges(3), new CopyCharges(7, true)));

        Shown(sheet, state).Should().Equal(
            $"{Wand} 1: 4/7 not attuned", $"{Wand} 2: 0/7 gone not attuned", $"{Wand} (secret) 1: 7/7 not attuned",
            $"{Rod} 1: 4/4");

        sheet.AttunedItems.Add(Wand.ToLowerInvariant());
        ItemChargeRules.Read(sheet, state, Books).Should().NotContain(c => c.NotAttuned);
        // Quantities are typed: an item has a limited number of counters, however many lines and however large.
        var hoard = Sheet(new(Rod, 2_000_000_000), new(Rod, 2_000_000_000));
        ItemChargeRules.Read(hoard, State(), Books).Should().HaveCount(ItemChargeRules.MostCopies);
        // The page says how many have none.
        ItemChargeRules.Read(Sheet(new EquipmentLine(Rod, 23)), State(), Books)
            .Should().OnlyContain(c => c.Uncounted == 3);
    }

    [Fact]
    public void A_copy_is_spent_and_given_back_within_its_limits()
    {
        var sheet = Sheet(new EquipmentLine(Wand, 2), "Rope");

        var (spent, refusal) = Apply(sheet, State(), new HeroStep.SpendCharge(Wand, false, 2, 3));

        using var _ = new AssertionScope();
        refusal.Should().Be(StepRefusal.None);
        Shown(sheet, spent).Should().Equal($"{Wand} 1: 7/7 not attuned", $"{Wand} 2: 4/7 not attuned");

        Apply(sheet, spent, new HeroStep.SpendCharge(Wand, false, 2, 5)).Refusal.Should().Be(StepRefusal.NothingLeft);
        Apply(sheet, spent, new HeroStep.RestoreCharge(Wand, false, 1)).Refusal.Should().Be(StepRefusal.AlreadyFull);
        Apply(sheet, spent, new HeroStep.SpendCharge(Wand, false, 1, 0)).Refusal.Should().Be(StepRefusal.InvalidAmount);
        // An item the hero does not have, a copy too many, the secret one there is none of, an item without charges.
        foreach (var step in new HeroStep[]
                 {
                     new HeroStep.SpendCharge(Staff, false, 1), new HeroStep.SpendCharge(Wand, false, 3),
                     new HeroStep.RestoreCharge(Wand, true, 1), new HeroStep.SpendCharge("Rope", false, 1),
                     new HeroStep.SpendCharge(Wand, false, 0),
                 })
            Apply(sheet, spent, step).Refusal.Should().Be(StepRefusal.NotAllowed, $"{step}");

        var (back, _) = Apply(sheet, spent, new HeroStep.RestoreCharge(Wand, false, 2, 99));
        back.ItemCharges.Should().BeEmpty("a full item has nothing to keep");
        spent.ItemCharges.Single().Copies.Should().HaveCount(2, "one place for each copy of the sheet");
    }

    [Fact]
    public void More_spent_than_the_other_editions_maximum_counts_as_all_of_it()
    {
        var sheet = Sheet(Rod);
        var state = State(Entry(Rod, new CopyCharges(6)));

        Shown(sheet, state).Should().Equal($"{Rod} 1: 0/4");
        var (next, refusal) = Apply(sheet, state, new HeroStep.RestoreCharge(Rod, false, 1));

        refusal.Should().Be(StepRefusal.None);
        Shown(sheet, next).Should().Equal($"{Rod} 1: 1/4");
    }

    [Fact]
    public void The_last_charge_does_what_the_book_says()
    {
        // item, charges, the faces rolled, what is shown after, the roll as told
        (string Item, int Max, int[] Faces, string Left, ChargeRoll Roll)[] rows =
        [
            (Wand, 7, [1], "0/7 gone", new(1, ChargeOutcome.Destroyed, 0, "On a 1, the wand crumbles.")),
            (Wand, 7, [5], "0/7", new(5, null, 0, "On a 1, the wand crumbles.")),
            (Staff, 10, [1], "0/10 gone", new(1, ChargeOutcome.LosesMagic, 0, "On a 1, the staff is a stick.")),
            (Staff, 10, [20, 6], "8/10", new(20, ChargeOutcome.Regains, 8, "On a 20, the staff regains 1d8 + 2.")),
            (Cane, 5, [20, 3], "3/5", new(20, ChargeOutcome.Regains, 3, "On a 20, the cane regains 1d3.")),
            (Gem, 3, [], "0/3 gone", new(0, ChargeOutcome.Changes, 0, "The last charge turns it to glass.")),
        ];

        using var _ = new AssertionScope();
        foreach (var row in rows)
        {
            var sheet = Sheet(row.Item);
            var faces = new Queue<int>(row.Faces);
            // What the caller puts there does not count.
            var step = new HeroStep.SpendCharge(row.Item, false, 1, row.Max, Face: 20, Regained: 99);
            var rolled = ItemChargeRules.WithDice(sheet, State(), Books, step, _ => faces.Dequeue());

            var (next, refusal) = Apply(sheet, State(), rolled);

            refusal.Should().Be(StepRefusal.None, row.Item);
            faces.Should().BeEmpty(row.Item);
            Shown(sheet, next).Single().Should().StartWith($"{row.Item} 1: {row.Left}", row.Item);
            ItemChargeRules.LastRoll(sheet, State(), Books, rolled).Should().Be(row.Roll, row.Item);
        }
    }

    [Fact]
    public void A_spend_that_leaves_charges_rolls_nothing_and_a_gone_copy_takes_nothing()
    {
        var sheet = Sheet(Wand);
        var rolled = ItemChargeRules.WithDice(
            sheet, State(), Books, new HeroStep.SpendCharge(Wand, false, 1, 6, Face: 1), _ => throw new Xunit.Sdk.XunitException("rolled"));

        rolled.Face.Should().Be(0);
        ItemChargeRules.LastRoll(sheet, State(), Books, rolled).Should().BeNull();

        var gone = State(Entry(Wand, new CopyCharges(7, true)));
        Apply(sheet, gone, new HeroStep.SpendCharge(Wand, false, 1)).Refusal.Should().Be(StepRefusal.NothingLeft);
        Apply(sheet, gone, new HeroStep.RestoreCharge(Wand, false, 1)).Refusal.Should().Be(StepRefusal.NothingLeft);
    }
}