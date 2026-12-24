using System.Text.Json;

using AwesomeAssertions;
using AwesomeAssertions.Execution;

using DndMcpAICsharpFun.Domain.Entities;
using DndMcpAICsharpFun.Features.Ingestion.Programmatic;

namespace DndMcpAICsharpFun.Tests.Programmatic;

public class TrimRescueTests
{
    private const string Lore1 = "Long lore paragraph line one that is long enough";
    private const string Lore2 = "and its continuation line that is long enough";

    private static EntityEnvelope Ent(string id, EntityType type, string name, string text,
        EntityDisposition disp = EntityDisposition.Accepted) => new(
        id, type, name, "MM", "2014", 14, new FirstAppearance("MM", "2014", 14), [], [], text,
        JsonDocument.Parse("{}").RootElement.Clone(), Disposition: disp);

    private static EntityEnvelope Host(string text, EntityDisposition disp = EntityDisposition.Accepted) =>
        Ent("mm14.monster.x", EntityType.Monster, "X", text, disp);

    private static IReadOnlyList<EntityEnvelope> Run(string baseText, EntityEnvelope host, params EntityEnvelope[] others) =>
        TrimRescue.Compute([(host, baseText)], [host, .. others]);

    [Fact]
    public void Removed_lore_held_nowhere_becomes_a_flagged_lore_rescue()
    {
        var r = Run($"X\nStat line\n{Lore1}\n{Lore2}", Host("X\nStat line")).Should().ContainSingle().Subject;
        r.Id.Should().Be("mm14.lore.x-trimmed");
        r.Name.Should().Be("X (trimmed text)");
        r.Type.Should().Be(EntityType.Lore);
        r.DataSource.Should().Be(DataSources.Programmatic);
        var c = r.Checks.Should().ContainSingle().Subject;
        c.Name.Should().Be("text-complete");
        c.Passed.Should().BeFalse();
        c.Reason.Should().Contain("mm14.monster.x");
        var entries = r.Fields.GetProperty("entries");
        entries.GetArrayLength().Should().Be(1);
        entries[0].GetString().Should().Be($"{Lore1} {Lore2}");
    }

    [Fact]
    public void Nothing_is_rescued_when_no_text_was_lost()
    {
        using var _ = new AssertionScope();
        var holder = Ent("mm14.lore.y", EntityType.Lore, "Y", $"Y\n{Lore1} {Lore2}");
        foreach (var (row, baseText, host, others) in new (string, string, EntityEnvelope, EntityEnvelope[])[]
        {
            ("held by another entity", $"X\nStat line\n{Lore1}\n{Lore2}", Host("X\nStat line"), [holder]),
            ("typo fix", "Teh dragon sleeps under the mountain for a hundred years",
                Host("The dragon sleeps under the mountain for a hundred years"), []),
            ("short label", "X\nCHAPTER 3 | DOMAINS", Host("X"), []),
            ("declined host", $"X\n{Lore1}", Host("X", EntityDisposition.Declined), []),
            ("isolated short line", "X\nStat line\nbecomes undead.\nKept short", Host("X\nStat line\nKept short"), []),
        })
            Run(baseText, host, others).Should().BeEmpty("{0}", row);
    }

    [Fact]
    public void The_rescue_is_named_from_a_heading_only_when_that_line_is_one()
    {
        using var _ = new AssertionScope();
        foreach (var (above, kept, expected) in new (string, string, string)[]
        {
            ("Stat line\nGiant Gods", "X\nStat line", "Giant Gods"),
            ("Challenge 3 (700 XP)", "X", "X (trimmed text)"),
            ("Languages \u2014", "X", "X (trimmed text)"),
            // A heading-like line the host kept belongs to the host.
            ("Stat Line", "X\nStat Line", "X (trimmed text)"),
        })
        {
            var r = Run($"X\n{above}\n{Lore1}", Host(kept)).Should().ContainSingle().Subject;
            r.Name.Should().Be(expected, "{0}", above);
            if (expected == "Giant Gods")
                r.CanonicalText.Should().Be($"Giant Gods\n{Lore1}");
        }
    }

    [Fact]
    public void Hyphenated_line_break_joins_without_hyphen()
    {
        var r = Run("X\nThe ancient red dragon hoards its trea-\nsure beyond the mountain far away from any town", Host("X"))
            .Should().ContainSingle().Subject;
        r.Fields.GetProperty("entries")[0].GetString()
            .Should().Be("The ancient red dragon hoards its treasure beyond the mountain far away from any town");
    }

    [Fact]
    public void Rescue_ids_take_the_next_free_suffix_and_only_lore_ids_count_as_rescues()
    {
        var clash = Ent("mm14.lore.x-trimmed", EntityType.Lore, "Z", "Z");
        var r = Run($"X\n{Lore1}", Host("X"), clash).Should().ContainSingle().Subject;
        r.Id.Should().Be("mm14.lore.x-trimmed-2");
        TrimRescue.IsRescueId(r.Id).Should().BeTrue();

        TrimRescue.RescueId("mm14.monster.x", new HashSet<string> { "mm14.lore.x-trimmed", "mm14.lore.x-trimmed-2" })
            .Should().Be("mm14.lore.x-trimmed-3");
        TrimRescue.IsRescueId("mm14.lore.x-trimmed-3").Should().BeTrue();

        TrimRescue.IsRescueId("x.monster.foo-trimmed").Should().BeFalse();
        TrimRescue.IsRescueId("mm14.lore.foo-trimmed").Should().BeTrue();
        TrimRescue.IsRescueId("mm14.lore.foo-trimmed-2").Should().BeTrue();
    }

    [Fact]
    public void Two_non_consecutive_runs_become_two_entries()
    {
        var r = Run($"X\n{Lore1}\nKept short\n{Lore2}", Host("X\nKept short")).Should().ContainSingle().Subject;
        r.Fields.GetProperty("entries").GetArrayLength().Should().Be(2);
    }

    [Fact]
    public void Text_of_a_declined_or_rescue_entity_does_not_count_as_held()
    {
        var declined = Ent("mm14.lore.y", EntityType.Lore, "Y", $"{Lore1}", EntityDisposition.Declined);
        Run($"X\n{Lore1}", Host("X"), declined).Should().ContainSingle();

        var rescue = Ent("mm14.lore.y-trimmed", EntityType.Lore, "Y", $"{Lore1}");
        Run($"X\n{Lore1}", Host("X"), rescue).Should().ContainSingle();
    }

    [Fact]
    public void Short_paragraph_tail_stays_in_the_one_rescue_entry()
    {
        var r = Run($"X\nStat line\n{Lore1}\nbecomes undead.", Host("X\nStat line")).Should().ContainSingle().Subject;
        var entries = r.Fields.GetProperty("entries");
        entries.GetArrayLength().Should().Be(1);
        entries[0].GetString().Should().Be($"{Lore1} becomes undead.");
    }

    [Fact]
    public void Same_lore_removed_from_two_hosts_is_rescued_once()
    {
        var h1 = Ent("mm14.monster.a", EntityType.Monster, "A", "A");
        var h2 = Ent("mm14.monster.b", EntityType.Monster, "B", "B");
        var r = TrimRescue.Compute([(h1, $"A\n{Lore1}"), (h2, $"B\n{Lore1}")], [h1, h2]);
        r.Should().ContainSingle().Which.Id.Should().Be("mm14.lore.a-trimmed");
    }
}
