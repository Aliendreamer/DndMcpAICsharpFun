using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DndMcpAICsharpFun.Migrations;

/// <inheritdoc />
public partial class _20261213201055_RemoveUnreachableEntityStatuses : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        // EntitiesExtracted and EntitiesFailed no longer exist (only the removed LLM extraction set them);
        // park any leftover row at JsonIngested.
        migrationBuilder.Sql("UPDATE \"IngestionRecords\" SET \"Status\" = 'JsonIngested' WHERE \"Status\" IN ('EntitiesExtracted','EntitiesFailed');");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        // Intentionally empty: the rewritten rows cannot be told apart from genuine JsonIngested ones.
    }
}
