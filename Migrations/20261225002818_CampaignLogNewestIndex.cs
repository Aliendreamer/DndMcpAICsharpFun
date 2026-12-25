using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DndMcpAICsharpFun.Migrations;

/// <summary>A campaign's newest log entries and rolls are read in the index's order, so the read stops at its limit.</summary>
public partial class _20261225002818_CampaignLogNewestIndex : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropIndex(
            name: "IX_CampaignLogEntries_CampaignId_UserId_CreatedAt",
            table: "CampaignLogEntries");

        migrationBuilder.CreateIndex(
            name: "IX_CampaignLogEntries_CampaignId_CreatedAt_Id",
            table: "CampaignLogEntries",
            columns: new[] { "CampaignId", "CreatedAt", "Id" },
            descending: new[] { false, true, true });
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropIndex(
            name: "IX_CampaignLogEntries_CampaignId_CreatedAt_Id",
            table: "CampaignLogEntries");

        migrationBuilder.CreateIndex(
            name: "IX_CampaignLogEntries_CampaignId_UserId_CreatedAt",
            table: "CampaignLogEntries",
            columns: new[] { "CampaignId", "UserId", "CreatedAt" });
    }
}