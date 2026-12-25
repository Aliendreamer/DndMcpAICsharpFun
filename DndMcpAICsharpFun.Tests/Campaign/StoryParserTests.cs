using AwesomeAssertions;
using AwesomeAssertions.Execution;

using DndMcpAICsharpFun.Features.Campaigns.Stories;

namespace DndMcpAICsharpFun.Tests.Campaign;

public sealed class StoryParserTests
{
    [Fact]
    public void A_text_is_cut_into_blocks_at_the_tag_lines()
    {
        const string lf = "Intro\n\n#Session 2026-12-20 The mill\n#WITH Mira, Thorn\n#history The old mill\n"
            + "#1 goblin\n# Title\n\n  #note indented\n#histroy oops\nlost\n#note";

        using var scope = new AssertionScope();
        foreach (var text in new[] { lf, lf.Replace("\n", "\r\n") })
        {
            var story = StoryParser.Parse(text);
            story.Before.Should().Be("Intro");
            story.Blocks.Should().Equal(
                new StoryBlock(StoryTag.Session, 3, "2026-12-20 The mill", ""),
                new StoryBlock(StoryTag.With, 4, "Mira, Thorn", ""),
                new StoryBlock(StoryTag.History, 5, "The old mill", "#1 goblin\n# Title\n\n  #note indented"),
                new StoryBlock(StoryTag.Unknown, 10, "oops", "lost"),
                new StoryBlock(StoryTag.Note, 12, "", ""));
        }
    }

    [Fact]
    public void Every_tag_word_is_known_and_the_later_ones_are_marked()
    {
        (string Word, StoryTag Tag, bool Later)[] table =
        [
            ("session", StoryTag.Session, false), ("with", StoryTag.With, false), ("history", StoryTag.History, false),
            ("note", StoryTag.Note, false), ("roll", StoryTag.Roll, false), ("fight", StoryTag.Fight, true),
            ("fighters", StoryTag.Fighters, true), ("round", StoryTag.Round, true), ("end", StoryTag.End, true),
            ("hp", StoryTag.Hp, true), ("spent", StoryTag.Spent, true), ("use", StoryTag.Use, true),
            ("xp", StoryTag.Xp, true), ("treasure", StoryTag.Treasure, true), ("unknown", StoryTag.Unknown, false),
        ];

        using var scope = new AssertionScope();
        foreach (var (word, tag, later) in table)
        {
            StoryParser.Parse("#" + word).Blocks.Should().ContainSingle().Which.Tag.Should().Be(tag, word);
            StoryParser.IsLater(tag).Should().Be(later, word);
        }
    }

    [Fact]
    public void The_heads_are_read_and_nothing_is_guessed()
    {
        var day = new DateOnly(2026, 12, 20);

        using var scope = new AssertionScope();
        foreach (var (head, expected) in new (string, SessionHead)[]
        {
            ("2026-12-20 The mill at night", new(day, "The mill at night")),
            ("2026-12-20", new(day, "")),
            ("20.12.2026 The mill", new(null, "20.12.2026 The mill")),
            ("2026-02-30 The mill", new(null, "2026-02-30 The mill")),
            ("The mill 2026-12-20", new(null, "The mill 2026-12-20")),
            ("", new(null, "")),
        })
        {
            StoryParser.ReadSession(head).Should().Be(expected, head);
        }

        StoryParser.ReadNames(" Mira the Red ,Thorn,, ").Should().Equal("Mira the Red", "Thorn");
        StoryParser.ReadNames("").Should().BeEmpty();

        foreach (var (head, expected) in new (string, RollHead)[]
        {
            ("Mira Perception 17", new("Mira Perception", 17)),
            ("Mira the Red Stealth -1", new("Mira the Red Stealth", -1)),
            ("Mira Perception", new("Mira Perception", null)),
            ("Mira Perception 17!", new("Mira Perception 17!", null)),
            ("17", new("", 17)),
            ("", new("", null)),
        })
        {
            StoryParser.ReadRoll(head).Should().Be(expected, head);
        }
    }

    [Fact]
    public void The_hash_ignores_line_ends_and_outer_blank_lines_only()
    {
        var hash = StoryParser.Hash("#note A\n\n  text");

        using var scope = new AssertionScope();
        hash.Should().MatchRegex("^[0-9a-f]{64}$");
        foreach (var same in new[] { "#note A\r\n\r\n  text", "\n \n#note A\n\n  text\r\n\r\n" })
            StoryParser.Hash(same).Should().Be(hash, same);
        foreach (var other in new[] { "#note A\n  text", "#note A\n\ntext", "#note a\n\n  text" })
            StoryParser.Hash(other).Should().NotBe(hash, other);
    }
}