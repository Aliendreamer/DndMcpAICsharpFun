using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DndMcpAICsharpFun.Migrations;

/// <inheritdoc />
public partial class _20261227125900_ChatGameSystem : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropIndex(
            name: "IX_ChatNotes_UserId_CampaignId_HeroId",
            table: "ChatNotes");

        migrationBuilder.AddColumn<string>(
            name: "GameSystem",
            table: "ChatTurns",
            type: "character varying(16)",
            maxLength: 16,
            nullable: false,
            defaultValue: "Dnd");

        migrationBuilder.AddColumn<string>(
            name: "GameSystem",
            table: "ChatNotes",
            type: "character varying(16)",
            maxLength: 16,
            nullable: false,
            defaultValue: "Dnd");

        migrationBuilder.CreateIndex(
            name: "IX_ChatNotes_UserId_GameSystem_CampaignId_HeroId",
            table: "ChatNotes",
            columns: new[] { "UserId", "GameSystem", "CampaignId", "HeroId" },
            unique: true)
            .Annotation("Npgsql:NullsDistinct", false);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropIndex(
            name: "IX_ChatNotes_UserId_GameSystem_CampaignId_HeroId",
            table: "ChatNotes");

        migrationBuilder.DropColumn(
            name: "GameSystem",
            table: "ChatTurns");

        migrationBuilder.DropColumn(
            name: "GameSystem",
            table: "ChatNotes");

        migrationBuilder.CreateIndex(
            name: "IX_ChatNotes_UserId_CampaignId_HeroId",
            table: "ChatNotes",
            columns: new[] { "UserId", "CampaignId", "HeroId" },
            unique: true)
            .Annotation("Npgsql:NullsDistinct", false);
    }
}
