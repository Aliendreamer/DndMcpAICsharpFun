using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace DndMcpAICsharpFun.Migrations;

/// <summary>Heroes of the Cosmere game beside the D&amp;D ones: their game on the hero, their sheets and what they have in
/// tables of their own, and triggers that keep the games apart.</summary>
public partial class _20261229063705_CosmereHeroes : Migration
{
    private static readonly (string Table, string Game)[] Sheets =
        [("HeroSnapshots", "Dnd"), ("CosmereSheets", "Cosmere"), ("CosmereHeroStates", "Cosmere")];

    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<int>(
            name: "Era",
            table: "Heroes",
            type: "integer",
            nullable: true);

        migrationBuilder.AddColumn<string>(
            name: "Game",
            table: "Heroes",
            type: "character varying(16)",
            maxLength: 16,
            nullable: false,
            defaultValue: "Dnd");

        migrationBuilder.AddColumn<string>(
            name: "World",
            table: "Heroes",
            type: "character varying(16)",
            maxLength: 16,
            nullable: true);

        migrationBuilder.CreateTable(
            name: "CosmereHeroStates",
            columns: table => new
            {
                HeroId = table.Column<long>(type: "bigint", nullable: false),
                Health = table.Column<int>(type: "integer", nullable: false),
                Focus = table.Column<int>(type: "integer", nullable: false),
                Investiture = table.Column<int>(type: "integer", nullable: false),
                Money = table.Column<decimal>(type: "numeric(12,2)", precision: 12, scale: 2, nullable: false),
                UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_CosmereHeroStates", x => x.HeroId);
                table.CheckConstraint("CK_CosmereHeroStates_NotNegative", "\"Health\" >= 0 AND \"Focus\" >= 0 AND \"Investiture\" >= 0 AND \"Money\" >= 0");
                table.ForeignKey(
                    name: "FK_CosmereHeroStates_Heroes_HeroId",
                    column: x => x.HeroId,
                    principalTable: "Heroes",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "CosmereSheets",
            columns: table => new
            {
                Id = table.Column<long>(type: "bigint", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                HeroId = table.Column<long>(type: "bigint", nullable: false),
                Label = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                Level = table.Column<int>(type: "integer", nullable: false),
                CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                Sheet = table.Column<string>(type: "jsonb", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_CosmereSheets", x => x.Id);
                table.ForeignKey(
                    name: "FK_CosmereSheets_Heroes_HeroId",
                    column: x => x.HeroId,
                    principalTable: "Heroes",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.AddCheckConstraint(
            name: "CK_Heroes_Game",
            table: "Heroes",
            sql: "(\"Game\" = 'Dnd' AND \"World\" IS NULL AND \"Era\" IS NULL)\nOR (\"Game\" = 'Cosmere' AND \"World\" IS NOT NULL AND \"World\" <> 'Several' AND \"PracticeEdition\" IS NULL AND \"BuildId\" IS NULL)");

        migrationBuilder.CreateIndex(
            name: "IX_CosmereSheets_HeroId_Id",
            table: "CosmereSheets",
            columns: new[] { "HeroId", "Id" });

        // The same people as for a D&D hero's sheet and state.
        const string free = "app_is_system() OR app_is_definer()";
        const string read = $"{free} OR EXISTS (SELECT 1 FROM \"Heroes\" h WHERE h.\"Id\" = \"HeroId\")";
        foreach (var (table, write) in new[]
                 {
                     ("CosmereSheets", $"{free} OR app_can_write_hero(\"HeroId\")"),
                     ("CosmereHeroStates", $"{free} OR app_hero_state_writable(\"HeroId\")"),
                 })
        {
            migrationBuilder.Sql($"""REVOKE ALL ON TABLE "{table}" FROM PUBLIC, dnd_app;""");
            migrationBuilder.Sql($"""GRANT SELECT, INSERT, UPDATE, DELETE ON TABLE "{table}" TO dnd_app;""");
            migrationBuilder.Sql($"""ALTER TABLE "{table}" ENABLE ROW LEVEL SECURITY;""");
            migrationBuilder.Sql($"""ALTER TABLE "{table}" FORCE ROW LEVEL SECURITY;""");
            migrationBuilder.Sql($"""CREATE POLICY "{table}_select" ON "{table}" FOR SELECT USING ({read});""");
            migrationBuilder.Sql($"""CREATE POLICY "{table}_insert" ON "{table}" FOR INSERT WITH CHECK ({write});""");
            migrationBuilder.Sql(
                $"""CREATE POLICY "{table}_update" ON "{table}" FOR UPDATE USING ({write}) WITH CHECK ({write});""");
            migrationBuilder.Sql($"""CREATE POLICY "{table}_delete" ON "{table}" FOR DELETE USING ({write});""");
        }

        // A hero is of one game, world and era for good, and so is its campaign. SECURITY DEFINER, so a campaign the
        // writer can't read is judged too.
        migrationBuilder.Sql("""
            CREATE FUNCTION app_hero_of_its_game() RETURNS trigger LANGUAGE plpgsql SECURITY DEFINER
            SET search_path = public, pg_temp AS $fn$
            BEGIN
                IF TG_OP = 'UPDATE' AND (NEW."Game", NEW."World", NEW."Era") IS DISTINCT FROM (OLD."Game", OLD."World", OLD."Era")
                   OR EXISTS (SELECT 1 FROM public."Campaigns" c WHERE c."Id" = NEW."CampaignId"
                                 AND (c."Game", c."World", c."Era") IS DISTINCT FROM (NEW."Game", NEW."World", NEW."Era")) THEN
                    RAISE EXCEPTION 'A hero plays in campaigns of its own game, world and era'
                        USING ERRCODE = '42501', CONSTRAINT = 'Hero_game';
                END IF;
                RETURN NEW;
            END
            $fn$;
            """);
        migrationBuilder.Sql("REVOKE ALL ON FUNCTION app_hero_of_its_game() FROM PUBLIC;");
        migrationBuilder.Sql("""DROP TRIGGER "Heroes_dnd_only" ON "Heroes";""");
        migrationBuilder.Sql("""
            CREATE TRIGGER "Heroes_of_its_game" BEFORE INSERT OR UPDATE OF "CampaignId", "Game", "World", "Era" ON "Heroes"
            FOR EACH ROW EXECUTE FUNCTION app_hero_of_its_game();
            """);

        migrationBuilder.Sql("""
            CREATE FUNCTION app_sheet_of_its_game() RETURNS trigger LANGUAGE plpgsql SECURITY DEFINER
            SET search_path = public, pg_temp AS $fn$
            BEGIN
                IF EXISTS (SELECT 1 FROM public."Heroes" h WHERE h."Id" = NEW."HeroId" AND h."Game" <> TG_ARGV[0]) THEN
                    RAISE EXCEPTION 'This sheet is of another game than its hero' USING ERRCODE = '42501', CONSTRAINT = 'Hero_game';
                END IF;
                RETURN NEW;
            END
            $fn$;
            """);
        migrationBuilder.Sql("REVOKE ALL ON FUNCTION app_sheet_of_its_game() FROM PUBLIC;");
        foreach (var (table, game) in Sheets)
        {
            migrationBuilder.Sql($"""
                CREATE TRIGGER "{table}_of_its_game" BEFORE INSERT OR UPDATE OF "HeroId" ON "{table}"
                FOR EACH ROW EXECUTE FUNCTION app_sheet_of_its_game('{game}');
                """);
        }
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.Sql("""DROP TRIGGER "HeroSnapshots_of_its_game" ON "HeroSnapshots";""");
        migrationBuilder.Sql("""DROP TRIGGER "Heroes_of_its_game" ON "Heroes";""");
        migrationBuilder.Sql("DROP FUNCTION app_hero_of_its_game();");
        // System mode: heroes are under forced row-level security. What stays is D&D's again.
        migrationBuilder.Sql("SELECT set_config('app.mode', 'system', true);");
        migrationBuilder.Sql("""DELETE FROM "Heroes" WHERE "Game" <> 'Dnd';""");
        migrationBuilder.Sql("""
            CREATE TRIGGER "Heroes_dnd_only" BEFORE INSERT OR UPDATE OF "CampaignId" ON "Heroes"
            FOR EACH ROW EXECUTE FUNCTION app_dnd_campaign_only();
            """);

        migrationBuilder.DropTable(
            name: "CosmereHeroStates");

        migrationBuilder.DropTable(
            name: "CosmereSheets");
        migrationBuilder.Sql("DROP FUNCTION app_sheet_of_its_game();");

        migrationBuilder.DropCheckConstraint(
            name: "CK_Heroes_Game",
            table: "Heroes");

        migrationBuilder.DropColumn(
            name: "Era",
            table: "Heroes");

        migrationBuilder.DropColumn(
            name: "Game",
            table: "Heroes");

        migrationBuilder.DropColumn(
            name: "World",
            table: "Heroes");
    }
}
