using AwesomeAssertions;
using AwesomeAssertions.Execution;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Chat;

using Microsoft.Extensions.AI;

using Xunit;

namespace DndMcpAICsharpFun.Tests.Chat;

public sealed class EditionPinnedToolsTests
{
    private static AIFunction Search(string name, List<string?> seen) =>
        AIFunctionFactory.Create((string query, string? edition = null) => { seen.Add(edition); return query; }, name);

    [Fact]
    public async Task Pin_sets_the_edition_of_the_search_tools_only_and_keeps_their_name_and_schema()
    {
        using var _ = new AssertionScope();
        foreach (var (name, sent) in new (string, string?)[]
        {
            ("search_entities", "2024"),     // the model named the other edition: overwritten
            ("search_entities", null),
            ("search_lore", null),
            ("search_dnd", null),
        })
        {
            var seen = new List<string?>();
            var original = Search(name, seen);
            var chat = sent is null ? DndVersion.Edition2024 : DndVersion.Edition2014;
            var pinned = EditionPinnedTools.Pin([original], chat).OfType<AIFunction>().Single();
            var args = new Dictionary<string, object?> { ["query"] = "x" };
            if (sent is not null) args["edition"] = sent;

            await pinned.InvokeAsync(new AIFunctionArguments(args), TestContext.Current.CancellationToken);

            seen.Should().Equal([sent is null ? "2024" : "2014"], $"{name}, model sent {sent}");
            pinned.Name.Should().Be(name);
            pinned.JsonSchema.ToString().Should().Be(original.JsonSchema.ToString(), name);
        }

        var other = Search("get_entity", []);
        EditionPinnedTools.Pin([other], DndVersion.Edition2024).Single().Should().BeSameAs(other);
    }
}
