using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DndMcpAICsharpFun.Migrations;

/// <inheritdoc />
public partial class _20261214191139_BuildAbilityOrder : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<DateTimeOffset>(
            name: "AbilityOrderSeededAt",
            table: "SeededBuildSlugs",
            type: "timestamp with time zone",
            nullable: true);

        migrationBuilder.AddColumn<List<string>>(
            name: "AbilityOrder",
            table: "PopularBuilds",
            type: "text[]",
            nullable: true);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropColumn(
            name: "AbilityOrderSeededAt",
            table: "SeededBuildSlugs");

        migrationBuilder.DropColumn(
            name: "AbilityOrder",
            table: "PopularBuilds");
    }
}
