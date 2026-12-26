using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Bastions;
using DndMcpAICsharpFun.Features.Campaigns;
using DndMcpAICsharpFun.Features.Campaigns.Members;
using DndMcpAICsharpFun.Features.Campaigns.Sessions;
using DndMcpAICsharpFun.Features.Campaigns.Stash;
using DndMcpAICsharpFun.Features.Combat.Live;
using DndMcpAICsharpFun.Features.Encounters;

using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace DndMcpAICsharpFun.BrowserTests;

/// <summary>What a path needs to exist before it starts, made through the app's own services.</summary>
public static class Seed
{
    public const string Dm = "browser-dm";
    public const string Player = "browser-player";

    /// <summary>
    /// A campaign of <see cref="Dm"/> with <see cref="Player"/> as a player. Both get their user by signing in once, as
    /// anyone does.
    /// </summary>
    public static async Task<(long CampaignId, long DmId, long PlayerId)> CampaignAsync(
        BrowserApp app, Func<string, Task<BrowserSession>> open, string name, DndVersion edition = DndVersion.Edition2014)
    {
        foreach (var user in new[] { Dm, Player })
        {
            await using var db = app.NewOwnerContext();
            if (await db.Users.AnyAsync(u => u.Username == user)) continue;
            await (await open(user)).SignInAsync("/campaigns");
        }

        long dm, player;
        await using (var db = app.NewOwnerContext())
        {
            dm = (await db.Users.SingleAsync(u => u.Username == Dm)).Id;
            player = (await db.Users.SingleAsync(u => u.Username == Player)).Id;
        }

        var campaign = await app.AsUserAsync(dm, s => s.GetRequiredService<CampaignRepository>().CreateAsync(dm, name, "", edition: edition));
        var invited = await app.AsUserAsync(dm, s => s.GetRequiredService<CampaignMemberService>()
            .InviteAsync(campaign, dm, $"{Player}@example.test", CampaignRole.Player, CancellationToken.None));
        var joined = await app.AsUserAsync(player, s => s.GetRequiredService<CampaignMemberService>()
            .RespondAsync(campaign, player, accept: true, CancellationToken.None));
        if (invited != InviteResult.Invited || !joined)
            throw new InvalidOperationException($"The player did not get into the campaign: {invited}, {joined}.");
        return (campaign, dm, player);
    }

    public const string HeroName = "Vex Ashgrove";
    public const string BastionName = "The Grey Tower";
    public const string HistoryTitle = "The bridge at Harrow";
    public const string NoteTitle = "Ask about the ferryman";
    public const string EncounterName = "Goblins on the road";
    public const string MonsterName = "Goblin";

    public sealed record Content(long CampaignId, long DmId, long HeroId, long BastionId, long CampaignEncounterId);

    /// <summary>
    /// The campaign of <see cref="CampaignAsync"/> with something for its pages to show: a hero of the DM with a sheet, a
    /// session with a history entry, a note, a Bastion, coins and an item in the stash, and a saved encounter.
    /// </summary>
    public static async Task<Content> ContentAsync(BrowserApp app, Func<string, Task<BrowserSession>> open, string name)
    {
        var (campaign, dm, _) = await CampaignAsync(app, open, name, DndVersion.Edition2024); // Bastions are 2024 only
        return await app.AsUserAsync(dm, async services =>
        {
            var heroes = services.GetRequiredService<HeroRepository>();
#pragma warning disable CS0618 // Test setup: a hero without the books' catalogue.
            var hero = await heroes.CreateAsync(campaign, HeroName);
#pragma warning restore CS0618
            var sheet = new CharacterSheet
            {
                Race = "Half-Elf",
                Background = "Sage",
                Alignment = "Neutral Good",
                Strength = 10,
                Dexterity = 14,
                Constitution = 14,
                Intelligence = 16,
                Wisdom = 12,
                Charisma = 10,
                MaxHitPoints = 20,
                CurrentHitPoints = 20,
                ArmorClass = 12,
                Speed = 30,
                Initiative = 2,
                SpellcastingAbility = "Intelligence",
                SpellSaveDC = 13,
                SpellAttackBonus = 5,
                SpellSlots = [4, 2, 0, 0, 0, 0, 0, 0, 0],
                SpellsKnown = ["Fire Bolt", "Shield", "Misty Step"],
                Languages = ["Common", "Elvish"],
                SkillProficiencies = ["Arcana", "History"],
                WeaponProficiencies = ["Dagger"],
                Features = [new CharacterFeature { Name = "Darkvision", Description = "You see in dim light." }],
                Equipment = [new EquipmentLine("Dagger", 2), new EquipmentLine("Rope", 1)],
            };
            sheet.SetSingleClass("Wizard", "", 3);
            await heroes.SaveSnapshotAsync(dm, hero, 1, "Session one", sheet);

            var sessions = services.GetRequiredService<SessionRepository>();
            var session = await sessions.RunAsync(dm, campaign, CancellationToken.None);
            var history = await services.GetRequiredService<HistoryRepository>().AddAsync(
                dm, campaign, HistoryTitle, DateOnly.FromDateTime(services.GetRequiredService<TimeProvider>().GetUtcNow().UtcDateTime), "The party held the bridge.");
            var note = await services.GetRequiredService<NoteRepository>()
                .CreateAsync(dm, campaign, NoteTitle, "He knew the password.");

            var bastions = services.GetRequiredService<BastionService>();
            var bastion = await bastions.CreateAsync(dm, BastionName)
                ?? throw new InvalidOperationException("No Bastion.");
            await services.GetRequiredService<CampaignRepository>().SetUsesBastionsAsync(campaign, dm, true);
            var attached = await bastions.AttachToCampaignAsync(bastion.Id, campaign, dm);

            var stash = await services.GetRequiredService<StashRepository>()
                .PutAsync(campaign, new Coins(Gold: 25), [new StashItem("Silver key", 1)], CancellationToken.None);

            var encounters = services.GetRequiredService<EncounterLibraryRepository>();
            var saved = await encounters.SaveAsync(dm, new EncounterDraft(
                EncounterName, DndVersion.Edition2024, [new EncounterMonster("goblin", MonsterName, 3, 0.25, 50, 2, 7, "2d6", 15)],
                Difficulty.Medium, Difficulty.Medium, 150, 300, null, null, [3]), CancellationToken.None);
            if (saved.Id is not { } savedId) throw new InvalidOperationException($"No encounter: {saved.Error}");
            var used = await encounters.UseInCampaignAsync(dm, savedId, campaign, CancellationToken.None);
            var copy = (await encounters.ListForCampaignAsync(campaign, CancellationToken.None)).Single().Id;

            if (session is null || history is null || note is null || attached is not null || stash != StashResult.Done
                || used.Error is not null)
                throw new InvalidOperationException(
                    $"Seeding failed: {session is null}, {history}, {note}, {attached}, {stash}, {used.Error}.");
            return new Content(campaign, dm, hero, bastion.Id, copy);
        });
    }

    public static async Task StartFightAsync(BrowserApp app, Content content)
    {
        var refusal = await app.AsUserAsync(content.DmId, s => s.GetRequiredService<FightService>().StartEncounterAsync(
            content.CampaignId, content.DmId, content.CampaignEncounterId, DndVersion.Edition2024, hidden: false));
        if (refusal != FightRefusal.None)
            throw new InvalidOperationException($"The fight did not start: {refusal}.");
    }
}