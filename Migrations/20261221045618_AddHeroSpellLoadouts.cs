using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace DndMcpAICsharpFun.Migrations;

/// <summary>A hero's spell loadouts with row-level security (see <c>app_loadout_writable</c>).</summary>
public partial class _20261221045618_AddHeroSpellLoadouts : Migration
{
    private const string Sys = "app_is_system() OR app_is_definer()";

    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "HeroSpellLoadouts",
            columns: table => new
            {
                Id = table.Column<long>(type: "bigint", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                HeroId = table.Column<long>(type: "bigint", nullable: false),
                Name = table.Column<string>(type: "character varying(60)", maxLength: 60, nullable: false),
                Spells = table.Column<string>(type: "jsonb", nullable: false),
                IsActive = table.Column<bool>(type: "boolean", nullable: false),
                CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_HeroSpellLoadouts", x => x.Id);
                table.ForeignKey(
                    name: "FK_HeroSpellLoadouts_Heroes_HeroId",
                    column: x => x.HeroId,
                    principalTable: "Heroes",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateIndex(
            name: "IX_HeroSpellLoadouts_HeroId_Name",
            table: "HeroSpellLoadouts",
            columns: new[] { "HeroId", "Name" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "UX_HeroSpellLoadouts_OneActive",
            table: "HeroSpellLoadouts",
            column: "HeroId",
            unique: true,
            filter: "\"IsActive\"");

        // Names are unique per hero whatever the case (the model's index is case-sensitive).
        migrationBuilder.Sql("""CREATE UNIQUE INDEX "UX_HeroSpellLoadouts_HeroId_LowerName" ON "HeroSpellLoadouts" ("HeroId", lower("Name"));""");

        migrationBuilder.Sql("""REVOKE ALL ON TABLE "HeroSpellLoadouts" FROM PUBLIC, dnd_app;""");
        migrationBuilder.Sql("""GRANT SELECT, INSERT, UPDATE, DELETE ON TABLE "HeroSpellLoadouts" TO dnd_app;""");
        migrationBuilder.Sql("""ALTER TABLE "HeroSpellLoadouts" ENABLE ROW LEVEL SECURITY;""");
        migrationBuilder.Sql("""ALTER TABLE "HeroSpellLoadouts" FORCE ROW LEVEL SECURITY;""");

        // Only the hero's owner writes, and only while the hero's campaign is live (a practice hero has none).
        migrationBuilder.Sql("""
            CREATE FUNCTION app_loadout_writable(hid bigint) RETURNS boolean LANGUAGE sql STABLE SECURITY DEFINER
            SET search_path = public, pg_temp AS $fn$
                SELECT COALESCE((SELECT h."UserId" = app_user_id()
                                        AND (h."CampaignId" IS NULL OR NOT app_campaign_archived(h."CampaignId"))
                                   FROM public."Heroes" h WHERE h."Id" = hid), false)
            $fn$;
            """);
        migrationBuilder.Sql("REVOKE ALL ON FUNCTION app_loadout_writable(bigint) FROM PUBLIC;");
        migrationBuilder.Sql("GRANT EXECUTE ON FUNCTION app_loadout_writable(bigint) TO dnd_app;");

        // Read: whoever can read the hero's snapshots (same predicate as the HeroSnapshots policy: the hero is visible).
        migrationBuilder.Sql($"""
            CREATE POLICY "HeroSpellLoadouts_select" ON "HeroSpellLoadouts" FOR SELECT USING (
                {Sys} OR EXISTS (SELECT 1 FROM "Heroes" h WHERE h."Id" = "HeroId"));
            """);
        migrationBuilder.Sql($"""
            CREATE POLICY "HeroSpellLoadouts_insert" ON "HeroSpellLoadouts" FOR INSERT
            WITH CHECK ({Sys} OR app_loadout_writable("HeroId"));
            """);
        migrationBuilder.Sql($"""
            CREATE POLICY "HeroSpellLoadouts_update" ON "HeroSpellLoadouts" FOR UPDATE
            USING ({Sys} OR app_loadout_writable("HeroId")) WITH CHECK ({Sys} OR app_loadout_writable("HeroId"));
            """);
        migrationBuilder.Sql($"""
            CREATE POLICY "HeroSpellLoadouts_delete" ON "HeroSpellLoadouts" FOR DELETE
            USING ({Sys} OR app_loadout_writable("HeroId"));
            """);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "HeroSpellLoadouts");

        migrationBuilder.Sql("DROP FUNCTION IF EXISTS app_loadout_writable(bigint);");
    }
}
