using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace DndMcpAICsharpFun.Migrations;

/// <summary>
/// The campaign history (written by the Owner and Co-DMs, read by everyone who can see the campaign) and notes that are
/// private to their writer: the Notes policies are replaced and the Visibility column dropped, so every existing note
/// (Dms, Everyone or Private) becomes readable by its author only.
/// </summary>
public partial class _20261221204350_CampaignHistoryAndPrivateNotes : Migration
{
    private const string Sys = "app_is_system() OR app_is_definer()";
    private const string Me = "app_user_id()";
    private const string Cm = "\"CampaignId\"";

    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "CampaignHistoryEntries",
            columns: table => new
            {
                Id = table.Column<long>(type: "bigint", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                CampaignId = table.Column<long>(type: "bigint", nullable: false),
                Title = table.Column<string>(type: "character varying(120)", maxLength: 120, nullable: false),
                SessionDate = table.Column<DateOnly>(type: "date", nullable: false),
                Body = table.Column<string>(type: "text", nullable: false),
                CreatedByUserId = table.Column<long>(type: "bigint", nullable: true),
                CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_CampaignHistoryEntries", x => x.Id);
                table.CheckConstraint("CK_CampaignHistoryEntries_Body", "char_length(\"Body\") <= 20000");
                table.CheckConstraint("CK_CampaignHistoryEntries_Title", "char_length(\"Title\") BETWEEN 1 AND 120");
                table.ForeignKey(
                    name: "FK_CampaignHistoryEntries_Campaigns_CampaignId",
                    column: x => x.CampaignId,
                    principalTable: "Campaigns",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_CampaignHistoryEntries_Users_CreatedByUserId",
                    column: x => x.CreatedByUserId,
                    principalTable: "Users",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.SetNull);
            });

        migrationBuilder.CreateIndex(
            name: "IX_CampaignHistoryEntries_CampaignId_SessionDate_Id",
            table: "CampaignHistoryEntries",
            columns: new[] { "CampaignId", "SessionDate", "Id" },
            descending: new[] { false, true, true });

        migrationBuilder.CreateIndex(
            name: "IX_CampaignHistoryEntries_CreatedByUserId",
            table: "CampaignHistoryEntries",
            column: "CreatedByUserId");

        // History: everyone who can see the campaign reads; only the Owner and Co-DMs write, while it is live.
        migrationBuilder.Sql("""REVOKE ALL ON TABLE "CampaignHistoryEntries" FROM PUBLIC, dnd_app;""");
        migrationBuilder.Sql("""GRANT SELECT, INSERT, UPDATE, DELETE ON TABLE "CampaignHistoryEntries" TO dnd_app;""");
        migrationBuilder.Sql("""GRANT USAGE, SELECT ON SEQUENCE "CampaignHistoryEntries_Id_seq" TO dnd_app;""");
        migrationBuilder.Sql("""ALTER TABLE "CampaignHistoryEntries" ENABLE ROW LEVEL SECURITY;""");
        migrationBuilder.Sql("""ALTER TABLE "CampaignHistoryEntries" FORCE ROW LEVEL SECURITY;""");
        const string dm = "app_campaign_role(\"CampaignId\") IN ('Owner','CoDm')";
        const string dmLive = $"NOT app_campaign_archived(\"CampaignId\") AND {dm}";
        migrationBuilder.Sql($"""
            CREATE POLICY "CampaignHistoryEntries_select" ON "CampaignHistoryEntries" FOR SELECT
            USING ({Sys} OR app_is_admin() OR app_campaign_role("CampaignId") IS NOT NULL);
            """);
        migrationBuilder.Sql($"""
            CREATE POLICY "CampaignHistoryEntries_insert" ON "CampaignHistoryEntries" FOR INSERT
            WITH CHECK ({Sys} OR ({dmLive} AND "CreatedByUserId" = app_user_id()));
            """);
        migrationBuilder.Sql($"""
            CREATE POLICY "CampaignHistoryEntries_update" ON "CampaignHistoryEntries" FOR UPDATE
            USING ({Sys} OR ({dmLive})) WITH CHECK ({Sys} OR ({dmLive}));
            """);
        migrationBuilder.Sql($"""
            CREATE POLICY "CampaignHistoryEntries_delete" ON "CampaignHistoryEntries" FOR DELETE
            USING ({Sys} OR ({dmLive}));
            """);

        // Notes: private to the writer. The old policies read Visibility, so they go before the column does.
        DropNotePolicies(migrationBuilder);
        const string writer = $"\"UserId\" = {Me} AND app_campaign_role({Cm}) IN ('Owner','CoDm','Player')";
        const string writerLive = $"{writer} AND NOT app_campaign_archived({Cm})";
        migrationBuilder.Sql($"""CREATE POLICY "Notes_select" ON "Notes" FOR SELECT USING ({Sys} OR ({writer}));""");
        migrationBuilder.Sql($"""CREATE POLICY "Notes_insert" ON "Notes" FOR INSERT WITH CHECK ({Sys} OR ({writerLive}));""");
        migrationBuilder.Sql($"""CREATE POLICY "Notes_update" ON "Notes" FOR UPDATE USING ({Sys} OR ({writerLive})) WITH CHECK ({Sys} OR ({writerLive}));""");
        migrationBuilder.Sql($"""CREATE POLICY "Notes_delete" ON "Notes" FOR DELETE USING ({Sys} OR ({writerLive}));""");

        migrationBuilder.DropColumn(
            name: "Visibility",
            table: "Notes");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "CampaignHistoryEntries");

        // Every note comes back Private: the notes were private by now and Down must not widen who reads them.
        migrationBuilder.AddColumn<string>(
            name: "Visibility",
            table: "Notes",
            type: "character varying(16)",
            maxLength: 16,
            nullable: false,
            defaultValue: "Private");

        DropNotePolicies(migrationBuilder);

        // The policies exactly as CampaignRowSecurity wrote them.
        const string role = $"app_campaign_role({Cm})";
        const string dmRole = $"app_campaign_role({Cm}) IN ('Owner','CoDm')";
        const string live = $"NOT app_campaign_archived({Cm})";
        const string noteWrite = $"{Sys} OR (\"UserId\" = {Me} AND app_campaign_role({Cm}) IN ('Owner','CoDm','Player') AND {live})";
        migrationBuilder.Sql(
            $"CREATE POLICY \"Notes_select\" ON \"Notes\" FOR SELECT USING ({Sys} OR (app_is_admin() AND \"Visibility\" <> 'Private') OR (\"UserId\" = {Me} AND {role} IS NOT NULL) " +
            $"OR (\"Visibility\" = 'Dms' AND {dmRole}) OR (\"Visibility\" = 'Everyone' AND {role} IS NOT NULL));");
        migrationBuilder.Sql($"CREATE POLICY \"Notes_insert\" ON \"Notes\" FOR INSERT WITH CHECK ({noteWrite});");
        migrationBuilder.Sql($"CREATE POLICY \"Notes_update\" ON \"Notes\" FOR UPDATE USING ({noteWrite}) WITH CHECK ({noteWrite});");
        migrationBuilder.Sql($"CREATE POLICY \"Notes_delete\" ON \"Notes\" FOR DELETE USING ({noteWrite});");
    }

    private static void DropNotePolicies(MigrationBuilder migrationBuilder)
    {
        foreach (var command in new[] { "select", "insert", "update", "delete" })
            migrationBuilder.Sql($"""DROP POLICY IF EXISTS "Notes_{command}" ON "Notes";""");
    }
}
