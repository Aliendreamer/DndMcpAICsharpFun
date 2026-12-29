using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace DndMcpAICsharpFun.Migrations;

/// <summary>The conversations and endeavors a DM keeps count of in a Cosmere campaign.</summary>
public partial class _20261230000500_CosmereScenes : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "CosmereScenes",
            columns: table => new
            {
                Id = table.Column<long>(type: "bigint", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                CampaignId = table.Column<long>(type: "bigint", nullable: false),
                Name = table.Column<string>(type: "character varying(80)", maxLength: 80, nullable: false),
                State = table.Column<string>(type: "jsonb", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_CosmereScenes", x => x.Id);
                table.ForeignKey(
                    name: "FK_CosmereScenes_Campaigns_CampaignId",
                    column: x => x.CampaignId,
                    principalTable: "Campaigns",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateIndex(
            name: "IX_CosmereScenes_CampaignId",
            table: "CosmereScenes",
            column: "CampaignId");

        migrationBuilder.Sql("""
            CREATE TRIGGER "CosmereScenes_cosmere_only" BEFORE INSERT OR UPDATE OF "CampaignId" ON "CosmereScenes"
            FOR EACH ROW EXECUTE FUNCTION app_cosmere_campaign_only();
            """);

        // The Owner and the Co-DMs only, writing while the campaign is live.
        migrationBuilder.Sql("""REVOKE ALL ON TABLE "CosmereScenes" FROM PUBLIC, dnd_app;""");
        migrationBuilder.Sql("""GRANT SELECT, INSERT, UPDATE, DELETE ON TABLE "CosmereScenes" TO dnd_app;""");
        migrationBuilder.Sql("""ALTER TABLE "CosmereScenes" ENABLE ROW LEVEL SECURITY;""");
        migrationBuilder.Sql("""ALTER TABLE "CosmereScenes" FORCE ROW LEVEL SECURITY;""");
        const string sys = "app_is_system() OR app_is_definer()";
        const string dm = "app_campaign_role(\"CampaignId\") IN ('Owner','CoDm')";
        const string write = $"{sys} OR ({dm} AND NOT app_campaign_archived(\"CampaignId\"))";
        migrationBuilder.Sql($"""
            CREATE POLICY "CosmereScenes_select" ON "CosmereScenes" FOR SELECT USING ({sys} OR {dm});
            CREATE POLICY "CosmereScenes_insert" ON "CosmereScenes" FOR INSERT WITH CHECK ({write});
            CREATE POLICY "CosmereScenes_update" ON "CosmereScenes" FOR UPDATE USING ({write}) WITH CHECK ({write});
            CREATE POLICY "CosmereScenes_delete" ON "CosmereScenes" FOR DELETE USING ({write});
            """);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "CosmereScenes");
    }
}
