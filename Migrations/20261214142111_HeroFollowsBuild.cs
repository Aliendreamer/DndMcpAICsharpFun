using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DndMcpAICsharpFun.Migrations;

/// <inheritdoc />
public partial class _20261214142111_HeroFollowsBuild : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<DateTimeOffset>(
            name: "PicksSeededAt",
            table: "SeededBuildSlugs",
            type: "timestamp with time zone",
            nullable: true);

        migrationBuilder.AddColumn<int>(
            name: "BuildId",
            table: "Heroes",
            type: "integer",
            nullable: true);

        migrationBuilder.CreateIndex(
            name: "IX_Heroes_BuildId",
            table: "Heroes",
            column: "BuildId");

        migrationBuilder.AddForeignKey(
            name: "FK_Heroes_PopularBuilds_BuildId",
            table: "Heroes",
            column: "BuildId",
            principalTable: "PopularBuilds",
            principalColumn: "Id",
            onDelete: ReferentialAction.SetNull);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropForeignKey(
            name: "FK_Heroes_PopularBuilds_BuildId",
            table: "Heroes");

        migrationBuilder.DropIndex(
            name: "IX_Heroes_BuildId",
            table: "Heroes");

        migrationBuilder.DropColumn(
            name: "PicksSeededAt",
            table: "SeededBuildSlugs");

        migrationBuilder.DropColumn(
            name: "BuildId",
            table: "Heroes");
    }
}
