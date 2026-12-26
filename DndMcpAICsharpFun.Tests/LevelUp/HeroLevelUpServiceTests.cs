using System.Text.Json;

using AwesomeAssertions;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Domain.Entities.Fields;
using DndMcpAICsharpFun.Features.Campaigns;
using DndMcpAICsharpFun.Features.CharacterAdvice;
using DndMcpAICsharpFun.Features.LevelUp;
using DndMcpAICsharpFun.Tests.Persistence;
using DndMcpAICsharpFun.Tests.PopularBuilds;

using Xunit;

namespace DndMcpAICsharpFun.Tests.LevelUp;

[Collection("postgres")]
public sealed class HeroLevelUpServiceTests(PostgresFixture pg) : IAsyncLifetime
{
    private readonly HeroRepository _heroes = new(new TestDb(pg), TimeProvider.System, pg.Gate);
    private readonly CampaignRepository _campaigns = new(new TestDb(pg), TimeProvider.System, pg.Gate);
    private readonly SwitchableData _data = new();

    public async ValueTask InitializeAsync() => await pg.ResetAsync();
    public ValueTask DisposeAsync() => ValueTask.CompletedTask;

    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    /// <summary>Fighter from the real canonical books; can be told to fail like a downed Qdrant.</summary>
    private sealed class SwitchableData : IClassDataSource
    {
        public bool Down { get; set; }
        /// <summary>The feat list came back empty (the store failed).</summary>
        public bool NoFeats { get; set; }

        private readonly Dictionary<DndVersion, ClassData> _fighters = new()
        {
            [DndVersion.Edition2014] = Load("phb14", DndVersion.Edition2014),
            [DndVersion.Edition2024] = Load("phb24", DndVersion.Edition2024),
        };

        private static ClassData Load(string book, DndVersion edition) => CanonicalBooks.LoadFighter(book, edition);

        public Task<ClassData?> GetClassAsync(string className, DndVersion edition, CancellationToken ct)
        {
            if (Down) throw new InvalidOperationException("Qdrant is down");
            return Task.FromResult(className == "Fighter" ? _fighters[edition] : null);
        }

        public Task<SubclassFields?> GetSubclassAsync(string subclass, DndVersion edition, CancellationToken ct) =>
            Task.FromResult<SubclassFields?>(null);

        public Task<IReadOnlyList<CitedOption>> OptionsAsync(
            ChoiceListKind kind, string className, int spellLevel, DndVersion edition, CancellationToken ct) =>
            Task.FromResult<IReadOnlyList<CitedOption>>(kind == ChoiceListKind.Feat && !NoFeats
                ? [new("feat.tough", "Tough", "PHB", "Level 4+"), new("feat.ea", "Elemental Adept", "PHB", null, true),
                    new("feat.gwm", "Great Weapon Master", "XPHB", null, false,
                        [new FeatAbility(new Dictionary<string, int> { ["STR"] = 1 }, [], 1)]),
                    new("feat.sentinel", "Sentinel", "XPHB", null, false,
                        [new FeatAbility(new Dictionary<string, int>(), ["STR", "DEX"], 1)]),
                    // Shapes from the books: choose amount 2 (tce.json, count 1); fixed + choose count 2 (phb14.json);
                    // two alternatives (a fixed one and a choose one). No feat in 5etools has these today.
                    new("feat.amount2", "Amount Two", "TCE", null, false,
                        [new FeatAbility(new Dictionary<string, int>(), ["STR", "DEX", "CON", "INT", "WIS", "CHA"], 2)]),
                    new("feat.count2", "Count Two", "PHB", null, false,
                        [new FeatAbility(new Dictionary<string, int> { ["CHA"] = 2 }, ["STR", "DEX", "CON", "INT", "WIS"], 1, 2)]),
                    new("feat.alt", "Either Or", "XPHB", null, false,
                        [new FeatAbility(new Dictionary<string, int> { ["STR"] = 1 }, [], 1),
                         new FeatAbility(new Dictionary<string, int>(), ["INT", "WIS", "CHA"], 1)])]
                : kind == ChoiceListKind.FightingStyle ? [new("fs.defense", "Defense", "PHB")] : []);
    }

