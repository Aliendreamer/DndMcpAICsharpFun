using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DndMcpAICsharpFun.Migrations;

/// <inheritdoc />
public partial class _20261225092219_CarriedWeightCoins : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<int>(
            name: "Coins_Copper",
            table: "HeroStates",
            type: "integer",
            nullable: false,
            defaultValue: 0);

        migrationBuilder.AddColumn<int>(
            name: "Coins_Electrum",
            table: "HeroStates",
            type: "integer",
            nullable: false,
            defaultValue: 0);

        migrationBuilder.AddColumn<int>(
            name: "Coins_Gold",
            table: "HeroStates",
            type: "integer",
            nullable: false,
            defaultValue: 0);

        migrationBuilder.AddColumn<int>(
            name: "Coins_Platinum",
            table: "HeroStates",
            type: "integer",
            nullable: false,
            defaultValue: 0);

        migrationBuilder.AddColumn<int>(
            name: "Coins_Silver",
            table: "HeroStates",
            type: "integer",
            nullable: false,
            defaultValue: 0);

        migrationBuilder.AddColumn<bool>(
            name: "UsesEncumbrance",
            table: "Campaigns",
            type: "boolean",
            nullable: false,
            defaultValue: false);

        migrationBuilder.AddCheckConstraint(
            name: "CK_HeroStates_Coins",
            table: "HeroStates",
            sql: "\"Coins_Copper\" BETWEEN 0 AND 1000000 AND \"Coins_Silver\" BETWEEN 0 AND 1000000 AND \"Coins_Electrum\" BETWEEN 0 AND 1000000 AND \"Coins_Gold\" BETWEEN 0 AND 1000000 AND \"Coins_Platinum\" BETWEEN 0 AND 1000000");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropCheckConstraint(
            name: "CK_HeroStates_Coins",
            table: "HeroStates");

        migrationBuilder.DropColumn(
            name: "Coins_Copper",
            table: "HeroStates");

        migrationBuilder.DropColumn(
            name: "Coins_Electrum",
            table: "HeroStates");

        migrationBuilder.DropColumn(
            name: "Coins_Gold",
            table: "HeroStates");

        migrationBuilder.DropColumn(
            name: "Coins_Platinum",
            table: "HeroStates");

        migrationBuilder.DropColumn(
            name: "Coins_Silver",
            table: "HeroStates");

        migrationBuilder.DropColumn(
            name: "UsesEncumbrance",
            table: "Campaigns");
    }
}
