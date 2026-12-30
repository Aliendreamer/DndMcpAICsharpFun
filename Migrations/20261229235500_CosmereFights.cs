using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace DndMcpAICsharpFun.Migrations;

/// <summary>The fights of Cosmere campaigns, one running at a time.</summary>
public partial class _20261229235500_CosmereFights : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "CosmereFights",
            columns: table => new
            {
                Id = table.Column<long>(type: "bigint", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                CampaignId = table.Column<long>(type: "bigint", nullable: false),
                Name = table.Column<string>(type: "character varying(80)", maxLength: 80, nullable: false),
                State = table.Column<string>(type: "jsonb", nullable: false),
                StartedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                EndedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_CosmereFights", x => x.Id);
                table.ForeignKey(
                    name: "FK_CosmereFights_Campaigns_CampaignId",
                    column: x => x.CampaignId,
                    principalTable: "Campaigns",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateIndex(
            name: "IX_CosmereFights_running",
            table: "CosmereFights",
            column: "CampaignId",
            unique: true,
            filter: "\"EndedAt\" IS NULL");

        migrationBuilder.Sql("""
            CREATE TRIGGER "CosmereFights_cosmere_only" BEFORE INSERT OR UPDATE OF "CampaignId" ON "CosmereFights"
            FOR EACH ROW EXECUTE FUNCTION app_cosmere_campaign_only();
            """);

        // The Owner and the Co-DMs only, writing while the campaign is live: a player's steps go through the app.
        migrationBuilder.Sql("""REVOKE ALL ON TABLE "CosmereFights" FROM PUBLIC, dnd_app;""");
        migrationBuilder.Sql("""GRANT SELECT, INSERT, UPDATE, DELETE ON TABLE "CosmereFights" TO dnd_app;""");
        migrationBuilder.Sql("""ALTER TABLE "CosmereFights" ENABLE ROW LEVEL SECURITY;""");
        migrationBuilder.Sql("""ALTER TABLE "CosmereFights" FORCE ROW LEVEL SECURITY;""");
        const string sys = "app_is_system() OR app_is_definer()";
        const string dm = "app_campaign_role(\"CampaignId\") IN ('Owner','CoDm')";
        const string write = $"{sys} OR ({dm} AND NOT app_campaign_archived(\"CampaignId\"))";
        migrationBuilder.Sql($"""
            CREATE POLICY "CosmereFights_select" ON "CosmereFights" FOR SELECT USING ({sys} OR {dm});
            CREATE POLICY "CosmereFights_insert" ON "CosmereFights" FOR INSERT WITH CHECK ({write});
            CREATE POLICY "CosmereFights_update" ON "CosmereFights" FOR UPDATE USING ({write}) WITH CHECK ({write});
            CREATE POLICY "CosmereFights_delete" ON "CosmereFights" FOR DELETE USING ({write});
            """);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "CosmereFights");
    }
}