    private HeroLevelUpService Service() => new(new LevelUpEngine(_data, new LevelUpPlanner()), _data, _heroes);

    private static CharacterSheet CampaignFighter(int level)
    {
        var s = new CharacterSheet { Strength = 15, Dexterity = 10, Constitution = 14, Intelligence = 10, Wisdom = 10, Charisma = 10 };
        s.SetSingleClass("Fighter", "Champion", level);
        s.MaxHitPoints = 44;
        return s;
    }

    private async Task<long> CampaignHeroAsync(CharacterSheet sheet, long userId = 1)
    {
        var campaignId = await _campaigns.CreateAsync(userId, "C", "d", edition: DndVersion.Edition2014);
        var id = await _heroes.CreateAsync(campaignId, "Sir Test");
        await _heroes.SaveSnapshotAsync(1, id, 1, "Imported", sheet);
        return id;
    }

    private async Task<long> PracticeHeroAsync(long userId = 1)
    {
        var sheet = new CharacterSheet
        {
            BaseScores = new AbilityScores(15, 13, 14, 8, 12, 10),
            Origin = new HeroOrigin { Species = "Human", Background = "Soldier" },
        };
        var step = new LevelStep
        {
            Level = 1,
            Class = "Fighter",
            ClassLevel = 1,
            Choices = new() { ["skills"] = "Acrobatics,Perception", ["fightingStyle"] = "Defense" },
        };
        var engine = new LevelUpEngine(_data, new LevelUpPlanner());
        var made = (await engine.ApplyStepAsync(sheet, step, DndVersion.Edition2014, Ct)).Sheet;
        return await _heroes.CreatePracticeAsync(userId, "Practice", DndVersion.Edition2014, made, "Level 1 (Fighter 1)");
    }

    private static LevelStep Fighter(params (string Key, string Value)[] choices) =>
        new() { Class = "Fighter", Choices = choices.ToDictionary(c => c.Key, c => c.Value) };

    private async Task<CharacterSheet> LatestAsync(long id) =>
        (await _heroes.GetForUserAsync(id, 1))!.Value.Hero.LatestSnapshot!.Sheet;

    /// <summary>The hero edited by hand on the Sheet tab: a new snapshot with the changed sheet.</summary>
    private async Task EditByHandAsync(long id, Action<CharacterSheet> edit)
    {
        var sheet = JsonSerializer.Deserialize<CharacterSheet>(JsonSerializer.Serialize(await LatestAsync(id)))!;
        edit(sheet);
        await _heroes.SaveSnapshotAsync(1, id, 9, "Hand edit", sheet);
    }

    /// <summary>A campaign (owner 1) with a Co-DM (2) and Players (3, 4), and a level-5 Fighter belonging to <paramref name="heroUser"/>.</summary>
    private async Task<(long CampaignId, long HeroId)> PartyHeroAsync(long heroUser)
    {
        var campaignId = await pg.CampaignAsync(1, "Party", DndVersion.Edition2014);
        await pg.MemberAsync(campaignId, 2, CampaignRole.CoDm);
        await pg.MemberAsync(campaignId, 3, CampaignRole.Player);
        await pg.MemberAsync(campaignId, 4, CampaignRole.Player);
        await using var db = pg.NewContext();
        var now = TimeProvider.System.GetUtcNow().UtcDateTime;
        var hero = new Hero(0, campaignId, "Party hero", now) { UserId = heroUser };
        db.Heroes.Add(hero);
        await db.SaveChangesAsync(Ct);
        db.HeroSnapshots.Add(new HeroSnapshot(0, hero.Id, 1, "Imported", 5, now, CampaignFighter(5)));
        await db.SaveChangesAsync(Ct);
        return (campaignId, hero.Id);
    }

