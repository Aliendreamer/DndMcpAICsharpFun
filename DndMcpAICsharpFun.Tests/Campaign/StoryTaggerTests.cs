using AwesomeAssertions;
using AwesomeAssertions.Execution;

using DndMcpAICsharpFun.Features.Campaigns;
using DndMcpAICsharpFun.Features.Campaigns.Stories;
using DndMcpAICsharpFun.Features.Campaigns.Stories.Tagging;

namespace DndMcpAICsharpFun.Tests.Campaign;

/// <summary>Sorting a plain story into tags: whatever the model answers, the words stay the DM's.</summary>
public sealed class StoryTaggerTests
{
    private static readonly string[] Heroes = ["Mira", "Mira the Red", "Red", "Borin"];

    private static TaggedStory Build(string text, params StoryAnswer?[] answers)
    {
        var pieces = StoryPieces.Cut(text);
        return StoryTagger.Build(
            pieces.Select((p, i) => (p, i < answers.Length ? answers[i] : null)).ToList(), Heroes);
    }

    private static StoryAnswer Answer(params AnswerPart[] parts) => new("The mill", parts, []);

    private static AnswerPart History(int from, int to, string title = "Part") => new(StoryPart.History, title, from, to);

    private static AnswerPart Note(int from, int to, string title = "Secret") => new(StoryPart.Note, title, from, to);

    /// <summary>The story's own lines, without the tag lines and blank ones.</summary>
    private static List<string> Words(string tagged) => StoryParser.Parse(tagged).Blocks
        .Where(b => b.Tag is StoryTag.History or StoryTag.Note)
        .SelectMany(b => b.Body.Split('\n'))
        .Where(l => l.Trim().Length > 0)
        .ToList();

    [Fact]
    public void A_text_is_cut_into_numbered_pieces_that_together_are_the_text()
    {
        var sentences = string.Concat(Enumerable.Range(0, 800).Select(i => $"The {i}th goblin ran away. "));
        var cases = new Dictionary<string, string>
        {
            ["one long paragraph"] = sentences,
            ["long lines"] = string.Join("\n", Enumerable.Range(0, 500).Select(i => $"Line {i} of the night at the mill")),
            ["no break at all"] = new string('a', 15_000),
            ["windows and blank lines"] = "\r\n\r\nFirst.\r\nStill first.\r\n\r\n\r\n#1 room\r\n  \r\nLast.\r\n",
            ["one line each"] = "First.\nSecond.\nThird.",
        };

        using var _ = new AssertionScope();
        foreach (var (name, text) in cases)
        {
            var pieces = StoryPieces.Cut(text);
            string.Concat(pieces.SelectMany(p => p.Paragraphs)).Should().Be(text, name);
            pieces.Should().OnlyContain(p => p.Paragraphs.Sum(x => x.Length) <= StoryPieces.PieceMax, name);
            var next = 1;
            foreach (var piece in pieces)
            {
                piece.First.Should().Be(next, name);
                next += piece.Paragraphs.Count;
            }
        }

        StoryPieces.Cut(sentences)[0].Paragraphs[0].Should().EndWith(". ", "a long paragraph is cut after a sentence");
        StoryPieces.Cut(cases["windows and blank lines"])[0].Paragraphs.Should().HaveCount(3);
        StoryPieces.Cut(cases["one line each"])[0].Paragraphs.Should().HaveCount(3);
    }

