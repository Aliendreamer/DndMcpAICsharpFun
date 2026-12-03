using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Chat;

using FluentAssertions;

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

    [Theory]
    [InlineData("Player's Handbook 2024", DndVersion.Edition2024)]
    [InlineData("XPHB", DndVersion.Edition2024)]
    [InlineData("XMM", DndVersion.Edition2024)]
    [InlineData("Monster Manual 2025", DndVersion.Edition2024)]
    [InlineData("5.5e", DndVersion.Edition2024)]
    [InlineData("PHB", DndVersion.Edition2014)]
    [InlineData("Monster Manual", DndVersion.Edition2014)]
    [InlineData("2014", DndVersion.Edition2014)]
    public void Named_RecognisesTheEdition(string text, DndVersion expected) =>
        ChatEdition.Named(text).Should().Be(expected);

    [Theory]
    [InlineData("how much dmg does it do?", null)]
    [InlineData("mm what about this", null)]
    [InlineData("what about the DMG?", DndVersion.Edition2014)]
    [InlineData("what about the Dungeon Master's Guide?", DndVersion.Edition2014)]
    [InlineData("what about the dungeon master's guide?", DndVersion.Edition2014)]
    [InlineData("what does the XPHB say?", DndVersion.Edition2024)]
    [InlineData("what does the xphb say?", null)]
    public void Named_BookKeysCountOnlyInCapitals(string text, DndVersion? expected) =>
        ChatEdition.Named(text).Should().Be(expected);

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
    public void Note_NamesTheEdition() =>
        ChatEdition.Note(DndVersion.Edition2024).Should().Be(
            "Two editions of the D&D rules are loaded: 2014 and 2024. This chat uses the 2024 rules. "
            + "Every search result starts with its edition, [2014] or [2024]. Answer from the [2024] results. "
            + "If a [2014] result shows that the 2014 version of the rule you were asked about differs, add one short line saying how. "
            + "Lore (places, gods, history) holds for both editions.");

    [Fact]
    public void Parse_AcceptsYearsAndEnumNames()
    {
        ChatEdition.Parse("2024").Should().Be(DndVersion.Edition2024);
        ChatEdition.Parse("edition2014").Should().Be(DndVersion.Edition2014);
        ChatEdition.Parse("x").Should().BeNull();
        ChatEdition.Year(DndVersion.Edition2024).Should().Be("2024");
    }
}