    [Fact]
    public async Task Only_the_heros_owner_may_level_it()
    {
        var (_, owners) = await PartyHeroAsync(heroUser: 1);
        var (_, players) = await PartyHeroAsync(heroUser: 3);
        using (pg.Session.RunAsUser(2))
        {
            foreach (var hero in new[] { owners, players })
            {
                var coDm = () => Service().CommitStepAsync(hero, 2, 5, Fighter(("asi", "STR+2")), Ct);
                await coDm.Should().ThrowAsync<UnauthorizedAccessException>("a Co-DM corrects a hero, and never levels it");
            }

            (await _heroes.GetVisibleAsync(owners, 2))!.Value.Hero.LatestSnapshot!.Sheet.Level.Should().Be(5);
        }

        using (pg.Session.RunAsUser(4))
        {
            var player = () => Service().CommitStepAsync(players, 4, 5, Fighter(("asi", "STR+2")), Ct);
            await player.Should().ThrowAsync<UnauthorizedAccessException>("a Player cannot level another Player's hero");
            (await _heroes.GetVisibleSnapshotsAsync(players, 4)).Should().HaveCount(1);
        }

        using var _ = pg.Session.RunAsUser(1);
        var practice = await PracticeHeroAsync(userId: 1);
        var service = Service();
        await ((Func<Task>)(() => service.NextAsync(practice, 2, Ct))).Should().ThrowAsync<UnauthorizedAccessException>();
        await ((Func<Task>)(() => service.CommitStepAsync(practice, 2, 1, Fighter(), Ct)))
            .Should().ThrowAsync<UnauthorizedAccessException>();
        (await _heroes.GetSnapshotsAsync(1, practice)).Should().ContainSingle();
    }

    [Fact]
    public async Task Commit_SavesOneSnapshotPerLevel()
    {
        using var _ = pg.Session.RunAsUser(1);
        var id = await PracticeHeroAsync();
        var service = Service();

        var plan2 = await service.NextAsync(id, 1, Ct);
        plan2!.Level.Should().Be(2);
        var two = await service.CommitStepAsync(id, 1, 1, Fighter(), Ct);
        two.Sheet.Level.Should().Be(2);

        var plan3 = await service.NextAsync(id, 1, Ct);
        plan3!.Level.Should().Be(3);
        await service.CommitStepAsync(id, 1, 2,
            new LevelStep { Class = "Fighter", Choices = plan3.Choices.ToDictionary(c => c.Key, _ => "Champion") }, Ct);

        var snaps = await _heroes.GetSnapshotsAsync(1, id);
        snaps.Select(s => s.SessionLabel).Should().BeEquivalentTo(
            "Level 1 (Fighter 1)", "Level 2 (Fighter 2)", "Level 3 (Fighter 3)");
        (await LatestAsync(id)).LevelHistory.Should().HaveCount(3);
    }

    [Fact]
    public async Task A_level_up_keeps_a_secret_item_secret()
    {
        using var _ = pg.Session.RunAsUser(1);
        var sheet = CampaignFighter(1);
        sheet.Equipment = [new EquipmentLine("Rope"), new EquipmentLine("Ring of Mind Shielding", Secret: true)];
        var id = await CampaignHeroAsync(sheet);

        await Service().CommitStepAsync(id, 1, 1, Fighter(), Ct);

        (await LatestAsync(id)).Equipment.Should().Equal(
            new EquipmentLine("Rope"), new EquipmentLine("Ring of Mind Shielding", Secret: true));
    }

    [Fact]
    public async Task No_level_is_worked_out_from_a_sheet_read_without_its_secrets()
    {
        var (_, hero) = await PartyHeroAsync(heroUser: 3);
        using (pg.Session.RunAsUser(3))
        {
            var sheet = CampaignFighter(5);
            sheet.Equipment = [new EquipmentLine("Ring of Mind Shielding", Secret: true)];
            await _heroes.SaveSnapshotAsync(3, hero, 2, "Ring", sheet);
        }

        using var _ = pg.Session.RunAsUser(4);
        var plan = () => Service().NextAsync(hero, 4, Ct);

        await plan.Should().ThrowAsync<UnauthorizedAccessException>();
    }