    [Fact]
    public void Whatever_the_answer_every_paragraph_comes_back_once_unchanged_and_in_order()
    {
        const string text = "One.\r\n\r\n#hp Mira -7\r\n\r\nThree,\r\nstill three.\r\n\r\n#1 door\r\n\r\nFive.";
        string[] words = ["One.", " #hp Mira -7", "Three,", "still three.", "#1 door", "Five."];
        // What the model did not sort is private: only paragraphs it named as history stand under #history.
        var answers = new Dictionary<string, (StoryAnswer? Answer, int Unsorted, string[] Public)>
        {
            ["unreadable"] = (null, 5, []),
            ["no parts"] = (Answer(), 5, []),
            ["a paragraph forgotten"] = (Answer(History(1, 2), Note(5, 5)), 2, words[..2]),
            ["forgotten after a history part"] = (Answer(History(1, 2)), 3, words[..2]),
            ["the start forgotten"] = (Answer(History(3, 5)), 2, words[2..]),
            // A paragraph in both kinds is a note; the history part goes on after it.
            ["overlapping"] = (Answer(History(1, 4), Note(2, 3), History(3, 5)), 0, [words[0], words[4], words[5]]),
            ["backward and out of order"] = (Answer(Note(4, 2), History(5, 5), History(1, 1)), 0, [words[0], words[5]]),
            ["a backward note inside a history part"] = (Answer(History(1, 5), Note(4, 2)), 0, [words[0], words[5]]),
            ["a note outside the text"] = (Answer(History(1, 5), Note(7, 9)), 5, []),
            ["outside the text"] = (Answer(History(-3, 0), Note(2, 90), History(100, 200)), 1, []),
            ["hostile titles"] = (new StoryAnswer(
                "2020-01-01 #session\n#note x", [History(1, 3, "#roll Mira 20\nmore"), Note(4, 5, new string('#', 500))], []),
                0, words[..4]),
        };

        using var _ = new AssertionScope();
        foreach (var (name, (answer, unsorted, open)) in answers)
        {
            var story = Build(text, answer);

            Words(story.Text).Should().Equal(words, name);
            var blocks = StoryParser.Parse(story.Text).Blocks;
            blocks.Select(b => b.Tag).Should().OnlyContain(
                t => t == StoryTag.Session || t == StoryTag.With || t == StoryTag.History || t == StoryTag.Note, name);
            blocks.Where(b => b.Tag is StoryTag.History or StoryTag.Note).Should().OnlyContain(
                b => HistoryRepository.Validate(b.Head, b.Body) == null && !b.Head.StartsWith('#'), name);
            blocks.Where(b => b.Tag == StoryTag.History).SelectMany(b => b.Body.Split('\n'))
                .Where(l => l.Trim().Length > 0).Should().Equal(open, name);
            StoryParser.ReadSession(blocks[0].Head).Date.Should().BeNull(name);
            story.Unsorted.Should().Be(unsorted, name);
            story.Text.Replace("\r\n", "").Should().NotContain("\n", "{0}: the line ends of the text are kept", name);
        }
    }

    [Fact]
    public void A_fact_that_stands_in_its_paragraph_becomes_a_line_after_its_part_and_reads_back()
    {
        const string text =
            "Mira the Red rolled 17 on Stealth.\n\nBorin took 7 damage, healed 5 later and was left with 12.\n\n"
            + "Borin cast two spells with his 1 slot, twice (2), his pact magic and a d8 hit die, and used Second Wind 2 times.\n\n"
            + "Everyone got 1,200 experience, each.\n\nRed found 50 gold and 2 Potion of Healing.\n\nThe party took 120 gp.";
        var facts = new List<AnswerFact>
        {
            new(1, StoryTag.Roll, "mira the red", 17, "Stealth"),
            new(2, StoryTag.Hp, "Borin", 7, "lost"),
            new(2, StoryTag.Hp, "Borin", 5, "healed"),
            new(2, StoryTag.Hp, "Borin", 12, "now"),
            new(3, StoryTag.Spent, "Borin", 2, "slot 1"),
            new(3, StoryTag.Spent, "Borin", null, "pact"),
            new(3, StoryTag.Spent, "Borin", 1, "hit die d8"),
            new(3, StoryTag.Use, "Borin", 2, "Second Wind"),
            new(4, StoryTag.Xp, "Borin", 1200, "each"),
            new(5, StoryTag.Treasure, "Red", 50, "gp"),
            new(5, StoryTag.Treasure, "Red", 2, "Potion of Healing"),
            new(6, StoryTag.Treasure, "party", 120, "gp"),
        };

        var story = Build(text, new StoryAnswer(null, [History(1, 3), History(4, 6)], facts));

        story.Unclear.Should().Be(0);
        var blocks = StoryParser.Parse(story.Text).Blocks;
        blocks.Where(b => b.Tag is not (StoryTag.Session or StoryTag.With or StoryTag.History or StoryTag.Note))
            .Select(b => $"#{b.Tag.ToString().ToLowerInvariant()} {b.Head}")
            .Should().Equal(
                "#roll Mira the Red Stealth 17",
                "#hp Borin -7", "#hp Borin +5", "#hp Borin 12",
                "#spent Borin slot 1 x2", "#spent Borin pact", "#spent Borin hit die d8",
                "#use Borin Second Wind x2",
                "#xp each 1200",
                "#treasure Red: 50 gp", "#treasure Red: Potion of Healing x2", "#treasure party: 120 gp");
        // A line stands right after its part.
        blocks.Select(b => b.Tag).ToList().LastIndexOf(StoryTag.History).Should().BeGreaterThan(
            blocks.Select(b => b.Tag).ToList().IndexOf(StoryTag.Use));

        using var _ = new AssertionScope();
        foreach (var block in blocks)
        {
            var problem = block.Tag switch
            {
                StoryTag.Hp => StoryHeads.Hp(block.Head).Problem,
                StoryTag.Spent => StoryHeads.Spent(block.Head).Problem,
                StoryTag.Use => StoryHeads.Use(block.Head).Problem,
                StoryTag.Treasure => StoryHeads.Treasure(block.Head, block.Body).Problem,
                _ => null,
            };
            problem.Should().BeNull(block.Head);
            if (block.Tag is not (StoryTag.History or StoryTag.Note))
                block.Body.Should().BeEmpty(block.Head);
        }
    }

