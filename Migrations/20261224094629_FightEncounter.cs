using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DndMcpAICsharpFun.Migrations;

/// <summary>
/// A fight remembers the campaign encounter it was started from, and whether the DM said it was defeated. No new policy:
/// whoever may change a fight's row (the Owner and Co-DMs of a live campaign) may change these.
/// </summary>
public partial class _20261224094629_FightEncounter : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<long>(
            name: "CampaignEncounterId",
            table: "Combats",
            type: "bigint",
            nullable: true);

        migrationBuilder.AddColumn<bool>(
            name: "Defeated",
            table: "Combats",
            type: "boolean",
            nullable: false,
            defaultValue: false);

        migrationBuilder.CreateIndex(
            name: "IX_Combats_CampaignId_CampaignEncounterId",
            table: "Combats",
            columns: new[] { "CampaignId", "CampaignEncounterId" });

        // Over campaign and encounter, so nothing points at another campaign's encounter. Removing an encounter clears
        // only that column (the column list; EF cannot write it).
        migrationBuilder.Sql("""
            ALTER TABLE "Combats" ADD CONSTRAINT "FK_Combats_CampaignEncounters"
            FOREIGN KEY ("CampaignId", "CampaignEncounterId") REFERENCES "CampaignEncounters" ("CampaignId", "Id")
            ON DELETE SET NULL ("CampaignEncounterId");
            """);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.Sql("""ALTER TABLE "Combats" DROP CONSTRAINT "FK_Combats_CampaignEncounters";""");

        migrationBuilder.DropIndex(
            name: "IX_Combats_CampaignId_CampaignEncounterId",
            table: "Combats");

        migrationBuilder.DropColumn(
            name: "CampaignEncounterId",
            table: "Combats");

        migrationBuilder.DropColumn(
            name: "Defeated",
            table: "Combats");
    }
}
