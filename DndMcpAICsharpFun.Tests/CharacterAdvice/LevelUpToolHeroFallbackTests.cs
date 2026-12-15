using System.Text.Json;

using AwesomeAssertions;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Campaigns;
using DndMcpAICsharpFun.Features.CharacterAdvice;
using DndMcpAICsharpFun.Tests.Chat;
using DndMcpAICsharpFun.Tests.Persistence;
using DndMcpAICsharpFun.Tests.TestDoubles;

using Microsoft.Extensions.AI;

using Xunit;

namespace DndMcpAICsharpFun.Tests.CharacterAdvice;

/// <summary>plan_level_up when the model passes a hero id that is not the caller's: guide it, never read the hero.</summary>
[Collection("postgres")]
public sealed class LevelUpToolHeroFallbackTests(PostgresFixture pg) : IAsyncLifetime
{
    public async ValueTask InitializeAsync() => await pg.ResetAsync();
    public ValueTask DisposeAsync() => ValueTask.CompletedTask;

    private async Task<(long SnapshotId, long OwnerId)> SeedHeroAsync()
    {
        await using var db = pg.NewContext();
        var user = new User(0, $"owner-{Guid.NewGuid():N}");
        db.Users.Add(user);
        await db.SaveChangesAsync();
        var campaign = new DndMcpAICsharpFun.Domain.Campaign(0, user.Id, "C", "", DateTime.UtcNow, Edition: DndVersion.Edition2014);
        db.Campaigns.Add(campaign);
        await db.SaveChangesAsync();
        var hero = new Hero(0, campaign.Id, "Hero", DateTime.UtcNow) { UserId = user.Id };
        db.Heroes.Add(hero);
        await db.SaveChangesAsync();
        var sheet = new CharacterSheet { Constitution = 14 };
        sheet.SetSingleClass("Fighter", "", 3);
        var snapshot = new HeroSnapshot(0, hero.Id, 1, "L1", 3, DateTime.UtcNow, sheet);
        db.HeroSnapshots.Add(snapshot);
        await db.SaveChangesAsync();
        return (snapshot.Id, user.Id);
    }

    private async Task<AIFunction> ToolAsync(long userId)
    {
        var retrieval = new LevelUpHerolessTests.FighterRetrieval();
        var levelUp = new LevelUpAdviceService(
            new HeroRepository(new TestDb(pg), TimeProvider.System, pg.Gate), retrieval, new LevelUpPlanner(), new EntityOptionProvider(retrieval));
        var client = new FakeChatClient();
        using var tests = new DndChatServiceTests();
        var svc = tests.CreateService(client, levelUpService: levelUp, httpContextAccessor: DndChatServiceTests.AuthenticatedAs(userId));
        await svc.SendAsync("Level up", false, CancellationToken.None);
        return client.LastOptions!.Tools!.OfType<AIFunction>().Single(t => t.Name == "plan_level_up");
    }

    private static AIFunctionArguments Args(Dictionary<string, object?> dict) => new(dict);

    [Fact]
    public async Task ForeignHeroId_withClassAndLevel_returnsHerolessPlan_withNote()
    {
        using var _ = pg.Session.RunAsUser(1);
        var (foreignId, _) = await SeedHeroAsync();
        var tool = await ToolAsync(userId: 999_999);

        var result = (JsonElement)(await tool.InvokeAsync(
            Args(new() { ["heroSnapshotId"] = foreignId, ["className"] = "Fighter", ["currentLevel"] = 4 }),
            CancellationToken.None))!;

        var json = result.GetRawText();
        json.Should().Contain($"Hero snapshot {foreignId} was not found among your heroes, so this plan uses only the class and level.");
        json.Should().Contain(LevelUpAdviceService.HerolessHpNote);
        result.GetProperty("heroName").GetString().Should().BeEmpty();   // nothing of the foreign hero is read
    }

    [Fact]
    public async Task UnknownHeroId_alone_returnsGuidanceMessage_withoutThrowing()
    {
        using var _ = pg.Session.RunAsUser(1);
        var tool = await ToolAsync(userId: 999_999);

        var result = (JsonElement)(await tool.InvokeAsync(
            Args(new() { ["heroSnapshotId"] = 424242L }), CancellationToken.None))!;

        result.GetString().Should().Be(
            "No saved hero with id 424242. Call plan_level_up again with className and currentLevel (and subclass if known), without heroSnapshotId.");
    }

    [Fact]
    public async Task NoHero_targetClassWithoutClassName_isTakenAsTheClass()
    {
        using var _ = pg.Session.RunAsUser(1);
        // The 8B model passes the class it was told as targetClass ("level 2 rogue" → targetClass "Rogue");
        // without a hero that is the class being levelled, so it plans instead of refusing.
        var tool = await ToolAsync(userId: 999_999);

        var result = (JsonElement)(await tool.InvokeAsync(
            Args(new() { ["targetClass"] = "Fighter", ["currentLevel"] = 4 }), CancellationToken.None))!;

        result.ValueKind.Should().Be(JsonValueKind.Object);
        result.GetProperty("candidates")[0].GetProperty("className").GetString().Should().Be("Fighter");
        result.GetRawText().Should().Contain(LevelUpAdviceService.HerolessHpNote);
    }

    [Fact]
    public async Task OwnedHeroId_stillTakesTheHeroPath()
    {
        var (snapshotId, ownerId) = await SeedHeroAsync();
        using var _ = pg.Session.RunAsUser(ownerId);
        var tool = await ToolAsync(ownerId);

        var result = (JsonElement)(await tool.InvokeAsync(
            Args(new() { ["heroSnapshotId"] = snapshotId, ["className"] = "Barbarian", ["currentLevel"] = 9 }),
            CancellationToken.None))!;

        result.GetProperty("heroName").GetString().Should().Be("Hero");
        result.GetRawText().Should().NotContain("not found among your heroes");
        result.GetProperty("candidates")[0].GetProperty("className").GetString().Should().Be("Fighter");
    }
}