    // The new level is worked out from the sheet read at the start: saved over a newer one, it would drop that edit.
    [Fact]
    public async Task A_level_worked_out_while_someone_edited_the_hero_is_refused_and_the_edit_stays()
    {
        using var _ = pg.Session.RunAsUser(1);
        var id = await CampaignHeroAsync(CampaignFighter(1));
        var edited = false;
        var classes = Substitute.For<IClassDataSource>();
        classes.GetClassAsync(default!, default, Ct).ReturnsForAnyArgs(async call =>
        {
            if (!edited)
            {
                edited = true;
                await EditByHandAsync(id, s => s.Equipment = ["Rope"]);
            }
            return await _data.GetClassAsync(call.Arg<string>(), call.Arg<DndVersion>(), Ct);
        });
        var service = new HeroLevelUpService(new LevelUpEngine(_data, new LevelUpPlanner()), classes, _heroes);

        var commit = () => service.CommitStepAsync(id, 1, 1, Fighter(), Ct);

        await commit.Should().ThrowAsync<HeroChangedException>();
        (await LatestAsync(id)).Level.Should().Be(1);
        await commit();
        var sheet = await LatestAsync(id);
        sheet.Level.Should().Be(2);
        sheet.Equipment.Should().Equal("Rope");
    }

    [Fact]
    public async Task Commit_that_the_engine_cannot_make_is_refused_and_nothing_saved()
    {
        using var _ = pg.Session.RunAsUser(1);
        var practice = await PracticeHeroAsync();
        var id = await CampaignHeroAsync(CampaignFighter(3));

        // Level 4 is an ASI level; "Made Up Feat" is not on the list the data source offers.
        var made = () => Service().CommitStepAsync(id, 1, 3, Fighter(("asi", "feat:Made Up Feat|STR+1")), Ct);
        await made.Should().ThrowAsync<ArgumentException>().WithMessage("*Made Up Feat*");

        var unknown = () => Service().CommitStepAsync(id, 1, 3, new LevelStep { Class = "Artificer" }, Ct);
        (await unknown.Should().ThrowAsync<ArgumentException>()).Which.Message.Should().Contain("isn't in the books on file");

        _data.NoFeats = true;
        var empty = () => Service().CommitStepAsync(id, 1, 3, Fighter(("asi", "feat:Tough")), Ct);
        await empty.Should().ThrowAsync<ArgumentException>().WithMessage("*Feat data isn't loaded yet*");
        (await _heroes.GetSnapshotsAsync(1, id)).Should().HaveCount(2);

        _data.Down = true;
        var down = () => Service().CommitStepAsync(practice, 1, 1, Fighter(), Ct);
        await down.Should().ThrowAsync<InvalidOperationException>();
        (await _heroes.GetSnapshotsAsync(1, practice)).Should().ContainSingle();
    }

    /// <summary>A Fighter 1 / Wizard 1 hero while the Wizard is not on file (book deleted or mid re-extraction).</summary>
    private async Task<long> HeroWithAClassNotOnFileAsync()
    {
        var id = await PracticeHeroAsync();
        var sheet = await LatestAsync(id);
        sheet.LevelHistory.Add(new LevelStep { Level = 2, Class = "Wizard", ClassLevel = 1 });
        sheet.Classes.Add(new ClassLevel { Class = "Wizard", Level = 1 });
        sheet.MaxHitPoints = 17;
        await _heroes.SaveSnapshotAsync(1, id, 2, "Level 2 (Wizard 1)", sheet);
        return id;
    }

    [Fact]
    public async Task AReplayWithAClassNotOnFile_IsRefused_AndNothingSaved()
    {
        using var _ = pg.Session.RunAsUser(1);
        var id = await HeroWithAClassNotOnFileAsync();
        var sheet = await LatestAsync(id);
        var before = (await _heroes.GetSnapshotsAsync(1, id)).Count;

        var acts = new Func<Task>[]
        {
            () => Service().CommitStepAsync(id, 1, 2, Fighter(), Ct),
            () => Service().SetHpRollAsync(id, 1, 2, true, 2, Ct),
            () => Service().RecomputeAsync(sheet, DndVersion.Edition2014, Ct),
        };

        foreach (var act in acts)
            (await act.Should().ThrowAsync<ArgumentException>()).Which.Message.Should().Contain("Wizard isn't in the books on file");
        (await _heroes.GetSnapshotsAsync(1, id)).Should().HaveCount(before);
    }

