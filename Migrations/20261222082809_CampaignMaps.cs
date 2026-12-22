using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace DndMcpAICsharpFun.Migrations;

/// <summary>
/// A campaign's maps: the Owner and Co-DMs read and write them; everyone else who can see the campaign, admins included,
/// reads only those shown to players.
/// </summary>
public partial class _20261222082809_CampaignMaps : Migration
{
    private const string Sys = "app_is_system() OR app_is_definer()";

    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "CampaignMaps",
            columns: table => new
            {
                Id = table.Column<long>(type: "bigint", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                CampaignId = table.Column<long>(type: "bigint", nullable: false),
                Name = table.Column<string>(type: "character varying(120)", maxLength: 120, nullable: false),
                ImageKey = table.Column<Guid>(type: "uuid", nullable: false),
                Bytes = table.Column<long>(type: "bigint", nullable: false),
                Width = table.Column<int>(type: "integer", nullable: false),
                Height = table.Column<int>(type: "integer", nullable: false),
                Source = table.Column<string>(type: "character varying(16)", maxLength: 16, nullable: false),
                ShownToPlayers = table.Column<bool>(type: "boolean", nullable: false),
                OnTable = table.Column<bool>(type: "boolean", nullable: false),
                CreatedByUserId = table.Column<long>(type: "bigint", nullable: true),
                CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_CampaignMaps", x => x.Id);
                table.CheckConstraint("CK_CampaignMaps_Name", "char_length(\"Name\") BETWEEN 1 AND 120");
                table.CheckConstraint("CK_CampaignMaps_OnTableShown", "NOT \"OnTable\" OR \"ShownToPlayers\"");
                table.ForeignKey(
                    name: "FK_CampaignMaps_Campaigns_CampaignId",
                    column: x => x.CampaignId,
                    principalTable: "Campaigns",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_CampaignMaps_Users_CreatedByUserId",
                    column: x => x.CreatedByUserId,
                    principalTable: "Users",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.SetNull);
            });

        migrationBuilder.CreateIndex(
            name: "IX_CampaignMaps_CampaignId_Id",
            table: "CampaignMaps",
            columns: new[] { "CampaignId", "Id" });

        migrationBuilder.CreateIndex(
            name: "IX_CampaignMaps_CreatedByUserId",
            table: "CampaignMaps",
            column: "CreatedByUserId");

        migrationBuilder.CreateIndex(
            name: "IX_CampaignMaps_ImageKey",
            table: "CampaignMaps",
            column: "ImageKey",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_CampaignMaps_OnTable",
            table: "CampaignMaps",
            column: "CampaignId",
            unique: true,
            filter: "\"OnTable\"");

        migrationBuilder.Sql("""REVOKE ALL ON TABLE "CampaignMaps" FROM PUBLIC, dnd_app;""");
        migrationBuilder.Sql("""GRANT SELECT, INSERT, UPDATE, DELETE ON TABLE "CampaignMaps" TO dnd_app;""");
        migrationBuilder.Sql("""GRANT USAGE, SELECT ON SEQUENCE "CampaignMaps_Id_seq" TO dnd_app;""");
        migrationBuilder.Sql("""ALTER TABLE "CampaignMaps" ENABLE ROW LEVEL SECURITY;""");
        migrationBuilder.Sql("""ALTER TABLE "CampaignMaps" FORCE ROW LEVEL SECURITY;""");
        const string dm = "app_campaign_role(\"CampaignId\") IN ('Owner','CoDm')";
        const string dmLive = $"NOT app_campaign_archived(\"CampaignId\") AND {dm}";
        migrationBuilder.Sql($"""
            CREATE POLICY "CampaignMaps_select" ON "CampaignMaps" FOR SELECT
            USING ({Sys} OR {dm}
                OR ("ShownToPlayers" AND (app_is_admin() OR app_campaign_role("CampaignId") IS NOT NULL)));
            """);
        migrationBuilder.Sql($"""
            CREATE POLICY "CampaignMaps_insert" ON "CampaignMaps" FOR INSERT
            WITH CHECK ({Sys} OR ({dmLive} AND "CreatedByUserId" = app_user_id()));
            """);
        migrationBuilder.Sql($"""
            CREATE POLICY "CampaignMaps_update" ON "CampaignMaps" FOR UPDATE
            USING ({Sys} OR ({dmLive})) WITH CHECK ({Sys} OR ({dmLive}));
            """);
        migrationBuilder.Sql($"""
            CREATE POLICY "CampaignMaps_delete" ON "CampaignMaps" FOR DELETE
            USING ({Sys} OR ({dmLive}));
            """);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "CampaignMaps");
    }
}
