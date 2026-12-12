using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace DndMcpAICsharpFun.Migrations;

/// <inheritdoc />
public partial class _20261212080235_PopularBuilds : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "PopularBuilds",
            columns: table => new
            {
                Id = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                Slug = table.Column<string>(type: "character varying(60)", maxLength: 60, nullable: false),
                Name = table.Column<string>(type: "text", nullable: false),
                Edition = table.Column<string>(type: "character varying(4)", maxLength: 4, nullable: false),
                Classes = table.Column<List<string>>(type: "text[]", nullable: false),
                Tags = table.Column<List<string>>(type: "text[]", nullable: false),
                Summary = table.Column<string>(type: "text", nullable: false),
                HowItWorks = table.Column<string>(type: "text", nullable: false),
                SourceTitle = table.Column<string>(type: "text", nullable: false),
                SourceUrl = table.Column<string>(type: "text", nullable: false),
                Progression = table.Column<string>(type: "text", nullable: false),
                CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                UpdatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_PopularBuilds", x => x.Id);
            });

        migrationBuilder.CreateIndex(
            name: "IX_PopularBuilds_Slug",
            table: "PopularBuilds",
            column: "Slug",
            unique: true);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "PopularBuilds");
    }
}
