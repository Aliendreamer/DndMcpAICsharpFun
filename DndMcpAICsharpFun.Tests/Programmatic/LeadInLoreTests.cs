using System.Text.Json;

using AwesomeAssertions;
using AwesomeAssertions.Execution;

using DndMcpAICsharpFun.Domain.Entities;
using DndMcpAICsharpFun.Features.Ingestion.Programmatic;

namespace DndMcpAICsharpFun.Tests.Programmatic;

public class LeadInLoreTests
{
    private static EntityEnvelope Lore(EntityType type, params string[] entries) => new(
        "bgg.lore.x", type, "X", "BGG", "2014", 11,
        new FirstAppearance("BGG", "2014", 11), [], [], "X",
        JsonSerializer.SerializeToElement(new { entries }),
        DataSource: DataSources.Programmatic,
        Checks: [new EntityCheck("table-cut", false, "lead-in")]);

    private const string TransmutedSpell = "When you cast a spell that deals a type of damage from the following list, you can spend 1 sorcery point " +
        "to change that damage type to one of the other listed types: acid, cold, fire, lightning, poison, thunder.";

    private static EntityEnvelope Passing() => Lore(EntityType.Lore, TransmutedSpell) with { Checks = [new EntityCheck("table-cut", true, "ok")] };

    private static Approval Approved(params string[] waived) => new("bgg.lore.x", "reviewed", DateTimeOffset.UnixEpoch, waived);

    [Fact]
    public void Only_a_single_introductory_sentence_of_lore_is_a_lead_in_and_is_declined()
    {
        using var _ = new AssertionScope();
        foreach (var text in new[]
        {
            "This section presents one new subclass option: the Path of the Giant for the barbarian.",
            "Here are sample adventure hooks to bring characters to the Ashen Grotto or to give them missions to pursue there.",
            "The spells are presented in alphabetical order.",
            "Use the First-Year Encounters table for random encounters on campus during this adventure.",
            "Here's what you need to know to run the adventure in this chapter.",
            "A menagerie of deadly monsters for the world's greatest roleplaying game",
        })
        {
            LeadInLore.Is(Lore(EntityType.Lore, text)).Should().BeTrue("{0}", text);
            var e = OverrideMerger.SetDisposition(Lore(EntityType.Lore, text), null);
            e.Disposition.Should().Be(EntityDisposition.Declined, "{0}", text);
            e.NeedsReview.Should().BeFalse("{0}", text);
        }

        // a one-sentence rule is kept
        var rule = Lore(EntityType.Lore, "You gain one 9th-level spell slot, provided that you already have one.");
        LeadInLore.Is(rule).Should().BeFalse();
        OverrideMerger.SetDisposition(rule, null).Disposition.Should().Be(EntityDisposition.NeedsReview);

        // an intro phrase deep inside a rule
        LeadInLore.Is(Lore(EntityType.Lore, "Prerequisite: 6th-level artificer Item: A suit of armor (requires attunement) While wearing this " +
            "armor, a creature has resistance to one of the following damage types, which you choose when you infuse the item: acid, cold, or fire."))
            .Should().BeFalse();
        // more than one sentence or entry
        LeadInLore.Is(Lore(EntityType.Lore, "Here are the hooks. Giants stomp the town.")).Should().BeFalse();
        LeadInLore.Is(Lore(EntityType.Lore, "Here are the hooks.", "Giants stomp the town.")).Should().BeFalse();
        // only Lore
        LeadInLore.Is(Lore(EntityType.Rule, "The spells are presented in alphabetical order.")).Should().BeFalse();
    }

    [Fact]
    public void Only_an_approval_that_waives_the_lead_in_keeps_it_and_a_decline_outranks_it()
    {
        using var _ = new AssertionScope();
        LeadInLore.Is(Passing()).Should().BeTrue();
        OverrideMerger.SetDisposition(Passing(), null).Disposition.Should().Be(EntityDisposition.Declined);
        OverrideMerger.SetDisposition(Passing(), Approved("text-complete")).Disposition.Should().Be(EntityDisposition.Declined);

        var e = OverrideMerger.SetDisposition(Passing(), Approved(LeadInLore.WaiverName));
        e.Disposition.Should().Be(EntityDisposition.Accepted);
        e.NeedsReview.Should().BeFalse();

        OverrideMerger.SetDisposition(Passing(), Approved(), declined: true).Disposition.Should().Be(EntityDisposition.Declined);
    }
}
