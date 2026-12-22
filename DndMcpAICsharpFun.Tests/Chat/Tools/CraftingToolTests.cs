using System.Text.Json;

using AwesomeAssertions;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Chat.Tools;

namespace DndMcpAICsharpFun.Tests.Chat.Tools;

/// <summary>Crafting is testable on its own: no hero, campaign, encounter or lore service is set up.</summary>
public sealed class CraftingToolTests
{
    private static readonly CraftingTool Tool = new();

    [Theory]
    [InlineData(DndVersion.Edition2014, 1500, null, null, "\"kind\":\"nonmagical\"")]
    [InlineData(DndVersion.Edition2024, 1500, null, 3, "Normally only one other character can assist")]
    [InlineData(DndVersion.Edition2014, null, "very rare", null, "Xanathar's Guide to Everything — Crafting Magic Items")]
    [InlineData(DndVersion.Edition2024, null, "rare", null, "Dungeon Master's Guide (2024)")]
    [InlineData(DndVersion.Edition2014, 100, "rare", null, "Supply exactly ONE")]
    [InlineData(DndVersion.Edition2024, null, null, null, "Supply exactly ONE")]
    [InlineData(DndVersion.Edition2014, 0, null, null, "marketValue must be a positive gold amount.")]
    [InlineData(DndVersion.Edition2024, null, "mythic", null, "Unknown rarity.")]
    public async Task Crafting_answers_without_any_service(
        DndVersion edition, int? marketValue, string? rarity, int? crafters, string expected)
    {
        var context = new CompanionToolContext(1, edition, ExplicitEdition: false);

        var direct = JsonSerializer.Serialize(Tool.Invoke(context, marketValue, rarity, crafters), Plain);
        var bound = new Microsoft.Extensions.AI.AIFunctionArguments();
        if (marketValue is not null) bound["marketValue"] = marketValue;
        if (rarity is not null) bound["rarity"] = rarity;
        if (crafters is not null) bound["crafters"] = crafters;
        var offered = (JsonElement)(await Tool.Create(context).InvokeAsync(bound, TestContext.Current.CancellationToken))!;

        direct.Should().Contain(expected);
        JsonSerializer.Serialize(offered, Plain).Should().Be(direct);
    }

    private static readonly JsonSerializerOptions Plain = new(JsonSerializerDefaults.Web)
    {
        Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
    };
}
