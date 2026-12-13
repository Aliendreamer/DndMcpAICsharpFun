using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DndMcpAICsharpFun.Migrations;

/// <inheritdoc />
public partial class _20261213195343_RemoveEntitiesExtractingStatus : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        // The EntitiesExtracting status no longer exists; park any leftover row at JsonIngested.
        migrationBuilder.Sql("UPDATE \"IngestionRecords\" SET \"Status\" = 'JsonIngested' WHERE \"Status\" = 'EntitiesExtracting';");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        // Intentionally empty: the rewritten rows cannot be told apart from genuine JsonIngested ones.
    }
}
