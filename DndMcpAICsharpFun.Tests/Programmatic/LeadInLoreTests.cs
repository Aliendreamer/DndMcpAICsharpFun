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

    [Fact]
    public void Introduction_or_blurb_is_declined()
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
    }

    [Fact]
    public void A_one_sentence_rule_is_kept()
    {
        var e = Lore(EntityType.Lore, "You gain one 9th-level spell slot, provided that you already have one.");
        LeadInLore.Is(e).Should().BeFalse();
        OverrideMerger.SetDisposition(e, null).Disposition.Should().Be(EntityDisposition.NeedsReview);
    }

    [Fact]
    public void An_intro_phrase_deep_inside_a_rule_is_kept()
    {
        var e = Lore(EntityType.Lore, "Prerequisite: 6th-level artificer Item: A suit of armor (requires attunement) While wearing this " +
            "armor, a creature has resistance to one of the following damage types, which you choose when you infuse the item: acid, cold, or fire.");
        LeadInLore.Is(e).Should().BeFalse();
    }

    [Fact]
    public void More_than_one_sentence_or_entry_is_kept()
    {
        LeadInLore.Is(Lore(EntityType.Lore, "Here are the hooks. Giants stomp the town.")).Should().BeFalse();
        LeadInLore.Is(Lore(EntityType.Lore, "Here are the hooks.", "Giants stomp the town.")).Should().BeFalse();
    }

    [Fact]
    public void Only_Lore_is_declined()
    {
        LeadInLore.Is(Lore(EntityType.Rule, "The spells are presented in alphabetical order.")).Should().BeFalse();
    }

    private const string TransmutedSpell = "When you cast a spell that deals a type of damage from the following list, you can spend 1 sorcery point " +
        "to change that damage type to one of the other listed types: acid, cold, fire, lightning, poison, thunder.";

    private static EntityEnvelope Passing() => Lore(EntityType.Lore, TransmutedSpell) with { Checks = [new EntityCheck("table-cut", true, "ok")] };

    private static Approval Approved(params string[] waived) => new("bgg.lore.x", "reviewed", DateTimeOffset.UnixEpoch, waived);

    [Fact]
    public void Approval_without_lead_in_waiver_keeps_lead_in_declined()
    {
        OverrideMerger.SetDisposition(Passing(), Approved("text-complete")).Disposition.Should().Be(EntityDisposition.Declined);
    }

    [Fact]
    public void Approval_outranks_lead_in_rule()
    {
        LeadInLore.Is(Passing()).Should().BeTrue();
        var e = OverrideMerger.SetDisposition(Passing(), Approved(LeadInLore.WaiverName));
        e.Disposition.Should().Be(EntityDisposition.Accepted);
        e.NeedsReview.Should().BeFalse();
    }

    [Fact]
    public void Lead_in_without_approval_is_declined()
    {
        OverrideMerger.SetDisposition(Passing(), null).Disposition.Should().Be(EntityDisposition.Declined);
    }

    [Fact]
    public void Decline_outranks_approval_on_lead_in()
    {
        OverrideMerger.SetDisposition(Passing(), Approved(), declined: true).Disposition.Should().Be(EntityDisposition.Declined);
    }
}