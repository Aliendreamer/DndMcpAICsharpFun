using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DndMcpAICsharpFun.Migrations;

/// <summary>Used feature counters and own counters on <c>HeroStates</c>. The database defaults cover the rows there are
/// and the trigger that makes a hero's first row, which names no such column.</summary>
public partial class _20261224061407_HeroFeatureUses : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<string>(
            name: "OwnCounters",
            table: "HeroStates",
            type: "jsonb",
            nullable: false,
            defaultValueSql: "'[]'::jsonb");

        migrationBuilder.AddColumn<string>(
            name: "UsedFeatures",
            table: "HeroStates",
            type: "jsonb",
            nullable: false,
            defaultValueSql: "'{}'::jsonb");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropColumn(
            name: "OwnCounters",
            table: "HeroStates");

        migrationBuilder.DropColumn(
            name: "UsedFeatures",
            table: "HeroStates");
    }
}
