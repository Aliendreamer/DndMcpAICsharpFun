using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace DndMcpAICsharpFun.Migrations;

/// <summary>The fights the DMs of a Cosmere campaign prepare.</summary>
public partial class _20261229234500_CosmereEncounters : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "CosmereEncounters",
            columns: table => new
            {
                Id = table.Column<long>(type: "bigint", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                CampaignId = table.Column<long>(type: "bigint", nullable: false),
                Name = table.Column<string>(type: "character varying(80)", maxLength: 80, nullable: false),
                Foes = table.Column<string>(type: "jsonb", nullable: false),
                UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_CosmereEncounters", x => x.Id);
                table.ForeignKey(
                    name: "FK_CosmereEncounters_Campaigns_CampaignId",
                    column: x => x.CampaignId,
                    principalTable: "Campaigns",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateIndex(
            name: "IX_CosmereEncounters_CampaignId",
            table: "CosmereEncounters",
            column: "CampaignId");

        // What follows the Cosmere rules stays out of every other game's campaign, whoever writes it.
        migrationBuilder.Sql("""
            CREATE FUNCTION app_cosmere_campaign_only() RETURNS trigger LANGUAGE plpgsql SECURITY DEFINER
            SET search_path = public, pg_temp AS $fn$
            BEGIN
                IF EXISTS (SELECT 1 FROM public."Campaigns" c WHERE c."Id" = NEW."CampaignId" AND c."Game" <> 'Cosmere') THEN
                    RAISE EXCEPTION 'This belongs to a Cosmere campaign' USING ERRCODE = '42501', CONSTRAINT = 'Campaign_game';
                END IF;
                RETURN NEW;
            END
            $fn$;
            """);
        migrationBuilder.Sql("REVOKE ALL ON FUNCTION app_cosmere_campaign_only() FROM PUBLIC;");
        migrationBuilder.Sql("""
            CREATE TRIGGER "CosmereEncounters_cosmere_only" BEFORE INSERT OR UPDATE OF "CampaignId" ON "CosmereEncounters"
            FOR EACH ROW EXECUTE FUNCTION app_cosmere_campaign_only();
            """);

        // The Owner and the Co-DMs read them, and write them while the campaign is live.
        migrationBuilder.Sql("""REVOKE ALL ON TABLE "CosmereEncounters" FROM PUBLIC, dnd_app;""");
        migrationBuilder.Sql("""GRANT SELECT, INSERT, UPDATE, DELETE ON TABLE "CosmereEncounters" TO dnd_app;""");
        migrationBuilder.Sql("""ALTER TABLE "CosmereEncounters" ENABLE ROW LEVEL SECURITY;""");
        migrationBuilder.Sql("""ALTER TABLE "CosmereEncounters" FORCE ROW LEVEL SECURITY;""");
        const string sys = "app_is_system() OR app_is_definer()";
        const string dm = "app_campaign_role(\"CampaignId\") IN ('Owner','CoDm')";
        const string write = $"{sys} OR ({dm} AND NOT app_campaign_archived(\"CampaignId\"))";
        migrationBuilder.Sql($"""
            CREATE POLICY "CosmereEncounters_select" ON "CosmereEncounters" FOR SELECT USING ({sys} OR {dm});
            CREATE POLICY "CosmereEncounters_insert" ON "CosmereEncounters" FOR INSERT WITH CHECK ({write});
            CREATE POLICY "CosmereEncounters_update" ON "CosmereEncounters" FOR UPDATE USING ({write}) WITH CHECK ({write});
            CREATE POLICY "CosmereEncounters_delete" ON "CosmereEncounters" FOR DELETE USING ({write});
            """);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "CosmereEncounters");
        migrationBuilder.Sql("DROP FUNCTION app_cosmere_campaign_only();");
    }
}
