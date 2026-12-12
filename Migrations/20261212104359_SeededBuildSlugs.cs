using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DndMcpAICsharpFun.Migrations;

/// <inheritdoc />
public partial class _20261212104359_SeededBuildSlugs : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "SeededBuildSlugs",
            columns: table => new
            {
                Slug = table.Column<string>(type: "character varying(60)", maxLength: 60, nullable: false),
                SeededAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_SeededBuildSlugs", x => x.Slug);
            });

        // Builds already on a live database were seeded (or are hand-made): count them as seeded.
        migrationBuilder.Sql("""
            INSERT INTO "SeededBuildSlugs" ("Slug", "SeededAt")
            SELECT "Slug", now() FROM "PopularBuilds";
            """);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "SeededBuildSlugs");
    }
}