    [Fact]
    public void A_fact_that_the_paragraph_does_not_say_is_dropped_and_counted()
    {
        const string text =
            "Mira the Red rolled 170 at 2d8, then took 3-5 damage. Borin saw it on 2026-12-20 and got 40 silver.";
        var cases = new Dictionary<string, AnswerFact>
        {
            ["invented number"] = new(1, StoryTag.Roll, "Mira the Red", 18, ""),
            ["inside another number"] = new(1, StoryTag.Roll, "Mira the Red", 17, ""),
            ["a die, not a number"] = new(1, StoryTag.Hp, "Borin", 8, "lost"),
            ["a range"] = new(1, StoryTag.Hp, "Borin", 5, "lost"),
            ["a date"] = new(1, StoryTag.Xp, null, 12, ""),
            ["no number"] = new(1, StoryTag.Roll, "Borin", null, ""),
            ["no such hero"] = new(1, StoryTag.Hp, "Nobody", 40, "lost"),
            ["only part of the name stands"] = new(1, StoryTag.Roll, "Mira", 170, ""),
            ["a name inside a longer name"] = new(1, StoryTag.Roll, "Red", 170, ""),
            ["no hero"] = new(1, StoryTag.Hp, null, 40, "lost"),
            ["which way is unknown"] = new(1, StoryTag.Hp, "Borin", 40, "something"),
            ["invented item"] = new(1, StoryTag.Treasure, "Borin", 1, "Cursed Ring"),
            ["invented feature"] = new(1, StoryTag.Use, "Borin", 1, "Rage"),
            ["another coin"] = new(1, StoryTag.Treasure, "Borin", 40, "gp"),
            ["nothing spent"] = new(1, StoryTag.Spent, "Borin", null, "pact"),
            ["another paragraph"] = new(2, StoryTag.Xp, null, 40, ""),
            ["not a kind"] = new(1, StoryTag.Unknown, "Borin", 40, ""),
        };

        using var _ = new AssertionScope();
        foreach (var (name, fact) in cases)
        {
            var story = Build(text, new StoryAnswer(null, [History(1, 1)], [fact]));

            story.Unclear.Should().Be(1, name);
            StoryParser.Parse(story.Text).Blocks.Select(b => b.Tag).Should().OnlyContain(
                t => t == StoryTag.Session || t == StoryTag.With || t == StoryTag.History, name);
        }

        // A line of a fact is read by everyone, so a paragraph that is a note gives none, though it says the fact.
        foreach (var (name, parts) in new Dictionary<string, AnswerPart[]>
        {
            ["a note part"] = [Note(1, 1)],
            ["an unsorted paragraph"] = [],
        })
        {
            var story = Build(text, new StoryAnswer(null, parts, [new(1, StoryTag.Roll, "Mira the Red", 170, "")]));

            story.Unclear.Should().Be(1, name);
            StoryParser.Parse(story.Text).Blocks.Should().NotContain(b => b.Tag == StoryTag.Roll, name);
        }

        // "each" is kept only when the text says it.
        var xp = Build(text, new StoryAnswer(null, [History(1, 1)], [new(1, StoryTag.Xp, null, 40, "each")]));
        xp.Unclear.Should().Be(0);
        StoryParser.Parse(xp.Text).Blocks.Single(b => b.Tag == StoryTag.Xp).Head.Should().Be("40");
    }

