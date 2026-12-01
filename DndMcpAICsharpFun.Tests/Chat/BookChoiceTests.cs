using DndMcpAICsharpFun.Features.Chat;

using FluentAssertions;

using Microsoft.Extensions.AI;

using Xunit;

namespace DndMcpAICsharpFun.Tests.Chat;

public class BookChoiceTests
{
    [Fact]
    public void Question_for_two_books()
    {
        var books = BookChoice.Books(
        [
            new EntityVersion("a", "Shadar-kai", "MTF"),
            new EntityVersion("b", "Shadar-kai", "MPMM"),
        ]);

        BookChoice.Question("Shadar-kai", books).Should().Be(
            "Shadar-kai is in Mordenkainen's Tome of Foes and Mordenkainen Presents: Monsters of the Multiverse, and the versions differ. Which one do you want?");
    }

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
    public void Books_resolve_display_name_sources()
    {
        var books = BookChoice.Books([new EntityVersion("e", "Booming Blade", "Elemental Evil Player's Companion")]);

        books.Should().ContainSingle().Which.Key.Should().Be("EEPC");
    }

    [Fact]
    public void Books_drop_unresolvable_and_use_catalog_order()
    {
        var books = BookChoice.Books(
        [
            new EntityVersion("a", "X", "MPMM"),
            new EntityVersion("b", "X", "Nonsense"),
            new EntityVersion("c", "X", "PHB"),
        ]);

        books.Select(b => b.Key).Should().Equal("PHB", "MPMM");
    }

    [Fact]
    public void ChoiceNote_after_question_and_book_reply()
    {
        var question = BookChoice.Question("Shadar-kai", BookChoice.Books(
        [
            new EntityVersion("a", "Shadar-kai", "MTF"),
            new EntityVersion("b", "Shadar-kai", "MPMM"),
        ]));

        var note = BookChoice.ChoiceNote(
        [
            new ChatMessage(ChatRole.User, "tell me about Shadar-kai"),
            new ChatMessage(ChatRole.Assistant, question),
            new ChatMessage(ChatRole.User, "the tome of foes one"),
        ]);

        note.Should().Be("The player chose the Mordenkainen's Tome of Foes version of Shadar-kai; use it (sourceBook MTF).");
    }

    [Fact]
    public void ChoiceNote_null_when_reply_names_no_book()
    {
        var question = BookChoice.Question("Shadar-kai", BookChoice.Books(
        [
            new EntityVersion("a", "Shadar-kai", "MTF"),
            new EntityVersion("b", "Shadar-kai", "MPMM"),
        ]));

        BookChoice.ChoiceNote(
        [
            new ChatMessage(ChatRole.Assistant, question),
            new ChatMessage(ChatRole.User, "either"),
        ]).Should().BeNull();
    }

    [Fact]
    public void ChoiceNote_null_without_a_prior_question()
    {
        BookChoice.ChoiceNote(
        [
            new ChatMessage(ChatRole.Assistant, "Here you go."),
            new ChatMessage(ChatRole.User, "the tome of foes one"),
        ]).Should().BeNull();
    }

    [Fact]
    public void IsQuestion_recognises_the_closing_sentence()
    {
        BookChoice.IsQuestion("X is in A and B, and the versions differ. Which one do you want?").Should().BeTrue();
        BookChoice.IsQuestion("Something else").Should().BeFalse();
        BookChoice.IsQuestion(null).Should().BeFalse();
    }
}
