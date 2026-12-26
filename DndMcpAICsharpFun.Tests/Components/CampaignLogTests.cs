using System.Text.Json;

using AwesomeAssertions;

using Bunit;

using DndMcpAICsharpFun.CompanionUI.Components;
using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Campaigns;
using DndMcpAICsharpFun.Tests.Persistence;

using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

using static DndMcpAICsharpFun.Tests.Campaign.CampaignAccessWorld;

namespace DndMcpAICsharpFun.Tests.Components;

/// <summary>The table's log panel: the question before a delete, and the older entries on request.</summary>
[Collection("postgres")]
public sealed class CampaignLogTests(PostgresFixture pg) : IAsyncLifetime
{
    private static CancellationToken Ct => Xunit.TestContext.Current.CancellationToken;
    private static readonly TimeSpan Wait = TimeSpan.FromSeconds(10);
    private static readonly DateTime Start = new(2026, 12, 1, 10, 0, 0, DateTimeKind.Utc);

    private readonly BunitContext _ctx = new();

    public async ValueTask InitializeAsync() => await pg.ResetAsync();

    public ValueTask DisposeAsync()
    {
        _ctx.Dispose();
        return ValueTask.CompletedTask;
    }

    private async Task AddAsync(long campaign, int from, int count)
    {
        await using var db = pg.NewContext();
        for (var i = from; i < from + count; i++)
            db.CampaignLogEntries.Add(new CampaignLogEntry
            {
                CampaignId = campaign,
                UserId = OwnerId,
                Kind = CampaignLogKind.Combat,
                CreatedAt = Start.AddMinutes(i),
                // The panel's line names the fight from the payload.
                PayloadJson = JsonSerializer.Serialize(new CombatLogPayload($"Fight {i:000}", "2014", 3, [])),
            });
        await db.SaveChangesAsync(Ct);
    }

    private IRenderedComponent<CampaignLog> Render(long campaign, long user = OwnerId)
    {
        _ctx.Services.AddLogging();
        _ctx.Services.AddSingleton(pg.Session);
        _ctx.Services.AddSingleton(new CampaignLogRepository(new TestDb(pg), TimeProvider.System, pg.Gate));
        return _ctx.Render<CampaignLog>(p => p.Add(x => x.CampaignId, campaign).Add(x => x.UserId, user));
    }

    private static string[] Lines(IRenderedComponent<CampaignLog> cut) =>
        [.. cut.FindAll("li.log-entry .log-line").Select(l => l.TextContent)];

    private async Task<int> StoredAsync()
    {
        await using var db = pg.NewContext();
        return await db.CampaignLogEntries.CountAsync(Ct);
    }

    [Fact]
    public async Task A_player_opens_the_rounds_of_an_ended_fight_and_an_older_entry_has_none()
    {
        var c = await SeedCampaignAsync(pg, isPublic: false, archived: false);
        await AddAsync(c, 0, 1);
        await using (var db = pg.NewContext())
        {
            db.CampaignLogEntries.Add(new CampaignLogEntry
            {
                CampaignId = c,
                UserId = OwnerId,
                Kind = CampaignLogKind.Combat,
                CreatedAt = Start.AddMinutes(1),
                PayloadJson = JsonSerializer.Serialize(new CombatLogPayload(
                    "Ambush", "2014", 1, [], [new CombatRoundLog(1, ["Goblin 1 is hit"])])),
            });
            await db.SaveChangesAsync(Ct);
        }

        using var _ = pg.Session.RunAsUser(PlayerId);
        var cut = Render(c, PlayerId);
        cut.WaitForAssertion(() => Lines(cut).Should().HaveCount(2), Wait);

        var button = cut.FindAll("button.fight-rounds-open").Should().ContainSingle().Subject;
        button.GetAttribute("aria-expanded").Should().Be("false");
        cut.Markup.Should().NotContain("Goblin 1 is hit");
        cut.Do(() => cut.Find("button.fight-rounds-open").Click());

        cut.Find("button.fight-rounds-open").GetAttribute("aria-expanded").Should().Be("true");
        cut.Find(".fight-rounds-list").TextContent.Should().Contain("Round 1").And.Contain("Goblin 1 is hit");
    }

    [Fact]
    public async Task Deleting_an_entry_asks_first()
    {
        var c = await SeedCampaignAsync(pg, isPublic: false, archived: false);
        await AddAsync(c, 0, 1);
        using var _ = pg.Session.RunAsUser(OwnerId);
        var cut = Render(c);
        cut.WaitForAssertion(() => Lines(cut).Should().ContainSingle(), Wait);

        cut.Do(() => cut.Find("button.log-delete").Click());
        cut.WaitForAssertion(() => cut.Find(".clear-confirm"), Wait);
        (await StoredAsync()).Should().Be(1, "nothing happens before the confirm");
        cut.Do(() => cut.Find(".clear-confirm .btn-cancel").Click());
        cut.WaitForAssertion(() => cut.FindAll(".clear-confirm").Should().BeEmpty(), Wait);
        (await StoredAsync()).Should().Be(1);

        cut.Do(() => cut.Find("button.log-delete").Click());
        cut.Do(() => cut.Find(".clear-confirm .btn-danger").Click());

        cut.WaitForAssertion(() => Lines(cut).Should().BeEmpty(), Wait);
        (await StoredAsync()).Should().Be(0);
    }

    [Fact]
    public async Task Older_entries_come_on_request_and_a_reload_keeps_the_length()
    {
        var c = await SeedCampaignAsync(pg, isPublic: false, archived: false);
        await AddAsync(c, 0, 120);
        using var _ = pg.Session.RunAsUser(OwnerId);
        var cut = Render(c);
        cut.WaitForAssertion(() => Lines(cut).Should().HaveCount(50), Wait);
        Lines(cut)[0].Should().Contain("Fight 119");

        cut.Do(() => cut.Find("button.log-older").Click());
        cut.WaitForAssertion(() => Lines(cut).Should().HaveCount(100), Wait);

        await AddAsync(c, 120, 1);
        await cut.InvokeAsync(cut.Instance.RefreshAsync);

        cut.WaitForAssertion(() => Lines(cut)[0].Should().Contain("Fight 120"), Wait);
        Lines(cut).Should().HaveCount(100);
        cut.Do(() => cut.Find("button.log-older").Click());
        cut.WaitForAssertion(() => Lines(cut).Should().HaveCount(121), Wait);
        cut.FindAll("button.log-older").Should().BeEmpty();
    }
}