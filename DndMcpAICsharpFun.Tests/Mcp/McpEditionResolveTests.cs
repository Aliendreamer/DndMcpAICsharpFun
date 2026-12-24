using System.Text.Json;

using AwesomeAssertions;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Mcp;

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

    [Fact]
    public async Task An_edition_resolves_is_an_error_or_is_nothing()
    {
        using var _ = new AwesomeAssertions.Execution.AssertionScope();
        foreach (var (name, tool, value, expected, message) in new (string, string, object?, DndVersion?, string?)[]
        {
            ("2014", "search_dnd", "2014", DndVersion.Edition2014, null),
            ("2024", "search_dnd", "2024", DndVersion.Edition2024, null),
            ("5e", "search_dnd", "5e", null, McpEditionRules.BadValueError),
            ("empty", "search_dnd", "", null, McpEditionRules.BadValueError),
            ("a number", "search_dnd", 2014, null, McpEditionRules.BadValueError),
            ("missing on a required tool", "search_dnd", null, null, McpEditionRules.RequiredError),
            ("missing on an optional tool", "search_lore", null, null, null),
        })
        {
            var (edition, error) = value is null ? await Resolve(tool) : await Resolve(tool, ("edition", value));

            edition.Should().Be(expected, name);
            error.Should().Be(message, name);
        }
    }

    [Fact]
    public void TryParse_AcceptsOnlyTheTwoStrings()
    {
        using var _ = new AwesomeAssertions.Execution.AssertionScope();
        foreach (var (json, ok) in new[]
        {
            ("\"2014\"", true), ("\"2024\"", true), ("2014", false),
            ("\"Edition2024\"", false), ("\"2025\"", false), ("null", false),
        })
        {
            using var doc = JsonDocument.Parse(json);
            McpEditionRules.TryParse(doc.RootElement.Clone(), out var _, out var error).Should().Be(ok, $"value {json}");
            (error is null).Should().Be(ok, $"value {json}");
        }
    }
}
