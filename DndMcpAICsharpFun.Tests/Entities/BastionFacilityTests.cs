using System.Text.Json;

using DndMcpAICsharpFun.Domain.Entities;
using DndMcpAICsharpFun.Features.Entities;
using DndMcpAICsharpFun.Features.Entities.CanonicalText;

using FluentAssertions;

using NJsonSchema;

using Xunit;

namespace DndMcpAICsharpFun.Tests.Entities;

public class BastionFacilityTests
{
    private const string Barrack =
        "{\"level\":5,\"prerequisite\":\"None\",\"space\":\"Roomy\",\"hirelings\":\"1\",\"orders\":[\"Recruit\"]," +
        "\"entries\":[\"A Bastion can have more than one Barrack.\"]}";

    private static JsonElement J(string json) => JsonSerializer.Deserialize<JsonElement>(json);

    [Fact]
    public void Renderer_renders_level_prerequisite_orders_and_first_entry()
    {
        new BastionFacilityCanonicalTextRenderer().Render("Barrack", J(Barrack)).Should().Be(
            "Barrack. Level 5 bastion facility. Prerequisite: None. Orders: Recruit. A Bastion can have more than one Barrack.");
    }

    [Fact]
    public void Renderer_omits_prerequisite_when_absent_and_joins_orders()
    {
        var f = J("{\"level\":5,\"orders\":[\"Craft\",\"Trade\"],\"entries\":[\"First entry.\"]}");
        new BastionFacilityCanonicalTextRenderer().Render("Workshop", f).Should().Be(
            "Workshop. Level 5 bastion facility. Orders: Craft, Trade. First entry.");
    }

    private static async Task<JsonSchema> LoadSchema() => await JsonSchema.FromFileAsync(
        Path.Combine(AppContext.BaseDirectory, "Schemas", "canonical", "BastionFacilityFields.schema.json"));

    [Fact]
    public async Task Schema_accepts_a_facility()
    {
        (await LoadSchema()).Validate(Barrack).Should().BeEmpty();
    }

    [Fact]
    public async Task Schema_rejects_an_extra_key()
    {
        (await LoadSchema()).Validate(Barrack.Replace("{\"level\"", "{\"gear\":1,\"level\"")).Should().NotBeEmpty();
    }

    [Fact]
    public async Task Schema_rejects_missing_orders()
    {
        var noOrders = Barrack.Replace("\"orders\":[\"Recruit\"],", "");
        (await LoadSchema()).Validate(noOrders).Should().NotBeEmpty();
    }

    [Fact]
    public void Dispatcher_renders_a_facility_through_its_renderer()
    {
        var env = new EntityEnvelope("dmg24.bastionfacility.barrack", EntityType.BastionFacility, "Barrack", "DMG", "2024", 1,
            new FirstAppearance("DMG", "2024", 1), [], [], "", J(Barrack));
        var text = new EntityCanonicalTextDispatcher().Render(env);
        text.Should().StartWith("Barrack. Level 5 bastion facility. Prerequisite: None. Orders: Recruit.");
    }
}
