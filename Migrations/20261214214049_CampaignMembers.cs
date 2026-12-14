using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DndMcpAICsharpFun.Migrations;

/// <inheritdoc />
public partial class _20261214214049_CampaignMembers : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<string>(
            name: "Visibility",
            table: "Notes",
            type: "character varying(16)",
            maxLength: 16,
            nullable: false,
            defaultValue: "Dms");

        migrationBuilder.AddColumn<DateTime>(
            name: "ArchivedAt",
            table: "Campaigns",
            type: "timestamp with time zone",
            nullable: true);

        migrationBuilder.AddColumn<bool>(
            name: "IsPublic",
            table: "Campaigns",
            type: "boolean",
            nullable: false,
            defaultValue: false);

        migrationBuilder.CreateTable(
            name: "CampaignMembers",
            columns: table => new
            {
                CampaignId = table.Column<long>(type: "bigint", nullable: false),
                UserId = table.Column<long>(type: "bigint", nullable: false),
                Role = table.Column<string>(type: "character varying(16)", maxLength: 16, nullable: false),
                Status = table.Column<string>(type: "character varying(16)", maxLength: 16, nullable: false),
                InvitedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                RespondedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_CampaignMembers", x => new { x.CampaignId, x.UserId });
                table.ForeignKey(
                    name: "FK_CampaignMembers_Campaigns_CampaignId",
                    column: x => x.CampaignId,
                    principalTable: "Campaigns",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateIndex(
            name: "IX_CampaignMembers_UserId",
            table: "CampaignMembers",
            column: "UserId");

        // Every existing campaign gets exactly one accepted Owner row (the creator). Existing notes keep the
        // DMs visibility the column default gave them.
        migrationBuilder.Sql("""
            INSERT INTO "CampaignMembers" ("CampaignId","UserId","Role","Status","InvitedAt","RespondedAt")
            SELECT "Id","UserId",'Owner','Accepted',"CreatedAt","CreatedAt" FROM "Campaigns"
            """);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "CampaignMembers");

        migrationBuilder.DropColumn(
            name: "Visibility",
            table: "Notes");

        migrationBuilder.DropColumn(
            name: "ArchivedAt",
            table: "Campaigns");

        migrationBuilder.DropColumn(
            name: "IsPublic",
            table: "Campaigns");
    }
}