    [Fact]
    public async Task CampaignHero_FirstUse_CreatesBaselineFromCurrentSheet()
    {
        using var _ = pg.Session.RunAsUser(1);
        var id = await CampaignHeroAsync(CampaignFighter(5));
        var service = Service();

        var plan = await service.NextAsync(id, 1, Ct);
        plan!.Level.Should().Be(6);
        plan.Choices.Should().Contain(c => c.Key == "asi");
        var result = await service.CommitStepAsync(id, 1, 5, Fighter(("asi", "STR+2")), Ct);

        var saved = await LatestAsync(id);
        saved.Level.Should().Be(6);
        saved.Strength.Should().Be(17);
        saved.MaxHitPoints.Should().Be(44 + 8);
        saved.Baseline.Should().NotBeNull();
        saved.Baseline!.Level.Should().Be(5);
        saved.Baseline.MaxHitPoints.Should().Be(44);
        saved.LevelHistory.Should().ContainSingle();
        result.Sheet.Level.Should().Be(6);
        (await _heroes.GetSnapshotsAsync(1, id)).Select(s => s.SessionLabel).Should().Contain("Level 6 (Fighter 6)");

        // A second tab that still plans from level 5 is refused and saves nothing.
        var secondTab = () => service.CommitStepAsync(id, 1, 5, Fighter(("asi", "STR+2")), Ct);
        (await secondTab.Should().ThrowAsync<ArgumentException>()).Which.Message.Should().Contain("now level 6, not 5");
        (await LatestAsync(id)).Level.Should().Be(6);
        (await _heroes.GetSnapshotsAsync(1, id)).Should().HaveCount(3); // created, imported, level 6
    }

    [Fact]
    public async Task CampaignHero_hand_edits_survive_the_next_levels()
    {
        using var _ = pg.Session.RunAsUser(1);
        var id = await CampaignHeroAsync(CampaignFighter(5));
        var service = Service();
        // The Bastion "Give to hero" path appends the item to the latest sheet and saves a new snapshot.
        await EditByHandAsync(id, s => s.Equipment = [.. s.Equipment, "Plate Armor +1"]);
        await service.CommitStepAsync(id, 1, 5, Fighter(("asi", "STR+2")), Ct); // level 6: STR 17
        await EditByHandAsync(id, s =>
        {
            s.Strength = 12; // the player lowers STR by hand on the Sheet tab
            // +1 DC and +1 attack from an item, and one extra first level slot.
            s.SpellSaveDC += 1;
            s.SpellAttackBonus += 1;
            s.SpellSlots[0] += 1;
            s.Features.Add(new CharacterFeature { Name = "Lucky Charm", Description = "Gift from the DM" });
            s.SpellsKnown.Add("Shield");
            s.Languages.Add("Thieves' Cant");
        });

        await service.CommitStepAsync(id, 1, 6, Fighter(), Ct); // level 7 asks nothing

        var sheet = await LatestAsync(id);
        sheet.Strength.Should().Be(12);
        sheet.Equipment.Should().Contain("Plate Armor +1");
        sheet.SpellSaveDC.Should().Be(1);
        sheet.SpellAttackBonus.Should().Be(1);
        sheet.SpellSlots[0].Should().Be(1);
        sheet.SpellSaveDcAdjustment.Should().Be(1);

        // A second edit stacks on the stored adjustment instead of replacing it.
        await EditByHandAsync(id, s => s.SpellSaveDC += 2);
        await service.CommitStepAsync(id, 1, 7, Fighter(("asi", "STR+2")), Ct); // level 8: +2 on top of the hand value

        var saved = await LatestAsync(id);
        saved.Strength.Should().Be(14);
        saved.SpellSaveDC.Should().Be(3);
        saved.Features.Count(f => f.Name == "Lucky Charm").Should().Be(1);
        saved.Features.Should().Contain(f => f.Name == "Lucky Charm" && f.Description == "Gift from the DM");
        saved.SpellsKnown.Should().Contain("Shield");
        saved.Languages.Should().Contain("Thieves' Cant");
    }

