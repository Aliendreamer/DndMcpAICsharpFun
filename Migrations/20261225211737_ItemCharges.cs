using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace DndMcpAICsharpFun.Migrations;

/// <inheritdoc />
public partial class _20261225211737_ItemCharges : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "ItemCharges",
            columns: table => new
            {
                Id = table.Column<long>(type: "bigint", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                Edition = table.Column<string>(type: "text", nullable: false),
                SourceBook = table.Column<string>(type: "text", nullable: false),
                Name = table.Column<string>(type: "text", nullable: false),
                RuleJson = table.Column<string>(type: "text", nullable: false),
                NeedsAttunement = table.Column<bool>(type: "boolean", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_ItemCharges", x => x.Id);
            });

        migrationBuilder.CreateIndex(
            name: "IX_ItemCharges_SourceBook_Name",
            table: "ItemCharges",
            columns: new[] { "SourceBook", "Name" },
            unique: true);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "ItemCharges");
    }
}
