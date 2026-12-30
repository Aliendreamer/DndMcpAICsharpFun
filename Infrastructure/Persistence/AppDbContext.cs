using System.Text.Json;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Chat;
using DndMcpAICsharpFun.Features.Combat;
using DndMcpAICsharpFun.Features.Cosmere.Fights;
using DndMcpAICsharpFun.Features.Cosmere.Scenes;
using DndMcpAICsharpFun.Features.Encounters;
using DndMcpAICsharpFun.Features.Encounters.Treasure;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;

namespace DndMcpAICsharpFun.Infrastructure.Persistence;

/// <summary>
/// The single EF Core context for the application: ingestion records plus the
/// user-facing companion data (users, campaigns, heroes, snapshots, chat).
/// </summary>
public sealed class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<IngestionRecord> IngestionRecords => Set<IngestionRecord>();
    public DbSet<User> Users => Set<User>();
    public DbSet<Campaign> Campaigns => Set<Campaign>();
    /// <summary>D&amp;D's heroes: a filter hides every other game's, so a read that forgets the game can't mix them.</summary>
    public DbSet<Hero> Heroes => Set<Hero>();

    /// <summary>For what is the same in every game: counting, attendance, requests, deleting an account.</summary>
    public IQueryable<Hero> HeroesOfAnyGame => Heroes.IgnoreQueryFilters();

    public IQueryable<Hero> CosmereHeroes => HeroesOfAnyGame.Where(h => h.Game == GameSystem.Cosmere);
    public DbSet<CosmereHeroVersion> CosmereSheets => Set<CosmereHeroVersion>();
    public DbSet<CosmereHeroState> CosmereHeroStates => Set<CosmereHeroState>();
    public DbSet<CosmereEncounter> CosmereEncounters => Set<CosmereEncounter>();
    public DbSet<CosmereFight> CosmereFights => Set<CosmereFight>();
    public DbSet<CosmereScene> CosmereScenes => Set<CosmereScene>();
    public DbSet<HeroSnapshot> HeroSnapshots => Set<HeroSnapshot>();
    public DbSet<ChatTurn> ChatTurns => Set<ChatTurn>();
    public DbSet<ChatNotes> ChatNotes => Set<ChatNotes>();
    public DbSet<Note> Notes => Set<Note>();
    public DbSet<CampaignMember> CampaignMembers => Set<CampaignMember>();
    public DbSet<StructuredTable> StructuredTables => Set<StructuredTable>();
    public DbSet<StructuredTableRow> StructuredTableRows => Set<StructuredTableRow>();
    public DbSet<ChoiceSetRow> ChoiceSetRows => Set<ChoiceSetRow>();
    public DbSet<FeatureUseRow> FeatureUses => Set<FeatureUseRow>();
    public DbSet<ItemWeightRow> ItemWeights => Set<ItemWeightRow>();
    public DbSet<ItemChargeRow> ItemCharges => Set<ItemChargeRow>();
    public DbSet<BastionBonusRow> BastionBonuses => Set<BastionBonusRow>();
    public DbSet<StartingEquipmentRow> StartingEquipment => Set<StartingEquipmentRow>();
    public DbSet<MagicItemGuideRow> MagicItemGuide => Set<MagicItemGuideRow>();
    public DbSet<TreasureTableDbRow> TreasureTables => Set<TreasureTableDbRow>();
    public DbSet<Bm25TermStat> Bm25TermStats => Set<Bm25TermStat>();
    public DbSet<Bm25CorpusStat> Bm25CorpusStats => Set<Bm25CorpusStat>();
    public DbSet<Bm25BookStat> Bm25BookStats => Set<Bm25BookStat>();
    public DbSet<CampaignLogEntry> CampaignLogEntries => Set<CampaignLogEntry>();
    public DbSet<Combat> Combats => Set<Combat>();
    public DbSet<Combatant> Combatants => Set<Combatant>();
    public DbSet<McpApiKey> McpApiKeys => Set<McpApiKey>();
    public DbSet<BookReadingPosition> BookReadingPositions => Set<BookReadingPosition>();
    public DbSet<PopularBuild> PopularBuilds => Set<PopularBuild>();
    public DbSet<SeededBuildSlug> SeededBuildSlugs => Set<SeededBuildSlug>();
    public DbSet<Bastion> Bastions => Set<Bastion>();
    public DbSet<BastionHero> BastionHeroes => Set<BastionHero>();
    public DbSet<HeroAuraState> HeroAuraStates => Set<HeroAuraState>();
    public DbSet<HeroSpellLoadout> HeroSpellLoadouts => Set<HeroSpellLoadout>();
    public DbSet<HeroState> HeroStates => Set<HeroState>();
    public DbSet<HeroRequest> HeroRequests => Set<HeroRequest>();
    public DbSet<SavedEncounter> SavedEncounters => Set<SavedEncounter>();
    public DbSet<CampaignEncounter> CampaignEncounters => Set<CampaignEncounter>();
    public DbSet<CampaignHistoryEntry> CampaignHistoryEntries => Set<CampaignHistoryEntry>();
    public DbSet<CampaignSession> CampaignSessions => Set<CampaignSession>();
    public DbSet<CampaignSessionEncounter> CampaignSessionEncounters => Set<CampaignSessionEncounter>();
    public DbSet<CampaignSessionPlayer> CampaignSessionPlayers => Set<CampaignSessionPlayer>();
    public DbSet<CampaignSessionHero> CampaignSessionHeroes => Set<CampaignSessionHero>();
    public DbSet<CampaignStoryPaste> CampaignStoryPastes => Set<CampaignStoryPaste>();
    public DbSet<CampaignStash> CampaignStashes => Set<CampaignStash>();
    public DbSet<CampaignStashItem> CampaignStashItems => Set<CampaignStashItem>();
    public DbSet<LibraryMap> LibraryMaps => Set<LibraryMap>();
    public DbSet<CampaignMap> CampaignMaps => Set<CampaignMap>();
    public DbSet<BastionTurn> BastionTurns => Set<BastionTurn>();
    public DbSet<ViewAsSession> ViewAsSessions => Set<ViewAsSession>();
    public DbSet<DndMcpAICsharpFun.Features.Eval.EvalRun> EvalRuns => Set<DndMcpAICsharpFun.Features.Eval.EvalRun>();
    public DbSet<DndMcpAICsharpFun.Features.Eval.EvalCaseResult> EvalCaseResults => Set<DndMcpAICsharpFun.Features.Eval.EvalCaseResult>();

    private static Microsoft.EntityFrameworkCore.Storage.ValueConversion.ValueConverter<List<T>, string> JsonList<T>() =>
        new(v => JsonSerializer.Serialize(v, (JsonSerializerOptions?)null),
            v => JsonSerializer.Deserialize<List<T>>(v, (JsonSerializerOptions?)null) ?? new List<T>());

    private static ValueComparer<List<T>> ListComparer<T>() =>
        new((a, b) => a != null && b != null && a.SequenceEqual(b),
            v => v.Aggregate(0, (acc, s) => HashCode.Combine(acc, s)),
            v => v.ToList());

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<IngestionRecord>(e =>
        {
            e.HasIndex(r => r.FileHash);
            e.HasIndex(r => r.Status);
            e.Property(r => r.Status).HasConversion<string>();
            e.Property(r => r.BookType).HasConversion<string>();
            e.Property(r => r.GameSystem).HasConversion<string>().HasMaxLength(16).HasDefaultValue(GameSystem.Dnd);
            e.Property(r => r.World).HasConversion<string>().HasMaxLength(16);
            e.Property(r => r.FilePath).IsRequired().HasMaxLength(1024);
            e.Property(r => r.FileName).IsRequired().HasMaxLength(512);
            e.Property(r => r.FileHash).HasMaxLength(64);
            e.Property(r => r.Version).IsRequired().HasMaxLength(20);
            e.Property(r => r.DisplayName).IsRequired().HasMaxLength(200);
            e.Property(r => r.FivetoolsSourceKey).HasMaxLength(20);
            e.Property(r => r.LastAction).HasConversion<string>().HasMaxLength(32);
            e.Property(r => r.WaitingAction).HasConversion<string>().HasMaxLength(32);
        });

        modelBuilder.Entity<User>(e =>
        {
            // Username is a display name only: not unique, so a Keycloak account can never collide with (or
            // take over) a local row such as `eval`. Identity is the KeycloakSubject (nulls distinct).
            e.HasIndex(u => u.Username);
            e.HasIndex(u => u.KeycloakSubject).IsUnique();
            e.Property(u => u.Username).IsRequired();
            e.Property(u => u.KeycloakSubject).HasMaxLength(64);
            e.Property(u => u.Email).HasMaxLength(320);
            e.Property(u => u.Status).HasConversion<string>().HasMaxLength(16).HasDefaultValue(UserStatus.Active);
            e.Property(u => u.CreatedAt).HasDefaultValueSql("now()");
            e.HasIndex(u => new { u.Status, u.PurgeAfter });
        });

        modelBuilder.Entity<McpApiKey>(e =>
        {
            e.HasIndex(k => k.KeyHash).IsUnique();
            e.HasIndex(k => k.UserId);
            e.Property(k => k.Name).IsRequired().HasMaxLength(100);
            e.Property(k => k.KeyHash).IsRequired().HasMaxLength(64);
            e.Property(k => k.Prefix).IsRequired().HasMaxLength(16);
            e.HasOne<User>().WithMany().HasForeignKey(k => k.UserId).OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<ViewAsSession>(e =>
        {
            e.HasIndex(v => new { v.TargetUserId, v.StartedAt });
            e.HasIndex(v => v.StartedAt);
            e.Property(v => v.EndReason).HasConversion<string>().HasMaxLength(16);
            e.HasOne<User>().WithMany().HasForeignKey(v => v.AdminUserId).OnDelete(DeleteBehavior.Cascade);
            e.HasOne<User>().WithMany().HasForeignKey(v => v.TargetUserId).OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<BookReadingPosition>(e =>
        {
            e.HasIndex(p => new { p.UserId, p.BookKey }).IsUnique();
            // A Cosmere book's key is the slug of its title, so it is as long as a title may be.
            e.Property(p => p.BookKey).IsRequired().HasMaxLength(200);
            e.HasOne<User>().WithMany().HasForeignKey(p => p.UserId).OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<Campaign>(e =>
        {
            // FK-shaped column with no navigation property (plain record), so EF never auto-detects it
            // as a relationship/shadow-FK — the index must be declared explicitly (audit P3).
            e.HasIndex(c => c.UserId);

            e.Property(c => c.Day).HasDefaultValue(1);
            e.ToTable(t => t.HasCheckConstraint("CK_Campaigns_Day", "\"Day\" >= 1"));

            // A campaign has the rules of its own game and none of another's.
            e.Ignore(c => c.Rules);
            e.Ignore(c => c.DndEdition);
            e.Property(c => c.Game).HasConversion<string>().HasMaxLength(16).HasDefaultValue(GameSystem.Dnd);
            e.Property(c => c.World).HasConversion<string>().HasMaxLength(16);
            e.Property(c => c.CosmereBookSlugs).HasColumnType("text[]").HasDefaultValueSql("'{}'");
            e.ToTable(t => t.HasCheckConstraint("CK_Campaigns_Game", """
                ("Game" = 'Dnd' AND "Edition" IS NOT NULL AND "World" IS NULL AND "Era" IS NULL AND cardinality("CosmereBookSlugs") = 0)
                OR ("Game" = 'Cosmere' AND "Edition" IS NULL AND "World" IS NOT NULL AND "World" <> 'Several'
                    AND NOT "UsesBastions" AND NOT "UsesEncumbrance")
                """));

            // AllowedBookKeys is a small value-set owned entirely by its campaign — never queried
            // across campaigns, never joined — so it persists as a JSON string column (the
            // HeroSnapshot.CharacterSheet precedent) rather than a join table. A join table would add
            // a cascade obligation: CampaignRepository.DeleteAsync cascades children BY HAND, and a
            // new child table not added there orphans rows on campaign delete.
            e.Property(c => c.AllowedBookKeys)
                .HasConversion(
                    v => JsonSerializer.Serialize(v, (JsonSerializerOptions?)null),
                    v => DeserializeBookKeys(v))
                .Metadata.SetValueComparer(new ValueComparer<IReadOnlyList<string>>(
                    (a, b) => a!.SequenceEqual(b!),
                    v => v.Aggregate(0, (acc, s) => HashCode.Combine(acc, s.GetHashCode(StringComparison.Ordinal))),
                    v => v.ToList()));
        });

        modelBuilder.Entity<SeededBuildSlug>(e =>
        {
            e.HasKey(s => s.Slug);
            e.Property(s => s.Slug).HasMaxLength(60);
        });

        modelBuilder.Entity<PopularBuild>(e =>
        {
            e.HasIndex(b => b.Slug).IsUnique();
            e.Property(b => b.Slug).IsRequired().HasMaxLength(60);
            e.Property(b => b.Name).IsRequired();
            e.Property(b => b.Edition).IsRequired().HasMaxLength(4);
            e.Property(b => b.Classes).HasColumnType("text[]");
            e.Property(b => b.Tags).HasColumnType("text[]");
            e.Property(b => b.AbilityOrder).HasColumnType("text[]");

            // Progression is a small value list owned by its build, never queried across builds: a JSON
            // string column (the AllowedBookKeys precedent); malformed JSON reads as an empty list.
            e.Property(b => b.Progression)
                .HasConversion(
                    v => JsonSerializer.Serialize(v, (JsonSerializerOptions?)null),
                    v => DeserializeProgression(v))
                .Metadata.SetValueComparer(new ValueComparer<List<ProgressionStep>>(
                    (a, b) => a!.SequenceEqual(b!),
                    v => v.Aggregate(0, (acc, s) => HashCode.Combine(acc, s.GetHashCode())),
                    v => v.ToList()));
        });

        modelBuilder.Entity<Bastion>(e =>
        {
            e.HasIndex(b => b.UserId);
            e.HasIndex(b => b.CampaignId);
            e.Property(b => b.Name).IsRequired();
            e.Property(b => b.Version).IsRowVersion();
            e.Property(b => b.LastTurnDay).HasDefaultValue(1);
            e.HasOne<Campaign>().WithMany().HasForeignKey(b => b.CampaignId).OnDelete(DeleteBehavior.SetNull);
            JsonColumn(e.Property(b => b.FunTicks), () => new FocusTicks());
            JsonColumn(e.Property(b => b.Layout), () => new BastionLayout());
            JsonColumn(e.Property(b => b.Stores), () => []);
            JsonColumn(e.Property(b => b.History), () => []);
        });

        modelBuilder.Entity<BastionHero>(e =>
        {
            e.HasKey(l => new { l.BastionId, l.HeroId });
            e.HasIndex(l => l.HeroId);
            e.HasOne<Bastion>().WithMany().HasForeignKey(l => l.BastionId).OnDelete(DeleteBehavior.Cascade);
            e.HasOne<Hero>().WithMany().HasForeignKey(l => l.HeroId).OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<BastionTurn>(e =>
        {
            e.HasIndex(t => new { t.BastionId, t.Number }).IsUnique();
            e.HasOne<Bastion>().WithMany().HasForeignKey(t => t.BastionId).OnDelete(DeleteBehavior.Cascade);
            JsonColumn(e.Property(t => t.Record), () => new BastionTurnRecord());
        });

        modelBuilder.Entity<Hero>(e =>
        {
            e.Ignore(h => h.LatestSnapshot);
            e.Ignore(h => h.State);
            e.HasIndex(h => h.CampaignId);
            e.HasIndex(h => h.UserId);
            e.HasOne<PopularBuild>().WithMany().HasForeignKey(h => h.BuildId).OnDelete(DeleteBehavior.SetNull);
            e.HasIndex(h => h.BuildId);
            e.Property(h => h.Standing).HasConversion<string>().HasMaxLength(16).HasDefaultValue(HeroStanding.Active);
            e.HasIndex(h => new { h.CampaignId, h.UserId }, "UX_Heroes_OneActive").IsUnique()
                .HasFilter("\"Standing\" = 'Active' AND \"CampaignId\" IS NOT NULL");
            e.Property(h => h.Game).HasConversion<string>().HasMaxLength(16).HasDefaultValue(GameSystem.Dnd);
            e.Property(h => h.World).HasConversion<string>().HasMaxLength(16);
            e.HasQueryFilter(h => h.Game == GameSystem.Dnd);
            e.ToTable(t => t.HasCheckConstraint("CK_Heroes_Game", """
                ("Game" = 'Dnd' AND "World" IS NULL AND "Era" IS NULL)
                OR ("Game" = 'Cosmere' AND "World" IS NOT NULL AND "World" <> 'Several' AND "PracticeEdition" IS NULL AND "BuildId" IS NULL)
                """));
        });

        modelBuilder.Entity<CosmereHeroVersion>(e =>
        {
            e.ToTable("CosmereSheets");
            e.HasIndex(s => new { s.HeroId, s.Id });
            e.HasOne<Hero>().WithMany().HasForeignKey(s => s.HeroId).OnDelete(DeleteBehavior.Cascade);
            e.Property(s => s.Label).HasMaxLength(100);
            e.Property(s => s.Sheet).HasColumnType("jsonb")
                .HasConversion(v => JsonSerializer.Serialize(v, (JsonSerializerOptions?)null), v => DeserializeCosmereSheet(v));
        });

        modelBuilder.Entity<CosmereHeroState>(e =>
        {
            e.HasKey(s => s.HeroId);
            e.Property(s => s.HeroId).ValueGeneratedNever();
            e.Property(s => s.Money).HasPrecision(12, 2);
            e.Property(s => s.Play).HasColumnType("jsonb").HasDefaultValueSql("'{}'::jsonb")
                .HasConversion(v => JsonSerializer.Serialize(v, (JsonSerializerOptions?)null), v => DeserializeHeroPlay(v));
            e.HasOne<Hero>().WithOne().HasForeignKey<CosmereHeroState>(s => s.HeroId).OnDelete(DeleteBehavior.Cascade);
            e.ToTable(t => t.HasCheckConstraint("CK_CosmereHeroStates_NotNegative",
                "\"Health\" >= 0 AND \"Focus\" >= 0 AND \"Investiture\" >= 0 AND \"Money\" >= 0"));
        });

        modelBuilder.Entity<CosmereEncounter>(e =>
        {
            e.Property(x => x.Name).HasMaxLength(80);
            e.HasIndex(x => x.CampaignId);
            e.HasOne<Campaign>().WithMany().HasForeignKey(x => x.CampaignId).OnDelete(DeleteBehavior.Cascade);
            e.Property(x => x.Foes).HasColumnType("jsonb").HasConversion(JsonList<EncounterFoe>())
                .Metadata.SetValueComparer(ListComparer<EncounterFoe>());
        });

        modelBuilder.Entity<CosmereFight>(e =>
        {
            e.Property(x => x.Name).HasMaxLength(80);
            e.HasIndex(x => x.CampaignId).IsUnique().HasFilter("\"EndedAt\" IS NULL").HasDatabaseName("IX_CosmereFights_running");
            e.HasOne<Campaign>().WithMany().HasForeignKey(x => x.CampaignId).OnDelete(DeleteBehavior.Cascade);
            e.Property(x => x.State).HasColumnType("jsonb").HasConversion(
                v => JsonSerializer.Serialize(v, (JsonSerializerOptions?)null),
                v => JsonSerializer.Deserialize<FightState>(v, (JsonSerializerOptions?)null)!);
        });

        modelBuilder.Entity<CosmereScene>(e =>
        {
            e.Property(x => x.Name).HasMaxLength(80);
            e.HasIndex(x => x.CampaignId);
            e.HasOne<Campaign>().WithMany().HasForeignKey(x => x.CampaignId).OnDelete(DeleteBehavior.Cascade);
            e.Property(x => x.State).HasColumnType("jsonb").HasConversion(
                v => JsonSerializer.Serialize(v, (JsonSerializerOptions?)null),
                v => JsonSerializer.Deserialize<SceneState>(v, (JsonSerializerOptions?)null)!);
        });

        modelBuilder.Entity<HeroRequest>(e =>
        {
            e.HasKey(r => new { r.CampaignId, r.UserId });
            e.Property(r => r.State).HasConversion<string>().HasMaxLength(16);
            e.HasIndex(r => r.HeroId);
            e.HasOne<Hero>().WithMany().HasForeignKey(r => r.HeroId).OnDelete(DeleteBehavior.Cascade);
            e.HasOne<CampaignMember>().WithMany().HasForeignKey(r => new { r.CampaignId, r.UserId })
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<HeroAuraState>(e =>
        {
            e.HasKey(a => a.HeroId);
            e.HasIndex(a => a.CampaignId);
            e.HasOne<Hero>().WithMany().HasForeignKey(a => a.HeroId).OnDelete(DeleteBehavior.Cascade);
            e.HasOne<Campaign>().WithMany().HasForeignKey(a => a.CampaignId).OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<HeroSpellLoadout>(e =>
        {
            e.Property(l => l.Name).HasMaxLength(60);
            e.HasIndex(l => new { l.HeroId, l.Name }).IsUnique();
            e.HasIndex(l => l.HeroId).IsUnique().HasFilter("\"IsActive\"").HasDatabaseName("UX_HeroSpellLoadouts_OneActive");
            e.HasOne<Hero>().WithMany().HasForeignKey(l => l.HeroId).OnDelete(DeleteBehavior.Cascade);
            e.Property(l => l.Spells)
                .HasColumnType("jsonb")
                .HasConversion(
                    v => JsonSerializer.Serialize(v, (JsonSerializerOptions?)null),
                    v => JsonSerializer.Deserialize<List<string>>(v, (JsonSerializerOptions?)null) ?? new List<string>())
                .Metadata.SetValueComparer(new ValueComparer<List<string>>(
                    (a, b) => a != null && b != null && a.SequenceEqual(b),
                    v => v.Aggregate(0, (acc, s) => HashCode.Combine(acc, s)),
                    v => v.ToList()));
        });

        modelBuilder.Entity<HeroState>(e =>
        {
            e.HasKey(s => s.HeroId);
            e.HasOne<Hero>().WithOne().HasForeignKey<HeroState>(s => s.HeroId).OnDelete(DeleteBehavior.Cascade);
            JsonColumn(e.Property(s => s.SpentHitDice), () => new Dictionary<int, int>());
            JsonColumn(e.Property(s => s.UsedFeatures), () => new Dictionary<string, FeatureSpent>());
            JsonColumn(e.Property(s => s.OwnCounters), () => new List<OwnCounter>());
            JsonColumn(e.Property(s => s.ItemCharges), () => new List<ItemChargeState>());
            e.Property(s => s.ItemCharges).HasDefaultValueSql("'[]'::jsonb").ValueGeneratedNever();
            JsonColumn(e.Property(s => s.Boons), () => new List<Boon>());
            e.Property(s => s.Boons).HasDefaultValueSql("'[]'::jsonb").ValueGeneratedNever();
            // Columns "Coins_Copper" and so on: a FromSql read asks for these names whatever a column name says.
            e.ComplexProperty(s => s.Coins);
            // Null stays a database null: the converter is not asked for one.
            JsonColumn(e.Property(s => s.ShortRest!), () => (OpenShortRest)null!);
            // By name, so a name this version does not know is skipped instead of breaking the read.
            e.Property(s => s.Conditions)
                .HasColumnType("jsonb")
                .HasDefaultValueSql("'[]'::jsonb")
                .HasConversion(v => SerializeConditions(v), v => DeserializeConditions(v))
                .Metadata.SetValueComparer(ListComparer<Condition>());
            e.ToTable(t =>
            {
                t.HasCheckConstraint("CK_HeroStates_NotNegative",
                    "\"CurrentHp\" >= 0 AND \"TempHp\" >= 0 AND \"UsedPactSlots\" >= 0");
                t.HasCheckConstraint("CK_HeroStates_Exhaustion", "\"Exhaustion\" BETWEEN 0 AND 6");
                t.HasCheckConstraint("CK_HeroStates_Coins",
                    "\"Coins_Copper\" BETWEEN 0 AND 1000000 AND \"Coins_Silver\" BETWEEN 0 AND 1000000 " +
                    "AND \"Coins_Electrum\" BETWEEN 0 AND 1000000 AND \"Coins_Gold\" BETWEEN 0 AND 1000000 " +
                    "AND \"Coins_Platinum\" BETWEEN 0 AND 1000000");
                t.HasCheckConstraint("CK_HeroStates_UsedSlots",
                    "cardinality(\"UsedSlots\") = 9 AND array_position(\"UsedSlots\", NULL) IS NULL AND 0 <= ALL (\"UsedSlots\")");
            });
        });

        modelBuilder.Entity<SavedEncounter>(e =>
        {
            e.Property(x => x.Name).HasMaxLength(80);
            e.Property(x => x.Edition).HasConversion<string>().HasMaxLength(16);
            e.Property(x => x.Target).HasConversion<string>().HasMaxLength(16);
            e.Property(x => x.Rated).HasConversion<string>().HasMaxLength(16);
            e.Property(x => x.Environment).HasMaxLength(32);
            e.Property(x => x.Theme).HasMaxLength(200);
            e.HasIndex(x => new { x.UserId, x.Name }).IsUnique();
            e.Property(x => x.Monsters).HasColumnType("jsonb").HasConversion(JsonList<EncounterMonster>()).Metadata.SetValueComparer(ListComparer<EncounterMonster>());
            e.Property(x => x.PartyLevels).HasColumnType("jsonb").HasConversion(JsonList<int>()).Metadata.SetValueComparer(ListComparer<int>());
            e.Property(x => x.PartyHeroIds).HasColumnType("jsonb").HasConversion(JsonList<long>()).Metadata.SetValueComparer(ListComparer<long>());
            RewardColumn(e.Property(x => x.Reward));
        });

        modelBuilder.Entity<CampaignEncounter>(e =>
        {
            e.Property(x => x.Name).HasMaxLength(80);
            e.Property(x => x.Edition).HasConversion<string>().HasMaxLength(16);
            e.Property(x => x.Target).HasConversion<string>().HasMaxLength(16);
            e.Property(x => x.Rated).HasConversion<string>().HasMaxLength(16);
            e.Property(x => x.Environment).HasMaxLength(32);
            e.Property(x => x.Theme).HasMaxLength(200);
            e.HasIndex(x => x.CampaignId);
            e.HasIndex(x => x.SourceEncounterId);
            // The target of the session link's foreign key over campaign and encounter.
            e.HasIndex(x => new { x.CampaignId, x.Id }).IsUnique();
            e.HasOne<Campaign>().WithMany().HasForeignKey(x => x.CampaignId).OnDelete(DeleteBehavior.Cascade);
            e.HasOne<SavedEncounter>().WithMany().HasForeignKey(x => x.SourceEncounterId).OnDelete(DeleteBehavior.SetNull);
            e.Property(x => x.Monsters).HasColumnType("jsonb").HasConversion(JsonList<EncounterMonster>()).Metadata.SetValueComparer(ListComparer<EncounterMonster>());
            e.Property(x => x.PartyLevels).HasColumnType("jsonb").HasConversion(JsonList<int>()).Metadata.SetValueComparer(ListComparer<int>());
            RewardColumn(e.Property(x => x.Reward));
        });

        modelBuilder.Entity<HeroSnapshot>(e =>
        {
            e.HasIndex(s => s.HeroId);

            // CharacterSheet is stored as a JSON string column (matches the legacy CharacterJson column).
            e.Property(s => s.Sheet)
                .HasColumnName("CharacterJson")
                .HasConversion(
                    v => JsonSerializer.Serialize(v, (JsonSerializerOptions?)null),
                    v => DeserializeCharacterSheet(v));
        });

        modelBuilder.Entity<ChatTurn>(e =>
        {
            e.HasIndex(m => new { m.UserId, m.CampaignId, m.HeroId });
            e.HasIndex(m => m.CreatedAt);
            e.Property(m => m.GameSystem).HasConversion<string>().HasMaxLength(16).HasDefaultValue(GameSystem.Dnd);
            e.Property(m => m.TraceId).HasMaxLength(32);
            e.Property(m => m.Sources)
                .HasColumnType("jsonb")
                .HasConversion(
                    v => v == null ? null : JsonSerializer.Serialize(v, (JsonSerializerOptions?)null),
                    v => v == null ? null : JsonSerializer.Deserialize<List<ChatSource>>(v, (JsonSerializerOptions?)null))
                .Metadata.SetValueComparer(new ValueComparer<List<ChatSource>?>(
                    (a, b) => a == null ? b == null : b != null && a.SequenceEqual(b),
                    v => v == null ? 0 : v.Aggregate(0, (acc, s) => HashCode.Combine(acc, s)),
                    v => v == null ? null : v.ToList()));
            e.Property(m => m.Cards)
                .HasColumnType("jsonb")
                .HasConversion(
                    v => v == null ? null : JsonSerializer.Serialize(v, (JsonSerializerOptions?)null),
                    v => v == null ? null : JsonSerializer.Deserialize<List<string>>(v, (JsonSerializerOptions?)null))
                .Metadata.SetValueComparer(new ValueComparer<List<string>?>(
                    (a, b) => a == null ? b == null : b != null && a.SequenceEqual(b),
                    v => v == null ? 0 : v.Aggregate(0, (acc, s) => HashCode.Combine(acc, s)),
                    v => v == null ? null : v.ToList()));
        });

        modelBuilder.Entity<DndMcpAICsharpFun.Features.Eval.EvalRun>(e =>
        {
            e.Property(r => r.Set).HasConversion<string>().HasMaxLength(16);
            e.Property(r => r.Source).HasConversion<string>().HasMaxLength(16);
            e.Property(r => r.Status).HasConversion<string>().HasMaxLength(16);
            e.HasIndex(r => new { r.Set, r.StartedAt });
            e.HasIndex(r => r.ReportFileName).IsUnique();
            e.HasMany(r => r.Cases).WithOne().HasForeignKey(c => c.RunId).OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<DndMcpAICsharpFun.Features.Eval.EvalCaseResult>(e =>
        {
            e.HasIndex(c => c.RunId);
            e.Property(c => c.Detail).HasColumnType("jsonb");
            e.Property(c => c.TraceId).HasMaxLength(32);
            e.Property(c => c.Outcomes)
                .HasColumnType("jsonb")
                .HasConversion(
                    v => JsonSerializer.Serialize(v, (JsonSerializerOptions?)null),
                    v => JsonSerializer.Deserialize<List<string>>(v, (JsonSerializerOptions?)null) ?? new List<string>())
                .Metadata.SetValueComparer(new ValueComparer<List<string>>(
                    (a, b) => a != null && b != null && a.SequenceEqual(b),
                    v => v.Aggregate(0, (acc, s) => HashCode.Combine(acc, s)),
                    v => v.ToList()));
        });

        modelBuilder.Entity<ChatNotes>(e =>
        {
            e.Property(n => n.Notes).HasColumnType("text");
            e.Property(n => n.GameSystem).HasConversion<string>().HasMaxLength(16).HasDefaultValue(GameSystem.Dnd);
            e.HasIndex(n => new { n.UserId, n.GameSystem, n.CampaignId, n.HeroId }).IsUnique().AreNullsDistinct(false);
        });

        modelBuilder.Entity<Note>(e =>
        {
            e.HasIndex(n => n.CampaignId);
            e.HasIndex(n => new { n.CampaignId, n.SessionId });
        });

        // The foreign keys (CampaignId, SessionId) on history, notes, log and encounter links are written by hand in the
        // migration: EF cannot say "clear only SessionId" for a delete.
        modelBuilder.Entity<CampaignSession>(e =>
        {
            e.Property(x => x.Title).HasMaxLength(120);
            e.HasIndex(x => new { x.CampaignId, x.Id }).IsUnique();
            e.HasIndex(x => new { x.CampaignId, x.StartedAt, x.Id }).IsDescending(false, true, true);
            e.HasIndex(x => x.CampaignId).IsUnique().HasFilter("\"EndedAt\" IS NULL").HasDatabaseName("IX_CampaignSessions_Open");
            e.HasOne<Campaign>().WithMany().HasForeignKey(x => x.CampaignId).OnDelete(DeleteBehavior.Cascade);
            e.HasOne<User>().WithMany().HasForeignKey(x => x.CreatedByUserId).OnDelete(DeleteBehavior.SetNull);
            e.ToTable(t => t.HasCheckConstraint("CK_CampaignSessions_Title", "char_length(\"Title\") <= 120"));
        });

        modelBuilder.Entity<CampaignSessionEncounter>(e =>
        {
            e.HasKey(x => new { x.SessionId, x.CampaignEncounterId });
            e.HasIndex(x => new { x.CampaignId, x.SessionId });
            e.HasIndex(x => new { x.CampaignId, x.CampaignEncounterId });
        });

        // Their foreign keys (CampaignId, SessionId) are written by hand in the migration, as for the encounter links.
        modelBuilder.Entity<CampaignSessionPlayer>(e =>
        {
            e.HasKey(x => new { x.SessionId, x.UserId });
            e.Property(x => x.State).HasConversion<string>().HasMaxLength(16);
            e.HasIndex(x => new { x.CampaignId, x.SessionId });
            e.HasIndex(x => x.UserId);
            e.HasOne<User>().WithMany().HasForeignKey(x => x.UserId).OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<CampaignSessionHero>(e =>
        {
            e.HasKey(x => new { x.SessionId, x.HeroId });
            e.HasIndex(x => new { x.CampaignId, x.SessionId });
            e.HasIndex(x => x.HeroId);
            e.HasOne<Hero>().WithMany().HasForeignKey(x => x.HeroId).OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<CampaignStoryPaste>(e =>
        {
            e.HasKey(x => new { x.CampaignId, x.Hash });
            e.Property(x => x.Hash).HasMaxLength(64);
            e.HasOne<Campaign>().WithMany().HasForeignKey(x => x.CampaignId).OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<CampaignStash>(e =>
        {
            e.HasKey(x => x.CampaignId);
            e.Property(x => x.CampaignId).ValueGeneratedNever();
            e.HasOne<Campaign>().WithOne().HasForeignKey<CampaignStash>(x => x.CampaignId).OnDelete(DeleteBehavior.Cascade);
            // Columns "Coins_Copper" and so on, as on HeroStates.
            e.ComplexProperty(x => x.Coins);
            e.ToTable(t => t.HasCheckConstraint("CK_CampaignStashes_Coins",
                "\"Coins_Copper\" BETWEEN 0 AND 1000000 AND \"Coins_Silver\" BETWEEN 0 AND 1000000 " +
                "AND \"Coins_Electrum\" BETWEEN 0 AND 1000000 AND \"Coins_Gold\" BETWEEN 0 AND 1000000 " +
                "AND \"Coins_Platinum\" BETWEEN 0 AND 1000000"));
        });

        modelBuilder.Entity<CampaignStashItem>(e =>
        {
            e.Property(x => x.Name).HasMaxLength(CampaignStashItem.MaxName);
            e.HasIndex(x => new { x.CampaignId, x.Id });
            e.HasOne<Campaign>().WithMany().HasForeignKey(x => x.CampaignId).OnDelete(DeleteBehavior.Cascade);
            e.ToTable(t =>
            {
                t.HasCheckConstraint("CK_CampaignStashItems_Name", "char_length(\"Name\") BETWEEN 1 AND 200");
                t.HasCheckConstraint("CK_CampaignStashItems_Quantity", "\"Quantity\" BETWEEN 1 AND 999");
            });
        });

        modelBuilder.Entity<CampaignHistoryEntry>(e =>
        {
            e.Property(x => x.Title).HasMaxLength(120);
            e.Property(x => x.Body).HasColumnType("text");
            e.HasIndex(x => new { x.CampaignId, x.SessionDate, x.Id }).IsDescending(false, true, true);
            e.HasIndex(x => new { x.CampaignId, x.SessionId });
            e.HasOne<Campaign>().WithMany().HasForeignKey(x => x.CampaignId).OnDelete(DeleteBehavior.Cascade);
            e.HasOne<User>().WithMany().HasForeignKey(x => x.CreatedByUserId).OnDelete(DeleteBehavior.SetNull);
            e.Property(x => x.Kind).HasConversion<string>().HasMaxLength(16)
                .HasDefaultValue(HistoryKind.Written).HasSentinel(HistoryKind.Written);
            e.HasOne<Hero>().WithMany().HasForeignKey(x => x.HeroId).OnDelete(DeleteBehavior.SetNull);
            e.ToTable(t =>
            {
                t.HasCheckConstraint("CK_CampaignHistoryEntries_Title", "char_length(\"Title\") BETWEEN 1 AND 120");
                t.HasCheckConstraint("CK_CampaignHistoryEntries_Body", "char_length(\"Body\") <= 20000");
            });
        });

        modelBuilder.Entity<LibraryMap>(e =>
        {
            e.ToTable("Maps", t => t.HasCheckConstraint("CK_Maps_Name", "char_length(\"Name\") BETWEEN 1 AND 120"));
            e.Property(x => x.Name).HasMaxLength(120);
            e.Property(x => x.Source).HasConversion<string>().HasMaxLength(16);
            e.HasIndex(x => new { x.UserId, x.Id });
            e.HasIndex(x => x.ImageKey).IsUnique();
            e.HasOne<User>().WithMany().HasForeignKey(x => x.UserId).OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<CampaignMap>(e =>
        {
            e.HasIndex(x => new { x.CampaignId, x.Id });
            e.HasIndex(x => new { x.CampaignId, x.MapId }).IsUnique();
            e.HasIndex(x => x.CampaignId).IsUnique().HasFilter("\"OnTable\"").HasDatabaseName("IX_CampaignMaps_OnTable");
            e.HasOne<Campaign>().WithMany().HasForeignKey(x => x.CampaignId).OnDelete(DeleteBehavior.Cascade);
            e.HasOne<LibraryMap>().WithMany().HasForeignKey(x => x.MapId).OnDelete(DeleteBehavior.Cascade);
            e.HasOne<User>().WithMany().HasForeignKey(x => x.AddedByUserId).OnDelete(DeleteBehavior.SetNull);
            e.ToTable(t => t.HasCheckConstraint("CK_CampaignMaps_OnTableShown", "NOT \"OnTable\" OR \"ShownToPlayers\""));
        });

        modelBuilder.Entity<CampaignMember>(e =>
        {
            e.HasKey(m => new { m.CampaignId, m.UserId });
            e.HasIndex(m => m.UserId);
            e.Property(m => m.Role).HasConversion<string>().HasMaxLength(16);
            e.Property(m => m.Status).HasConversion<string>().HasMaxLength(16);
            e.HasOne<Campaign>().WithMany().HasForeignKey(m => m.CampaignId).OnDelete(DeleteBehavior.Cascade);
        });

        // The *Json columns below are read/written only as whole blobs (deserialized in the app), never
        // queried server-side, so plain `text` is the deliberate mapping (NET-12). If a future admin or
        // reporting path needs to query into the JSON, migrate these to `jsonb` and add a GIN index.
        modelBuilder.Entity<StructuredTable>(e =>
        {
            e.HasIndex(t => t.CanonicalId).IsUnique();
            e.Property(t => t.ColumnsJson).HasColumnType("text");
        });

        modelBuilder.Entity<StructuredTableRow>(e =>
        {
            e.HasIndex(r => new { r.TableId, r.RowIndex }).IsUnique();
            e.Property(r => r.CellsJson).HasColumnType("text");
        });

        modelBuilder.Entity<ChoiceSetRow>(e =>
        {
            e.HasIndex(c => c.CanonicalId).IsUnique();
            e.Property(c => c.OptionsJson).HasColumnType("text");
        });

        modelBuilder.Entity<FeatureUseRow>(e =>
        {
            e.HasIndex(u => new { u.Edition, u.Key }).IsUnique();
            e.Property(u => u.UseJson).HasColumnType("text");
        });

        modelBuilder.Entity<ItemWeightRow>(e =>
        {
            e.HasIndex(w => new { w.SourceBook, w.Name }).IsUnique();
            e.Property(w => w.Origin).HasConversion<string>();
        });
        modelBuilder.Entity<ItemChargeRow>(e => e.HasIndex(c => new { c.SourceBook, c.Name }).IsUnique());
        modelBuilder.Entity<BastionBonusRow>(e => e.HasIndex(b => new { b.SourceBook, b.Key }).IsUnique());
        modelBuilder.Entity<StartingEquipmentRow>(e =>
        {
            e.HasIndex(p => new { p.SourceBook, p.EntityType, p.Name }).IsUnique();
            e.Property(p => p.EntityType).HasConversion<string>();
        });
        modelBuilder.Entity<MagicItemGuideRow>(e =>
        {
            e.HasIndex(g => new { g.Edition, g.FromLevel });
            e.Property(g => g.Campaign).HasConversion<string>();
        });
        modelBuilder.Entity<TreasureTableDbRow>(e => e.HasIndex(t => new { t.SourceBook, t.Key }).IsUnique());

        // BM25 corpus-statistics store (COR-15). Bm25CorpusStat is a fixed singleton (Id = 1), so its
        // key is never auto-generated. Bm25BookStat holds each book's contribution keyed by FileHash,
        // and the global Bm25TermStat/Bm25CorpusStat aggregates are exactly the sum of those rows.
        modelBuilder.Entity<Bm25TermStat>(e =>
        {
            e.HasKey(t => t.Term);
            e.Property(t => t.Term).HasMaxLength(200);
        });

        modelBuilder.Entity<Bm25CorpusStat>(e =>
        {
            e.HasKey(c => c.Id);
            e.Property(c => c.Id).ValueGeneratedNever();
        });

        modelBuilder.Entity<Bm25BookStat>(e =>
        {
            e.HasKey(b => b.FileHash);
            e.Property(b => b.FileHash).HasMaxLength(64);
            e.Property(b => b.TermDfJson).HasColumnType("text");
        });

        modelBuilder.Entity<CampaignLogEntry>(e =>
        {
            e.HasKey(x => x.Id);
            e.Property(x => x.Kind).HasConversion<string>();
            e.Property(x => x.PayloadJson).HasColumnType("text");
            e.Property(x => x.Label);
            // The newest entries (and rolls) of a campaign, read in this order.
            e.HasIndex(x => new { x.CampaignId, x.CreatedAt, x.Id }).IsDescending(false, true, true);
            e.HasIndex(x => new { x.CampaignId, x.SessionId });
        });

        modelBuilder.Entity<Combat>(e =>
        {
            e.HasKey(x => x.Id);
            e.Property(x => x.Edition).HasConversion<string>();
            e.Property(x => x.Status).HasConversion<string>();
            e.Property(x => x.Name).IsRequired();
            e.Property(x => x.ShowAllToPlayers).HasDefaultValue(false);
            e.Property(x => x.FirstTurnPassed).HasDefaultValue(false);
            e.Property(x => x.Defeated).HasDefaultValue(false);
            e.Property(x => x.FromStory).HasDefaultValue(false);
            e.HasIndex(x => new { x.CampaignId, x.UserId, x.Status });
            // The migration adds the foreign key: removing an encounter clears only this column, which EF cannot write.
            e.HasIndex(x => new { x.CampaignId, x.CampaignEncounterId });

            // At most one Active combat per campaign, enforced at the DB (backstops StartAsync's
            // check-then-insert against a concurrent-start race). Status persists as a string via
            // HasConversion<string>(), so the partial-index filter matches the string literal.
            e.HasIndex(x => x.CampaignId)
                .IsUnique()
                .HasFilter("\"Status\" = 'Active'")
                .HasDatabaseName("IX_Combats_CampaignId_ActiveUnique");
        });

        modelBuilder.Entity<Combatant>(e =>
        {
            e.HasKey(x => x.Id);
            e.Property(x => x.Name).IsRequired();
            e.Property(x => x.ConditionsJson).HasColumnType("text");
            e.Property(x => x.PlayerName).HasMaxLength(100);
            e.Property(x => x.Hidden).HasDefaultValue(false);
            e.Property(x => x.Concentration).HasMaxLength(100);
            e.Ignore(x => x.Conditions);
            e.Property(x => x.DeathSuccesses).HasDefaultValue(0);
            e.Property(x => x.DeathFailures).HasDefaultValue(0);
            e.ToTable(t => t.HasCheckConstraint("CK_Combatants_DeathSaves",
                "\"DeathSuccesses\" BETWEEN 0 AND 3 AND \"DeathFailures\" BETWEEN 0 AND 3"));
            e.HasIndex(x => x.CombatId);
            e.HasOne<Combat>()
                .WithMany()
                .HasForeignKey(x => x.CombatId)
                .OnDelete(DeleteBehavior.Cascade);
        });
    }

    /// <summary>A reward has its own reading (<see cref="RewardJson"/>): what <see cref="DeserializeJson"/> does would log it
    /// and read it as empty.</summary>
    private static void RewardColumn(Microsoft.EntityFrameworkCore.Metadata.Builders.PropertyBuilder<EncounterReward?> p) =>
        p.HasColumnType("jsonb")
            .HasConversion(v => RewardJson.Write(v!), v => RewardJson.Read(v))
            .Metadata.SetValueComparer(RewardJson.Comparer);

    /// <summary>Maps a value to a jsonb column as whole-blob JSON; snapshot comparison goes through the JSON text.</summary>
    private static void JsonColumn<T>(Microsoft.EntityFrameworkCore.Metadata.Builders.PropertyBuilder<T> p, Func<T> empty) where T : class
    {
        p.HasColumnType("jsonb")
            .HasConversion(
                v => JsonSerializer.Serialize(v, (JsonSerializerOptions?)null),
                v => DeserializeJson(v, empty))
            .Metadata.SetValueComparer(new ValueComparer<T>(
                (a, b) => JsonSerializer.Serialize(a, (JsonSerializerOptions?)null) == JsonSerializer.Serialize(b, (JsonSerializerOptions?)null),
                v => JsonSerializer.Serialize(v, (JsonSerializerOptions?)null).GetHashCode(StringComparison.Ordinal),
                v => JsonSerializer.Deserialize<T>(JsonSerializer.Serialize(v, (JsonSerializerOptions?)null), (JsonSerializerOptions?)null)!));
    }

    private static T DeserializeJson<T>(string v, Func<T> empty) where T : class
    {
        try
        {
            return JsonSerializer.Deserialize<T>(v, (JsonSerializerOptions?)null) ?? empty();
        }
        catch (JsonException ex)
        {
            Serilog.Log.Warning(ex, "{Type} JSON column is malformed ('{Raw}') - treating as empty.", typeof(T).Name, v);
            return empty();
        }
    }

    /// <summary>Reads a popular build's progression JSON; malformed JSON or null rows yield an empty/clean list.</summary>
    private static string SerializeConditions(List<Condition> conditions) =>
        JsonSerializer.Serialize(conditions.Select(c => c.ToString()), (JsonSerializerOptions?)null);

    /// <summary>Only the names of conditions are taken: anything else in the array, or no array at all, is left out.</summary>
    private static List<Condition> DeserializeConditions(string v)
    {
        using var doc = JsonDocument.Parse(v);
        if (doc.RootElement.ValueKind != JsonValueKind.Array) return [];

        var conditions = new List<Condition>();
        foreach (var element in doc.RootElement.EnumerateArray())
        {
            if (element.ValueKind == JsonValueKind.String
                && Enum.TryParse<Condition>(element.GetString(), out var condition)
                && string.Equals(condition.ToString(), element.GetString(), StringComparison.Ordinal))
                conditions.Add(condition);
        }

        return conditions;
    }

    private static List<ProgressionStep> DeserializeProgression(string v)
    {
        try
        {
            var steps = JsonSerializer.Deserialize<List<ProgressionStep?>>(v) ?? [];
            return steps.Where(s => s is not null).Select(s => s!).ToList();
        }
        catch (JsonException ex)
        {
            Serilog.Log.Warning(ex, "PopularBuild.Progression column contains malformed JSON ('{Raw}') — treating as empty.", v);
            return [];
        }
    }

    // Contains corrupted/truncated CharacterJson to the single affected row instead of throwing out of
    // EF's materialization — AttachLatestSnapshotsAsync batches ALL heroes' latest snapshots in one query,
    // so an unguarded throw here would take down an entire campaign's hero list for one bad row (audit P3,
    // persistence.md §7). A malformed row surfaces as an empty CharacterSheet marked Unreadable rather than an exception.
    /// <summary>Same containment rule as <see cref="DeserializeCharacterSheet"/>: a corrupted row
    /// surfaces as an empty allowlist rather than throwing out of EF's materialization and taking down
    /// the caller's whole campaign list. A parse failure is logged loudly (this is a value-converter
    /// constructed by EF with no DI access, so it uses the static Serilog logger — the same pattern as
    /// <see cref="Features.Ingestion.FivetoolsIngestion.FivetoolsRecordIndex"/>'s missing-directory
    /// warning — rather than an indistinguishable-from-normal silent empty result. Null elements
    /// (a malformed but syntactically valid row, e.g. '["PHB",null]') are filtered out so downstream
    /// <c>HashSet&lt;string&gt;</c> consumers (<see cref="Features.Campaigns.CampaignScopeResolver"/>,
    /// this type's own value comparer) never see a null and throw.</summary>
    private static IReadOnlyList<string> DeserializeBookKeys(string v)
    {
        try
        {
            var keys = JsonSerializer.Deserialize<List<string?>>(v) ?? [];
            return keys.Where(k => k is not null).Select(k => k!).ToList();
        }
        catch (JsonException ex)
        {
            Serilog.Log.Warning(ex,
                "Campaign.AllowedBookKeys column contains malformed JSON ('{Raw}') — treating as an " +
                "empty allowlist. This is indistinguishable from a DM who unchecked every book; " +
                "investigate the row.", v);
            return [];
        }
    }

    // The message of a broken sheet can repeat its text, which is the book's or the player's: only the kind is logged.
    // The column's default is an empty object. One that can't be read fails the read: taken as empty, the next change
    // would write over it.
    private static HeroPlay DeserializeHeroPlay(string v)
    {
        var play = JsonSerializer.Deserialize<HeroPlay>(v, (JsonSerializerOptions?)null);
        return play is null or { Conditions: null or { Count: 0 }, Injuries: null or { Count: 0 }, Rest: null }
            ? HeroPlay.None
            : play with { Conditions = play.Conditions ?? [], Injuries = play.Injuries ?? [] };
    }

    private static CosmereSheet DeserializeCosmereSheet(string v)
    {
        try
        {
            return JsonSerializer.Deserialize<CosmereSheet>(v, (JsonSerializerOptions?)null) ?? new CosmereSheet { Unreadable = true };
        }
        catch (JsonException)
        {
            Serilog.Log.Warning("A stored Cosmere sheet (CosmereSheets.Sheet) can't be read; the hero shows as unreadable");
            return new CosmereSheet { Unreadable = true };
        }
    }

    private static CharacterSheet DeserializeCharacterSheet(string v)
    {
        try
        {
            return JsonSerializer.Deserialize<CharacterSheet>(v, (JsonSerializerOptions?)null)
                   ?? new CharacterSheet { Unreadable = true };
        }
        catch (JsonException ex)
        {
            Serilog.Log.Warning(ex, "A stored hero sheet (HeroSnapshots.CharacterJson) can't be read; the hero shows as unreadable");
            return new CharacterSheet { Unreadable = true };
        }
    }
}