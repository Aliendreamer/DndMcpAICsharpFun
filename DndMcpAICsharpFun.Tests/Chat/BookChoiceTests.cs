using AwesomeAssertions;

using DndMcpAICsharpFun.Features.Chat;

using Microsoft.Extensions.AI;

using Xunit;

namespace DndMcpAICsharpFun.Tests.Chat;

public class BookChoiceTests
{
    [Fact]
    public void Question_for_three_books()
    {
        var books = new[]
        {
            new AskedBook("K1", "A", "1"), new AskedBook("K2", "B", "2"), new AskedBook("K3", "C", "3"),
        };

        BookChoice.Question("X", books).Should().Be(
            "X is in A, B and C, and the versions differ. Which one do you want?");
    }

    [Fact]
    public void Books_resolve_display_names_drop_unresolvable_ones_and_use_catalog_order()
    {
        BookChoice.Books([new EntityVersion("e", "Booming Blade", "Elemental Evil Player's Companion")])
            .Should().ContainSingle().Which.Key.Should().Be("EEPC");

        var books = BookChoice.Books(
        [
            new EntityVersion("a", "X", "MPMM"),
            new EntityVersion("b", "X", "Nonsense"),
            new EntityVersion("c", "X", "PHB"),
        ]);
        books.Select(b => b.Key).Should().Equal("PHB", "MPMM");
    }

    [Fact]
    public void ChoiceNote_is_given_only_for_a_book_named_after_the_question()
    {
        var question = BookChoice.Question("Shadar-kai", BookChoice.Books(
        [
            new EntityVersion("a", "Shadar-kai", "MTF"),
            new EntityVersion("b", "Shadar-kai", "MPMM"),
        ]));

        BookChoice.ChoiceNote(
        [
            new ChatMessage(ChatRole.User, "tell me about Shadar-kai"),
            new ChatMessage(ChatRole.Assistant, question),
            new ChatMessage(ChatRole.User, "the tome of foes one"),
        ]).Should().Be("The player chose the Mordenkainen's Tome of Foes version of Shadar-kai; use it (sourceBook MTF).");

        BookChoice.ChoiceNote(
        [
            new ChatMessage(ChatRole.Assistant, question),
            new ChatMessage(ChatRole.User, "either"),
        ]).Should().BeNull("the reply names no book");

        BookChoice.ChoiceNote(
        [
            new ChatMessage(ChatRole.Assistant, "Here you go."),
            new ChatMessage(ChatRole.User, "the tome of foes one"),
        ]).Should().BeNull("there was no question");
    }
}
