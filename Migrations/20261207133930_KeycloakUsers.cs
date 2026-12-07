using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DndMcpAICsharpFun.Migrations;

/// <inheritdoc />
public partial class KeycloakUsers : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        // Fresh start: identity moves to Keycloak, so every user-owned row (which hangs off a local user id that
        // no longer maps to anyone) is discarded. Reference data (IngestionRecords, Bm25*, StructuredTables*,
        // ChoiceSetRows) is untouched.
        migrationBuilder.Sql(
            "TRUNCATE TABLE \"Campaigns\", \"CampaignLogEntries\", \"ChatNotes\", \"ChatTurns\", \"Combatants\", \"Combats\", " +
            "\"Heroes\", \"HeroSnapshots\", \"McpApiKeys\", \"Notes\", \"Users\" RESTART IDENTITY CASCADE;");

        migrationBuilder.DropIndex(
            name: "IX_Users_Username",
            table: "Users");

        migrationBuilder.DropColumn(
            name: "IsAdmin",
            table: "Users");

        migrationBuilder.DropColumn(
            name: "PasswordHash",
            table: "Users");

        migrationBuilder.AddColumn<string>(
            name: "Email",
            table: "Users",
            type: "character varying(320)",
            maxLength: 320,
            nullable: true);

        migrationBuilder.AddColumn<string>(
            name: "KeycloakSubject",
            table: "Users",
            type: "character varying(64)",
            maxLength: 64,
            nullable: true);

        migrationBuilder.CreateIndex(
            name: "IX_Users_KeycloakSubject",
            table: "Users",
            column: "KeycloakSubject",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_Users_Username",
            table: "Users",
            column: "Username");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        // Lossy: the truncated users are not restored, and re-creating the UNIQUE IX_Users_Username index
        // below fails if two Keycloak users share a username.
        migrationBuilder.DropIndex(
            name: "IX_Users_KeycloakSubject",
            table: "Users");

        migrationBuilder.DropIndex(
            name: "IX_Users_Username",
            table: "Users");

        migrationBuilder.DropColumn(
            name: "Email",
            table: "Users");

        migrationBuilder.DropColumn(
            name: "KeycloakSubject",
            table: "Users");

        migrationBuilder.AddColumn<bool>(
            name: "IsAdmin",
            table: "Users",
            type: "boolean",
            nullable: false,
            defaultValue: false);

        migrationBuilder.AddColumn<string>(
            name: "PasswordHash",
            table: "Users",
            type: "text",
            nullable: false,
            defaultValue: "");

        migrationBuilder.CreateIndex(
            name: "IX_Users_Username",
            table: "Users",
            column: "Username",
            unique: true);
    }
}