    [Fact]
    public async Task Typed_armor_class_speed_and_initiative_are_added_again_after_a_level()
    {
        using var _ = pg.Session.RunAsUser(1);
        var id = await PracticeHeroAsync();
        var service = Service();
        var before = await LatestAsync(id);
        await EditByHandAsync(id, s => { s.ArmorClass += 1; s.Speed += 5; s.Initiative += 2; });

        await service.CommitStepAsync(id, 1, 1, Fighter(), Ct); // level 2
        await service.CommitStepAsync(id, 1, 2, new LevelStep { Class = "Fighter", Choices = new() { ["subclass"] = "Champion" } }, Ct);

        var saved = await LatestAsync(id);
        (saved.ArmorClass, saved.Speed, saved.Initiative)
            .Should().Be((before.ArmorClass + 1, before.Speed + 5, before.Initiative + 2), "the difference is added once, not once a level");
        (saved.ArmorClassAdjustment, saved.SpeedAdjustment, saved.InitiativeAdjustment).Should().Be((1, 5, 2));
    }

    [Fact]
    public async Task A_save_from_before_the_numbers_were_recorded_gets_no_hand_edit()
    {
        using var _ = pg.Session.RunAsUser(1);
        var id = await PracticeHeroAsync();
        var before = await LatestAsync(id);
        await EditByHandAsync(id, s =>
        {
            (s.Derived!.ArmorClass, s.Derived.Speed, s.Derived.Initiative) = (null, null, null);
            (s.ArmorClass, s.Speed, s.Initiative) = (3, 3, 9); // whatever an older app stored
        });

        await Service().CommitStepAsync(id, 1, 1, Fighter(), Ct);

        var saved = await LatestAsync(id);
        (saved.ArmorClass, saved.Speed, saved.Initiative).Should().Be((before.ArmorClass, before.Speed, before.Initiative));
        (saved.ArmorClassAdjustment, saved.SpeedAdjustment, saved.InitiativeAdjustment).Should().Be((0, 0, 0));
    }

    [Fact]
    public async Task ClassRows_OfAHeroWithALevelHistory_AreLockedToTheSavedOnes()
    {
        using var _ = pg.Session.RunAsUser(1);
        var id = await PracticeHeroAsync();
        var stored = await LatestAsync(id);
        var edited = JsonSerializer.Deserialize<CharacterSheet>(JsonSerializer.Serialize(stored))!;
        edited.Classes[0].Class = "Wizard";
        edited.Classes[0].Level = 9;
        edited.Classes[0].Subclass = "Evocation";
        edited.Classes.Add(new ClassLevel { Class = "Cleric", Level = 1 });

        HandEditSync.LockClasses(edited, stored);

        edited.Classes.Should().ContainSingle().Which.Should().BeEquivalentTo(new ClassLevel { Class = "Fighter", Level = 1, Subclass = "" });

        // A hero with no history keeps its typed rows.
        var imported = new CharacterSheet();
        imported.SetSingleClass("Fighter", "", 3);
        var typed = new CharacterSheet();
        typed.SetSingleClass("Wizard", "", 4);
        HandEditSync.LockClasses(typed, imported);
        typed.Classes.Single().Class.Should().Be("Wizard");
    }

    [Fact]
    public async Task PracticeHero_hand_edits_survive_and_a_removed_feature_stays_removed_until_added_back()
    {
        using var _ = pg.Session.RunAsUser(1);
        var id = await PracticeHeroAsync();
        var service = Service();
        await service.CommitStepAsync(id, 1, 1, Fighter(), Ct); // level 2
        var before = await LatestAsync(id);
        before.Features.Should().Contain(f => f.Name == "Defense"); // the fighting style the engine granted
        await EditByHandAsync(id, s =>
        {
            s.Features.RemoveAll(f => f.Name == "Defense");
            s.Features.Add(new CharacterFeature { Name = "Lucky Charm", Description = "Gift" });
            s.SkillProficiencies.Add("Arcana");
            s.Wisdom = 16;
            s.MaxHitPoints += 5;
        });

        await service.CommitStepAsync(id, 1, 2,
            new LevelStep { Class = "Fighter", Choices = new() { ["subclass"] = "Champion" } }, Ct); // level 3

        var saved = await LatestAsync(id);
        saved.Wisdom.Should().Be(16);
        saved.MaxHitPoints.Should().Be(before.MaxHitPoints + 5 + 8);
        saved.Strength.Should().Be(before.Strength);
        saved.Features.Should().NotContain(f => f.Name == "Defense");
        saved.Features.Should().Contain(f => f.Name == "Lucky Charm");
        saved.SkillProficiencies.Should().Contain("Arcana").And.Contain("Acrobatics");

        // Adding a removed item back by hand clears the removal.
        await EditByHandAsync(id, s => s.Features.Add(new CharacterFeature { Name = "Defense", Description = "back" }));
        await service.CommitStepAsync(id, 1, 3, Fighter(("asi", "STR+2")), Ct); // level 4

        (await LatestAsync(id)).Features.Count(f => f.Name == "Defense").Should().Be(1);
    }

