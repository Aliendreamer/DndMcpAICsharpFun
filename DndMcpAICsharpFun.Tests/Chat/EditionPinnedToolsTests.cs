using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Chat;

using FluentAssertions;

using Microsoft.Extensions.AI;

using Xunit;

namespace DndMcpAICsharpFun.Tests.Chat;

public sealed class EditionPinnedToolsTests
{
    private static AIFunction Search(string name, List<string?> seen) =>
        AIFunctionFactory.Create((string query, string? edition = null) => { seen.Add(edition); return query; }, name);

    [Fact]
    public async Task Pin_OverwritesModelEdition()
    {
        var seen = new List<string?>();
        var pinned = EditionPinnedTools.Pin([Search("search_entities", seen)], DndVersion.Edition2014);

        var tool = pinned.OfType<AIFunction>().Single();
        await tool.InvokeAsync(new AIFunctionArguments(new Dictionary<string, object?> { ["query"] = "x", ["edition"] = "2024" }), TestContext.Current.CancellationToken);

        seen.Should().Equal("2014");
    }

    [Theory]
    [InlineData("search_entities")]
    [InlineData("search_lore")]
    [InlineData("search_dnd")]
    public async Task Pin_AddsEditionWhenMissing(string name)
    {
        var seen = new List<string?>();
        var pinned = EditionPinnedTools.Pin([Search(name, seen)], DndVersion.Edition2024);

        await pinned.OfType<AIFunction>().Single()
            .InvokeAsync(new AIFunctionArguments(new Dictionary<string, object?> { ["query"] = "x" }), TestContext.Current.CancellationToken);

        seen.Should().Equal("2024");
    }

    [Fact]
    public void Pin_LeavesOtherToolsUntouched()
    {
        var other = Search("get_entity", []);

        var pinned = EditionPinnedTools.Pin([other], DndVersion.Edition2024);

        pinned.Single().Should().BeSameAs(other);
    }

    [Fact]
    public void Pin_KeepsNameAndSchema()
    {
        var original = Search("search_dnd", []);

        var pinned = EditionPinnedTools.Pin([original], DndVersion.Edition2014).Single();

        pinned.Name.Should().Be("search_dnd");
        ((AIFunction)pinned).JsonSchema.ToString().Should().Be(original.JsonSchema.ToString());
    }
}
