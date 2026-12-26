using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DndMcpAICsharpFun.Migrations;

/// <summary>
/// What a fight's rounds hold. No new grants or policies: <c>dnd_app</c> has its rights on the whole table, and only the
/// Owner, Co-DMs and admins read a row of <c>Combats</c>.
/// </summary>
public partial class _20261226060610_FightRounds : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<bool>(
            name: "FromStory",
            table: "Combats",
            type: "boolean",
            nullable: false,
            defaultValue: false);

        migrationBuilder.AddColumn<string>(
            name: "LinesJson",
            table: "Combats",
            type: "text",
            nullable: true);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropColumn(
            name: "FromStory",
            table: "Combats");

        migrationBuilder.DropColumn(
            name: "LinesJson",
            table: "Combats");
    }
}
