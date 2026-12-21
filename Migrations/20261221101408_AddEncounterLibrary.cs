using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace DndMcpAICsharpFun.Migrations;

/// <summary>
/// The encounter library: a user's saved encounters (owner only) and the copies kept in a campaign (Owner and Co-DM only,
/// while the campaign is live). The row policies call only the existing helpers, so no new function is needed.
/// </summary>
public partial class _20261221101408_AddEncounterLibrary : Migration
{
    private const string Sys = "app_is_system() OR app_is_definer()";

    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "SavedEncounters",
            columns: table => new
            {
                Id = table.Column<long>(type: "bigint", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                UserId = table.Column<long>(type: "bigint", nullable: false),
                Name = table.Column<string>(type: "character varying(80)", maxLength: 80, nullable: false),
                Edition = table.Column<string>(type: "character varying(16)", maxLength: 16, nullable: false),
                Monsters = table.Column<string>(type: "jsonb", nullable: false),
                Target = table.Column<string>(type: "character varying(16)", maxLength: 16, nullable: false),
                Rated = table.Column<string>(type: "character varying(16)", maxLength: 16, nullable: false),
                TotalXp = table.Column<int>(type: "integer", nullable: false),
                AdjustedXp = table.Column<int>(type: "integer", nullable: false),
                Environment = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: true),
                Theme = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                PartyLevels = table.Column<string>(type: "jsonb", nullable: false),
                CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_SavedEncounters", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "CampaignEncounters",
            columns: table => new
            {
                Id = table.Column<long>(type: "bigint", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                CampaignId = table.Column<long>(type: "bigint", nullable: false),
                SourceEncounterId = table.Column<long>(type: "bigint", nullable: true),
                AddedByUserId = table.Column<long>(type: "bigint", nullable: true),
                Name = table.Column<string>(type: "character varying(80)", maxLength: 80, nullable: false),
                Edition = table.Column<string>(type: "character varying(16)", maxLength: 16, nullable: false),
                Monsters = table.Column<string>(type: "jsonb", nullable: false),
                Target = table.Column<string>(type: "character varying(16)", maxLength: 16, nullable: false),
                Rated = table.Column<string>(type: "character varying(16)", maxLength: 16, nullable: false),
                TotalXp = table.Column<int>(type: "integer", nullable: false),
                AdjustedXp = table.Column<int>(type: "integer", nullable: false),
                Environment = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: true),
                Theme = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                PartyLevels = table.Column<string>(type: "jsonb", nullable: false),
                AddedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_CampaignEncounters", x => x.Id);
                table.ForeignKey(
                    name: "FK_CampaignEncounters_Campaigns_CampaignId",
                    column: x => x.CampaignId,
                    principalTable: "Campaigns",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_CampaignEncounters_SavedEncounters_SourceEncounterId",
                    column: x => x.SourceEncounterId,
                    principalTable: "SavedEncounters",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.SetNull);
            });

        migrationBuilder.CreateIndex(
            name: "IX_CampaignEncounters_CampaignId",
            table: "CampaignEncounters",
            column: "CampaignId");

        migrationBuilder.CreateIndex(
            name: "IX_CampaignEncounters_SourceEncounterId",
            table: "CampaignEncounters",
            column: "SourceEncounterId");

        migrationBuilder.CreateIndex(
            name: "IX_SavedEncounters_UserId_Name",
            table: "SavedEncounters",
            columns: new[] { "UserId", "Name" },
            unique: true);

        // Names are unique per user whatever the case (the model's index is case-sensitive).
        migrationBuilder.Sql("""CREATE UNIQUE INDEX "UX_SavedEncounters_UserId_LowerName" ON "SavedEncounters" ("UserId", lower("Name"));""");

        // SavedEncounters: a user's own, nobody else's.
        migrationBuilder.Sql("""REVOKE ALL ON TABLE "SavedEncounters" FROM PUBLIC, dnd_app;""");
        migrationBuilder.Sql("""GRANT SELECT, INSERT, UPDATE, DELETE ON TABLE "SavedEncounters" TO dnd_app;""");
        migrationBuilder.Sql("""ALTER TABLE "SavedEncounters" ENABLE ROW LEVEL SECURITY;""");
        migrationBuilder.Sql("""ALTER TABLE "SavedEncounters" FORCE ROW LEVEL SECURITY;""");
        migrationBuilder.Sql($"""
            CREATE POLICY "SavedEncounters_owner" ON "SavedEncounters" FOR ALL
            USING ({Sys} OR "UserId" = app_user_id()) WITH CHECK ({Sys} OR "UserId" = app_user_id());
            """);

        // CampaignEncounters: read and add by the Owner and Co-DMs; add only while the campaign is live and only from an
        // encounter the adder owns (the sub-select is itself under the SavedEncounters policy). A copy is never edited
        // by a user: the update policy is system mode only (the purge clears AddedByUserId).
        migrationBuilder.Sql("""REVOKE ALL ON TABLE "CampaignEncounters" FROM PUBLIC, dnd_app;""");
        migrationBuilder.Sql("""GRANT SELECT, INSERT, UPDATE, DELETE ON TABLE "CampaignEncounters" TO dnd_app;""");
        migrationBuilder.Sql("""ALTER TABLE "CampaignEncounters" ENABLE ROW LEVEL SECURITY;""");
        migrationBuilder.Sql("""ALTER TABLE "CampaignEncounters" FORCE ROW LEVEL SECURITY;""");
        const string dm = "app_campaign_role(\"CampaignId\") IN ('Owner','CoDm')";
        migrationBuilder.Sql($"""
            CREATE POLICY "CampaignEncounters_select" ON "CampaignEncounters" FOR SELECT USING ({Sys} OR {dm});
            """);
        migrationBuilder.Sql($"""
            CREATE POLICY "CampaignEncounters_insert" ON "CampaignEncounters" FOR INSERT WITH CHECK (
                {Sys} OR (NOT app_campaign_archived("CampaignId") AND {dm} AND "AddedByUserId" = app_user_id()
                    AND ("SourceEncounterId" IS NULL
                         OR EXISTS (SELECT 1 FROM "SavedEncounters" e WHERE e."Id" = "SourceEncounterId"))));
            """);
        migrationBuilder.Sql($"""
            CREATE POLICY "CampaignEncounters_update" ON "CampaignEncounters" FOR UPDATE
            USING ({Sys}) WITH CHECK ({Sys});
            """);
        migrationBuilder.Sql($"""
            CREATE POLICY "CampaignEncounters_delete" ON "CampaignEncounters" FOR DELETE
            USING ({Sys} OR (NOT app_campaign_archived("CampaignId") AND {dm}));
            """);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "CampaignEncounters");

        migrationBuilder.DropTable(
            name: "SavedEncounters");
    }
}
