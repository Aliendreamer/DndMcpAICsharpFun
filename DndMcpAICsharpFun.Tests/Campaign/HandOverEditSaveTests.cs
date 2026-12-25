using AwesomeAssertions;
using AwesomeAssertions.Execution;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Campaigns;
using DndMcpAICsharpFun.Features.Campaigns.Gifts;
using DndMcpAICsharpFun.Tests.Persistence;

using Microsoft.EntityFrameworkCore;

using static DndMcpAICsharpFun.Tests.Campaign.CampaignAccessWorld;

namespace DndMcpAICsharpFun.Tests.Campaign;

/// <summary>The editor was opened, an item changed hands, then the editor saved.</summary>
[Collection("postgres")]
public sealed class HandOverEditSaveTests(PostgresFixture pg) : IAsyncLifetime
{
    private const long TomId = StrangerId;

    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    private long _aria, _tom;

    public async ValueTask InitializeAsync()
    {
        await pg.ResetAsync();
        var campaign = await SeedCampaignAsync(pg, isPublic: false, archived: false);
        await pg.MemberAsync(campaign, TomId, CampaignRole.Player);
        _aria = await HeroAsync(campaign, PlayerId, "Aria", "Rope", "Torch");
        _tom = await HeroAsync(campaign, TomId, "Tom");
    }

    public ValueTask DisposeAsync() => ValueTask.CompletedTask;

    private async Task<long> HeroAsync(long campaign, long user, string name, params EquipmentLine[] equipment)
    {
        await using var db = pg.NewContext();
        var hero = new Hero(0, campaign, name, DateTime.UtcNow) { UserId = user };
        db.Heroes.Add(hero);
        await db.SaveChangesAsync(Ct);
        var sheet = new CharacterSheet { Equipment = [.. equipment] };
        db.HeroSnapshots.Add(new HeroSnapshot(0, hero.Id, 0, "Created", 3, DateTime.UtcNow, sheet));
        await db.SaveChangesAsync(Ct);
        return hero.Id;
    }

    private async Task<HeroSnapshot> NewestAsync(long hero)
    {
        await using var db = pg.NewContext();
        return await db.HeroSnapshots.AsNoTracking().Where(s => s.HeroId == hero)
            .OrderByDescending(s => s.CreatedAt).FirstAsync(Ct);
    }

    /// <summary>Opens the editor on the hero, gives its Rope away, then saves what <paramref name="edit"/> made.</summary>
    private async Task SaveAfterGiftAsync(Action<CharacterSheet> edit)
    {
        var opened = await NewestAsync(_aria);
        var sheet = (await NewestAsync(_aria)).Sheet;
        using var _ = pg.Session.RunAsUser(PlayerId);
        (await new HeroHandOverRepository(new TestDb(pg))
            .GiveItemAsync(_aria, _tom, opened.Id, opened.Sheet.Equipment[0], 1, Ct)).Should().Be(HandOverResult.Given);
        edit(sheet);
        await new HeroRepository(new TestDb(pg), TimeProvider.System, pg.Gate)
            .SaveSnapshotAsync(PlayerId, _aria, 1, "Edit", sheet, editedFrom: opened.Id);
    }

    [Fact]
    public async Task An_edit_elsewhere_on_the_sheet_keeps_the_gift_and_the_item_exists_once()
    {
        await SaveAfterGiftAsync(s => s.MaxHitPoints = 30);

        using var _ = new AssertionScope();
        var mine = (await NewestAsync(_aria)).Sheet;
        mine.MaxHitPoints.Should().Be(30);
        mine.EquipmentNames.Should().Equal("Torch");
        (await NewestAsync(_tom)).Sheet.EquipmentNames.Should().Equal("Rope");
    }

    [Fact]
    public async Task An_edit_of_the_equipment_is_refused_and_nothing_is_saved()
    {
        var save = () => SaveAfterGiftAsync(s => s.Equipment.Add(new EquipmentLine("Bow")));

        await save.Should().ThrowExactlyAsync<HeroItemsChangedException>();
        using var _ = new AssertionScope();
        (await NewestAsync(_aria)).Sheet.EquipmentNames.Should().Equal("Torch");
        (await NewestAsync(_tom)).Sheet.EquipmentNames.Should().Equal("Rope");
    }
}