    /// <summary>A save written before a data change: the engine's output then lacked "Second Wind", so both the sheet and
    /// its record of that output lack it, while a fresh replay grants it.</summary>
    private async Task OldEngineOutputLackedAsync(long id, string feature, bool keepRecord)
    {
        await EditByHandAsync(id, s =>
        {
            s.Features.RemoveAll(f => f.Name == feature);
            if (keepRecord) s.Derived!.Features.RemoveAll(n => n == feature);
            else s.Derived = null; // a hero saved before the app kept that record
        });
    }

    [Fact]
    public async Task DataChange_FeatureTheReplayNowGrants_IsNotRecordedAsRemoved_AndAppearsNextLevel()
    {
        using var _ = pg.Session.RunAsUser(1);
        var service = Service();
        foreach (var keepRecord in new[] { true, false })
        {
            var id = await PracticeHeroAsync();
            await service.CommitStepAsync(id, 1, 1, Fighter(), Ct); // level 2
            (await LatestAsync(id)).Features.Should().Contain(f => f.Name == "Second Wind");
            await OldEngineOutputLackedAsync(id, "Second Wind", keepRecord);

            await service.CommitStepAsync(id, 1, 2, new LevelStep { Class = "Fighter", Choices = new() { ["subclass"] = "Champion" } }, Ct);

            var saved = await LatestAsync(id);
            saved.Features.Should().Contain(f => f.Name == "Second Wind", $"record kept: {keepRecord}");
            saved.HandEdits.Should().BeNull();
            saved.Derived.Should().NotBeNull();
        }
    }

    [Fact]
    public async Task Commit_Feat_ability_increases_are_applied_and_a_wrong_pick_is_refused()
    {
        using var _ = pg.Session.RunAsUser(1);
        var service = Service();
        async Task Refused(long hero, string asi, string message) =>
            await ((Func<Task>)(() => service.CommitStepAsync(hero, 1, 3, Fighter(("asi", asi)), Ct)))
                .Should().ThrowAsync<ArgumentException>(asi).WithMessage(message);
        async Task<CharacterSheet> Take(long hero, string asi)
        {
            await service.CommitStepAsync(hero, 1, 3, Fighter(("asi", asi)), Ct);
            return await LatestAsync(hero);
        }

        // A fixed increase is applied automatically.
        var fix = await Take(await CampaignHeroAsync(CampaignFighter(3)), "feat:Great Weapon Master");
        fix.Features.Select(f => f.Name).Should().Contain("Great Weapon Master");
        fix.Strength.Should().Be(16);

        // A choice needs a listed pick.
        var sentinel = await CampaignHeroAsync(CampaignFighter(3));
        await Refused(sentinel, "feat:Sentinel", "*1 different ability pick*");
        await Refused(sentinel, "feat:Sentinel|CON+1", "*1 different ability pick*");
        (await _heroes.GetSnapshotsAsync(1, sentinel)).Should().HaveCount(2);
        var picked = await Take(sentinel, "feat:Sentinel|DEX+1");
        picked.Dexterity.Should().Be(11);
        picked.Strength.Should().Be(15);

        var amount = await CampaignHeroAsync(CampaignFighter(3));
        await Refused(amount, "feat:Amount Two|WIS+1", "*+2 each*");
        (await Take(amount, "feat:Amount Two|WIS+2")).Wisdom.Should().Be(12);

        var count = await CampaignHeroAsync(CampaignFighter(3));
        foreach (var bad in new[] { "feat:Count Two|STR+1", "feat:Count Two|STR+1,STR+1", "feat:Count Two|STR+1,CHA+1", "feat:Count Two|STR+1,DEX+1,CON+1" })
            await Refused(count, bad, "*2 different ability pick*");
        var two = await Take(count, "feat:Count Two|STR+1,DEX+1");
        (two.Strength, two.Dexterity, two.Charisma).Should().Be((16, 11, 12));

        var either = await CampaignHeroAsync(CampaignFighter(3));
        await Refused(either, "feat:Either Or", "*needs a choice of ability increase*");
        await Refused(either, "feat:Either Or|#2:STR+1", "*different ability pick*");
        await Refused(either, "feat:Either Or|#3:STR+1", "*");
        var second = await Take(either, "feat:Either Or|#2:WIS+1");
        second.Wisdom.Should().Be(11);
        second.Strength.Should().Be(15);

        // The first alternative is fixed, so it needs no pick.
        (await Take(await CampaignHeroAsync(CampaignFighter(3)), "feat:Either Or|#1:")).Strength.Should().Be(16);
    }

