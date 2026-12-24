using AwesomeAssertions;

using DndMcpAICsharpFun.Domain.Entities;
using DndMcpAICsharpFun.Features.Admin.Review;

using ReviewPage = DndMcpAICsharpFun.CompanionUI.Pages.Review.Review;

namespace DndMcpAICsharpFun.Tests.Admin;

public sealed class ReviewPageNavigationTests
{
    private static ReviewListItem Item(string id) => new(id, id, EntityType.Monster, "bgg", 1, true, []);

    [Fact]
    public void After_an_approval_the_next_unreviewed_item_is_selected()
    {
        // approved "b" (was index 1) has left the flagged-only list
        ReviewPage.NextAfterApprove([Item("a"), Item("c"), Item("d")], "b", 1).Should().Be("c");
        // still listed: step past it
        ReviewPage.NextAfterApprove([Item("a"), Item("b"), Item("c")], "b", 1).Should().Be("c");
        // the last one
        ReviewPage.NextAfterApprove([Item("a"), Item("b")], "c", 2).Should().BeNull();
        ReviewPage.NextAfterApprove([Item("a"), Item("b")], "b", 1).Should().BeNull();
        ReviewPage.NextAfterApprove([], "a", 0).Should().BeNull();

        var counts = new Dictionary<string, int> { ["Monster"] = 0, ["Rule"] = 4, ["Lore"] = 9 };
        ReviewPage.NextType(counts, "Monster").Should().Be("Lore");
        ReviewPage.NextType(new Dictionary<string, int> { ["Monster"] = 0 }, "Monster").Should().Be("");
    }

    [Fact]
    public void The_type_filter_and_the_missing_fields_of_an_entity()
    {
        var lore = new ReviewListItem("l", "l", EntityType.Lore, "erlw", 1, true, []);
        var items = new[] { Item("a"), lore, Item("b") };

        ReviewPage.FilterByType(items, "Lore").Should().ContainSingle().Which.Id.Should().Be("l");
        ReviewPage.FilterByType(items, "Monster").Select(i => i.Id).Should().Equal("a", "b");
        ReviewPage.FilterByType(items, "").Should().HaveCount(3);
        ReviewPage.FilterByType(items, ReviewPage.AllButLore).Select(i => i.Id).Should().Equal("a", "b");

        var schema = System.Text.Json.JsonDocument.Parse(
            """{"properties":{"type":{},"value":{},"weight":{},"entries":{}}}""").RootElement;
        var fields = System.Text.Json.JsonDocument.Parse("""{"type":"TAH","entries":[]}""").RootElement;
        var empty = System.Text.Json.JsonDocument.Parse("{}").RootElement;

        ReviewPage.MissingSchemaFields(fields, schema).Should().Equal("value", "weight");
        ReviewPage.MissingSchemaFields(empty, schema).Should().Equal("type", "value", "weight", "entries");
    }
}
