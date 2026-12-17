using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DndMcpAICsharpFun.Migrations;

/// <inheritdoc />
public partial class _20261217142145_FightPlayerFields : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<bool>(
            name: "FirstTurnPassed",
            table: "Combats",
            type: "boolean",
            nullable: false,
            defaultValue: false);

        // A fight already running has passed its first turn when it is past round 1 or has a current turn.
        migrationBuilder.Sql("""
            UPDATE "Combats" SET "FirstTurnPassed" = TRUE
            WHERE "Status" = 'Active' AND ("Round" > 1 OR "CurrentTurnCombatantId" IS NOT NULL);
            """);

        migrationBuilder.AddColumn<bool>(
            name: "ShowAllToPlayers",
            table: "Combats",
            type: "boolean",
            nullable: false,
            defaultValue: false);

        migrationBuilder.AddColumn<bool>(
            name: "Hidden",
            table: "Combatants",
            type: "boolean",
            nullable: false,
            defaultValue: false);

        migrationBuilder.AddColumn<string>(
            name: "PlayerName",
            table: "Combatants",
            type: "character varying(100)",
            maxLength: 100,
            nullable: true);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropColumn(
            name: "FirstTurnPassed",
            table: "Combats");

        migrationBuilder.DropColumn(
            name: "ShowAllToPlayers",
            table: "Combats");

        migrationBuilder.DropColumn(
            name: "Hidden",
            table: "Combatants");

        migrationBuilder.DropColumn(
            name: "PlayerName",
            table: "Combatants");
    }
}