    [Fact]
    public async Task Current_hit_points_rise_with_the_level()
    {
        using var _ = pg.Session.RunAsUser(1);
        var full = await PracticeHeroAsync();
        var before = await LatestAsync(full);
        await pg.SetHeroHpAsync(full, before.MaxHitPoints);
        await Service().CommitStepAsync(full, 1, 1, Fighter(), Ct);
        var saved = await LatestAsync(full);
        saved.MaxHitPoints.Should().BeGreaterThan(before.MaxHitPoints);
        saved.CurrentHitPoints.Should().Be(saved.MaxHitPoints);
        (await pg.HeroStateAsync(full)).CurrentHp.Should().Be(saved.MaxHitPoints);

        // A hurt hero is as hurt as before.
        var id = await PracticeHeroAsync();
        await pg.SetHeroHpAsync(id, (await LatestAsync(id)).MaxHitPoints - 3);
        await Service().CommitStepAsync(id, 1, 1, Fighter(), Ct);
        var hurt = await LatestAsync(id);
        hurt.CurrentHitPoints.Should().Be(hurt.MaxHitPoints - 3);
        (await pg.HeroStateAsync(id)).CurrentHp.Should().Be(hurt.MaxHitPoints - 3);

        var sheet = CampaignFighter(3);
        sheet.CurrentHitPoints = sheet.MaxHitPoints;
        var campaign = await CampaignHeroAsync(sheet);
        await Service().CommitStepAsync(campaign, 1, 3, Fighter(("asi", "STR+2")), Ct);
        var after = await LatestAsync(campaign);
        after.MaxHitPoints.Should().BeGreaterThan(44);
        after.CurrentHitPoints.Should().Be(after.MaxHitPoints);
        (await pg.HeroStateAsync(campaign)).CurrentHp.Should().Be(after.MaxHitPoints);
    }

    [Fact]
    public async Task Commit_Feat_AlreadyTakenAndNotRepeatable_IsRefused_RepeatableIsAllowed()
    {
        using var _ = pg.Session.RunAsUser(1);
        var id = await CampaignHeroAsync(CampaignFighter(3));
        var service = Service();
        await service.CommitStepAsync(id, 1, 3, Fighter(("asi", "feat:Tough")), Ct); // level 4
        await service.CommitStepAsync(id, 1, 4, Fighter(), Ct); // level 5

        var plan = await service.NextAsync(id, 1, Ct); // level 6 asks for an asi again
        plan!.Choices.Single(c => c.Key == "asi").Taken.Should().BeEquivalentTo(["Tough"]);

        var again = () => service.CommitStepAsync(id, 1, 5, Fighter(("asi", "feat:Tough")), Ct);
        (await again.Should().ThrowAsync<ArgumentException>()).Which.Message.Should().Contain("already on the hero");
        (await LatestAsync(id)).Level.Should().Be(5);

        await service.CommitStepAsync(id, 1, 5, Fighter(("asi", "feat:Elemental Adept")), Ct);
        await service.CommitStepAsync(id, 1, 6, Fighter(), Ct); // level 7
        await service.CommitStepAsync(id, 1, 7, Fighter(("asi", "feat:Elemental Adept")), Ct); // repeatable: level 8 accepted
        (await LatestAsync(id)).Level.Should().Be(8);
    }
}