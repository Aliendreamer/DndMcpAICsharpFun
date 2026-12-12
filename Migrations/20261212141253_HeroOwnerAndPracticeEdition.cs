using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DndMcpAICsharpFun.Migrations;

/// <inheritdoc />
public partial class _20261212141253_HeroOwnerAndPracticeEdition : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AlterColumn<long>(
            name: "CampaignId",
            table: "Heroes",
            type: "bigint",
            nullable: true,
            oldClrType: typeof(long),
            oldType: "bigint");

        migrationBuilder.AddColumn<int>(
            name: "PracticeEdition",
            table: "Heroes",
            type: "integer",
            nullable: true);

        migrationBuilder.AddColumn<long>(
            name: "UserId",
            table: "Heroes",
            type: "bigint",
            nullable: false,
            defaultValue: 0L);

        // Existing heroes all belong to a campaign: take the owner from it.
        migrationBuilder.Sql(
            "UPDATE \"Heroes\" h SET \"UserId\" = c.\"UserId\" FROM \"Campaigns\" c WHERE c.\"Id\" = h.\"CampaignId\";");

        // No default: an insert that omits the owner must fail rather than create an "owner 0" hero.
        // (Orphans whose campaign row is gone keep 0 and stay invisible; they are deliberately not deleted.)
        migrationBuilder.Sql("ALTER TABLE \"Heroes\" ALTER COLUMN \"UserId\" DROP DEFAULT;");

        migrationBuilder.CreateIndex(
            name: "IX_Heroes_UserId",
            table: "Heroes",
            column: "UserId");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        // Practice heroes (no campaign) cannot exist under the old NOT NULL schema.
        migrationBuilder.Sql("DELETE FROM \"HeroSnapshots\" WHERE \"HeroId\" IN (SELECT \"Id\" FROM \"Heroes\" WHERE \"CampaignId\" IS NULL);");
        migrationBuilder.Sql("DELETE FROM \"Heroes\" WHERE \"CampaignId\" IS NULL;");

        migrationBuilder.DropIndex(
            name: "IX_Heroes_UserId",
            table: "Heroes");

        migrationBuilder.DropColumn(
            name: "PracticeEdition",
            table: "Heroes");

        migrationBuilder.DropColumn(
            name: "UserId",
            table: "Heroes");

        migrationBuilder.AlterColumn<long>(
            name: "CampaignId",
            table: "Heroes",
            type: "bigint",
            nullable: false,
            defaultValue: 0L,
            oldClrType: typeof(long),
            oldType: "bigint",
            oldNullable: true);
    }
}