    [Fact]
    public void The_session_line_takes_only_a_date_from_the_text_and_with_names_the_heroes_the_text_names()
    {
        var dated = Build("On 2026-12-20 Mira the Red and Borin's mule reached the mill.", Answer(History(1, 1)));
        var blocks = StoryParser.Parse(dated.Text).Blocks;
        StoryParser.ReadSession(blocks[0].Head).Should().Be(new SessionHead(new DateOnly(2026, 12, 20), "The mill"));
        StoryParser.ReadNames(blocks[1].Head).Should().Equal("Mira the Red", "Borin");

        // Not a date: no such month, and part of a longer number.
        var undated = Build("Room 12026-12-20, on 2026-13-01, nobody came.", Answer(History(1, 1)));
        var head = StoryParser.Parse(undated.Text).Blocks;
        StoryParser.ReadSession(head[0].Head).Date.Should().BeNull();
        head.Should().NotContain(b => b.Tag == StoryTag.With);

        // Everyone reads the session, so a secret gives it no hero, date or title, and its history part no title.
        var secret = Build(
            "Mira the Red reached the mill.\n\nBorin has been a traitor since 2026-12-20.",
            Answer(History(1, 1, "Borin the traitor"), Note(2, 2)));
        var told = StoryParser.Parse(secret.Text).Blocks;
        StoryParser.ReadSession(told[0].Head).Should().Be(new SessionHead(null, ""));
        StoryParser.ReadNames(told[1].Head).Should().Equal("Mira the Red");
        told.Single(b => b.Tag == StoryTag.History).Head.Should().NotContain("Borin");
    }

    [Fact]
    public void A_paragraph_listed_as_secret_is_a_note_at_its_place_and_tells_nothing_to_others()
    {
        const string text =
            "Mira the Red reached the mill.\n\nBorin rolled 17 and is really a doppelganger.\n\nThey slept.\n\nRed waits below.";
        // The model called everything history; only its list of secrets says otherwise.
        var answer = StoryAnswer.Read(
            "{\"title\":\"Borin the fake\",\"secret\":[{\"paragraph\":2,\"why\":\"not known\"},4],"
            + "\"parts\":[{\"kind\":\"history\",\"title\":\"Borin the fake\",\"from\":1,\"to\":4}],"
            + "\"facts\":[{\"paragraph\":2,\"kind\":\"roll\",\"hero\":\"Borin\",\"number\":17}]}");

        var story = Build(text, answer);

        var blocks = StoryParser.Parse(story.Text).Blocks;
        blocks.Select(b => b.Tag).Should().Equal(
            StoryTag.Session, StoryTag.With, StoryTag.History, StoryTag.Note, StoryTag.History, StoryTag.Note);
        blocks.Where(b => b.Tag == StoryTag.Note).Select(b => b.Body.Trim()).Should().Equal(
            "Borin rolled 17 and is really a doppelganger.", "Red waits below.");
        StoryParser.ReadNames(blocks[1].Head).Should().Equal("Mira the Red");
        StoryParser.ReadSession(blocks[0].Head).Title.Should().BeEmpty();
        blocks.Where(b => b.Tag == StoryTag.History).Should().OnlyContain(b => !b.Head.Contains("Borin"));
        story.Unclear.Should().Be(1);
    }

    [Fact]
    public void An_answer_is_read_around_noise_and_what_is_not_json_is_no_answer()
    {
        var read = StoryAnswer.Read(
            "<think>hm</think>```json\n{\"title\":\"T\",\"parts\":[{\"kind\":\"gossip\",\"title\":\"a\",\"from\":\"1\",\"to\":2},"
            + "{\"kind\":\"history\",\"from\":3}],\"facts\":[{\"paragraph\":1,\"kind\":\"hp\",\"hero\":\"Mira\",\"number\":\"-7\"}]}\n```");

        read.Should().BeEquivalentTo(new StoryAnswer(
            "T", [new(StoryPart.Note, "a", 1, 2), new(StoryPart.History, "", 3, 3)],
            [new(1, StoryTag.Hp, "Mira", -7, null)]));

        using var _ = new AssertionScope();
        const string history = "{\"parts\":[{\"kind\":\"history\",\"from\":1,\"to\":5},";
        foreach (var bad in new[]
                 {
                     "", "no", "{", "[1,2]", "{\"parts\":5}", "{\"other\":1}",
                     // Something that may be a secret, at a place that can't be told: nothing is public then.
                     history + "{\"kind\":\"note\",\"to\":3}]}", history + "{\"kind\":\"note\",\"from\":3}]}",
                     history + "{\"kind\":\"gossip\"}]}", history + "[3,4]]}",
                     // The same for a listed secret.
                     "{\"parts\":[],\"secret\":3}", "{\"parts\":[],\"secret\":[{\"why\":\"x\"}]}",
                     "{\"parts\":[],\"secret\":[2,\"the last one\"]}", "{\"parts\":[],\"secret\":{\"paragraph\":2}}",
                 })
            StoryAnswer.Read(bad).Should().BeNull(bad);

        StoryAnswer.Read("{\"parts\":[],\"secret\":[]}").Should().NotBeNull();
    }
}