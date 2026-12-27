using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DndMcpAICsharpFun.Migrations;

/// <inheritdoc />
public partial class _20261227165542_BookWorld : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<string>(
            name: "World",
            table: "IngestionRecords",
            type: "character varying(16)",
            maxLength: 16,
            nullable: true);

        // The Cosmere books already there keep the world their title gave them until now.
        migrationBuilder.Sql("""
            UPDATE "IngestionRecords" SET "World" = CASE
                WHEN ltrim("DisplayName") ILIKE 'Stormlight%' THEN 'Stormlight'
                WHEN ltrim("DisplayName") ILIKE 'Mistborn%' THEN 'Mistborn'
                ELSE 'Several' END
            WHERE "GameSystem" = 'Cosmere';
            """);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropColumn(
            name: "World",
            table: "IngestionRecords");
    }
}
