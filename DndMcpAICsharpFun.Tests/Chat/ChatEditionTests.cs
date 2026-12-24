using AwesomeAssertions;
using AwesomeAssertions.Execution;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Chat;

using Microsoft.Extensions.AI;

using Xunit;

namespace DndMcpAICsharpFun.Tests.Chat;

public class ChatEditionTests
{
    private static ChatMessage User(string t) => new(ChatRole.User, t);
    private static ChatMessage Assistant(string t) => new(ChatRole.Assistant, t);

    [Fact]
    public void Resolve_takes_the_edition_the_player_named_last()
    {
        using var _ = new AssertionScope();
        foreach (var (name, messages, expected) in new (string, ChatMessage[], DndVersion)[]
        {
            ("nothing named", [User("What does Fireball do?")], DndVersion.Edition2014),
            ("question names 2024", [User("How does Flurry of Blows work in the 2024 rules?")], DndVersion.Edition2024),
            ("an earlier message named 2024",
                [User("we play with the 2024 Player's Handbook"), Assistant("ok"), User("How does Flurry of Blows work?")],
                DndVersion.Edition2024),
            ("a later message switches back",
                [User("we use the 2024 rules"), Assistant("ok"), User("what about in the 2014 PHB?")],
                DndVersion.Edition2014),
            ("a supplement sets no edition", [User("What does Xanathar's say about downtime?")], DndVersion.Edition2014),
            ("lowercase dmg does not flip a 2024 chat",
                [User("we use the 2024 rules"), Assistant("ok"), User("how much dmg does it do?")],
                DndVersion.Edition2024),
            ("assistant messages are ignored",
                [User("hi"),
                 Assistant("Fireball is in Player's Handbook and Player's Handbook (2024), and the versions differ. Which one do you want?"),
                 User("what does it do")],
                DndVersion.Edition2014),
        })
        {
            ChatEdition.Resolve(messages).Should().Be(expected, name);
        }
    }

    [Fact]
    public void Named_recognises_the_edition_and_book_keys_only_in_capitals()
    {
        using var _ = new AssertionScope();
        foreach (var (text, expected) in new (string, DndVersion?)[]
        {
            ("Player's Handbook 2024", DndVersion.Edition2024),
            ("XPHB", DndVersion.Edition2024),
            ("XMM", DndVersion.Edition2024),
            ("Monster Manual 2025", DndVersion.Edition2024),
            ("5.5e", DndVersion.Edition2024),
            ("PHB", DndVersion.Edition2014),
            ("Monster Manual", DndVersion.Edition2014),
            ("2014", DndVersion.Edition2014),
            ("how much dmg does it do?", null),
            ("mm what about this", null),
            ("what about the DMG?", DndVersion.Edition2014),
            ("what about the Dungeon Master's Guide?", DndVersion.Edition2014),
            ("what about the dungeon master's guide?", DndVersion.Edition2014),
            ("what does the XPHB say?", DndVersion.Edition2024),
            ("what does the xphb say?", null),
            ("What does Xanathar's say about downtime?", null),
        })
        {
            ChatEdition.Named(text).Should().Be(expected, $"text '{text}'");
        }
    }

    [Fact]
    public void Parse_AcceptsYearsAndEnumNames()
    {
        ChatEdition.Parse("2024").Should().Be(DndVersion.Edition2024);
        ChatEdition.Parse("edition2014").Should().Be(DndVersion.Edition2014);
        ChatEdition.Parse("x").Should().BeNull();
        ChatEdition.Year(DndVersion.Edition2024).Should().Be("2024");
    }
}