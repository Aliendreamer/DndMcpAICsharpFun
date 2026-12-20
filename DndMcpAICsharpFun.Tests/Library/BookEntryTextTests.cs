using AwesomeAssertions;

using DndMcpAICsharpFun.Features.Library;

namespace DndMcpAICsharpFun.Tests.Library;

public sealed class BookEntryTextTests
{
    [Fact]
    public void PageLabel_shows_the_page() =>
        BookEntryText.PageLabel(217).Should().Be("p. 217");
}
