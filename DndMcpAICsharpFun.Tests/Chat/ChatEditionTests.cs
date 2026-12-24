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
    public void Resolve_NothingNamed_Is2014() =>
        ChatEdition.Resolve([User("What does Fireball do?")]).Should().Be(DndVersion.Edition2014);

    [Fact]
    public void Resolve_QuestionNames2024() =>
        ChatEdition.Resolve([User("How does Flurry of Blows work in the 2024 rules?")])
            .Should().Be(DndVersion.Edition2024);

    [Fact]
    public void Resolve_EarlierMessageNamed2024() =>
        ChatEdition.Resolve([
            User("we play with the 2024 Player's Handbook"),
            Assistant("ok"),
            User("How does Flurry of Blows work?")]).Should().Be(DndVersion.Edition2024);

    [Fact]
    public void Resolve_LaterMessageSwitchesBack() =>
        ChatEdition.Resolve([
            User("we use the 2024 rules"),
            Assistant("ok"),
            User("what about in the 2014 PHB?")]).Should().Be(DndVersion.Edition2014);

    [Fact]
    public void Resolve_SupplementDoesNotSetEdition()
    {
        const string q = "What does Xanathar's say about downtime?";
        ChatEdition.Resolve([User(q)]).Should().Be(DndVersion.Edition2014);
        ChatEdition.Named(q).Should().BeNull();
    }

    [Fact]
    public void Named_RecognisesTheEdition()
    {
        using var _ = new AssertionScope();
        foreach (var (text, expected) in new[]
        {
            ("Player's Handbook 2024", DndVersion.Edition2024),
            ("XPHB", DndVersion.Edition2024),
            ("XMM", DndVersion.Edition2024),
            ("Monster Manual 2025", DndVersion.Edition2024),
            ("5.5e", DndVersion.Edition2024),
            ("PHB", DndVersion.Edition2014),
            ("Monster Manual", DndVersion.Edition2014),
            ("2014", DndVersion.Edition2014),
        })
            ChatEdition.Named(text).Should().Be(expected, $"text '{text}'");
    }

    [Fact]
    public void Named_BookKeysCountOnlyInCapitals()
    {
        using var _ = new AssertionScope();
        foreach (var (text, expected) in new (string, DndVersion?)[]
        {
            ("how much dmg does it do?", null),
            ("mm what about this", null),
            ("what about the DMG?", DndVersion.Edition2014),
            ("what about the Dungeon Master's Guide?", DndVersion.Edition2014),
            ("what about the dungeon master's guide?", DndVersion.Edition2014),
            ("what does the XPHB say?", DndVersion.Edition2024),
            ("what does the xphb say?", null),
        })
            ChatEdition.Named(text).Should().Be(expected, $"text '{text}'");
    }

    [Fact]
    public void Resolve_LowercaseDmgDoesNotFlipA2024Chat() =>
        ChatEdition.Resolve([User("we use the 2024 rules"), Assistant("ok"), User("how much dmg does it do?")])
            .Should().Be(DndVersion.Edition2024);

    [Fact]
    public void Resolve_IgnoresAssistantMessages() =>
        ChatEdition.Resolve([
            User("hi"),
            Assistant("Fireball is in Player's Handbook and Player's Handbook (2024), and the versions differ. Which one do you want?"),
            User("what does it do")]).Should().Be(DndVersion.Edition2014);

    [Fact]
    public void Parse_AcceptsYearsAndEnumNames()
    {
        ChatEdition.Parse("2024").Should().Be(DndVersion.Edition2024);
        ChatEdition.Parse("edition2014").Should().Be(DndVersion.Edition2014);
        ChatEdition.Parse("x").Should().BeNull();
        ChatEdition.Year(DndVersion.Edition2024).Should().Be("2024");
    }
}