using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Retrieval;

using FluentAssertions;

using Xunit;

namespace DndMcpAICsharpFun.Tests.Retrieval;

public class EditionOrderTests
{
    [Theory]
    [InlineData("2014", DndVersion.Edition2014)]
    [InlineData("2024", DndVersion.Edition2024)]
    [InlineData("Edition2014", DndVersion.Edition2014)]
    [InlineData("edition2024", DndVersion.Edition2024)]
    [InlineData("EDITION2024", DndVersion.Edition2024)]
    public void Parse_AcceptsYearsAndEnumNames(string value, DndVersion expected) =>
        EditionOrder.Parse(value).Should().Be(expected);

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("2025")]
    [InlineData("both")]
    public void Parse_RejectsAnythingElse(string? value) => EditionOrder.Parse(value).Should().BeNull();

    [Fact]
    public void Year_IsTheFourDigitYear()
    {
        EditionOrder.Year(DndVersion.Edition2014).Should().Be("2014");
        EditionOrder.Year(DndVersion.Edition2024).Should().Be("2024");
    }
}
