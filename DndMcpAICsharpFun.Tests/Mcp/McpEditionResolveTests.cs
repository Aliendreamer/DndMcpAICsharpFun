using System.Text.Json;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Mcp;

using FluentAssertions;

namespace DndMcpAICsharpFun.Tests.Mcp;

/// <summary>Pins the three outcomes of <see cref="McpEditionRules.ResolveAsync"/>: resolved, error, neither.</summary>
public sealed class McpEditionResolveTests
{
    private static async Task<(DndVersion? Edition, string? Error)> Resolve(
        string tool, params (string Key, object Value)[] args)
    {
        var rules = new McpEditionRules(null!, null!);
        var dict = args.ToDictionary(a => a.Key, a => JsonSerializer.SerializeToElement(a.Value));
        var r = await rules.ResolveAsync(tool, dict, 1, default);
        return r switch
        {
            ResolvedEdition e => (e.Edition, null),
            NoEdition => (null, null),
            EditionError e => (null, e.Message),
        };
    }

    [Theory]
    [InlineData("2014", DndVersion.Edition2014)]
    [InlineData("2024", DndVersion.Edition2024)]
    public async Task Explicit_edition_resolves(string value, DndVersion expected)
    {
        var (edition, error) = await Resolve("search_dnd", ("edition", value));
        error.Should().BeNull();
        edition.Should().Be(expected);
    }

    [Theory]
    [InlineData("5e")]
    [InlineData("")]
    public async Task Bad_edition_value_is_the_bad_value_error(string value)
    {
        var (edition, error) = await Resolve("search_dnd", ("edition", value));
        edition.Should().BeNull();
        error.Should().Be(McpEditionRules.BadValueError);
    }

    [Fact]
    public async Task Numeric_edition_is_the_bad_value_error()
    {
        var (edition, error) = await Resolve("search_dnd", ("edition", 2014));
        edition.Should().BeNull();
        error.Should().Be(McpEditionRules.BadValueError);
    }

    [Fact]
    public async Task Missing_edition_on_a_required_tool_is_the_required_error()
    {
        var (edition, error) = await Resolve("search_dnd");
        edition.Should().BeNull();
        error.Should().Be(McpEditionRules.RequiredError);
    }

    [Fact]
    public async Task Missing_edition_on_an_optional_tool_resolves_to_nothing()
    {
        var (edition, error) = await Resolve("search_lore");
        edition.Should().BeNull();
        error.Should().BeNull();
    }
}
