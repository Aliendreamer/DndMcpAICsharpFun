using AwesomeAssertions;

using DndMcpAICsharpFun.Domain.Entities;

using Xunit;

namespace DndMcpAICsharpFun.Tests.Entities;

public class EntityEnvelopeTests
{
    [Fact]
    public void Embedding_text_appends_the_notes_under_a_Notes_line_and_leaves_canonical_text_alone()
    {
        var notes = new[] { new EntityNote("Diancastra", "Most giants know better.", 127), new EntityNote(null, "Unsigned.", 127) };
        var text = DndMcpAICsharpFun.Features.Entities.CanonicalText.EntityEmbeddingText.For("Death Giant\nbody", notes);
        text.Should().StartWith("Death Giant\nbody\nNotes: ");
        text.Should().Contain("Most giants know better.").And.Contain("Diancastra").And.Contain("Unsigned.");
        DndMcpAICsharpFun.Features.Entities.CanonicalText.EntityEmbeddingText.For("x", null).Should().Be("x");
        DndMcpAICsharpFun.Features.Entities.CanonicalText.EntityEmbeddingText.For("x", []).Should().Be("x");
    }
}