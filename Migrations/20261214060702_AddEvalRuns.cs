using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace DndMcpAICsharpFun.Migrations;

/// <inheritdoc />
public partial class _20261214060702_AddEvalRuns : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "EvalRuns",
            columns: table => new
            {
                Id = table.Column<long>(type: "bigint", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                Set = table.Column<string>(type: "character varying(16)", maxLength: 16, nullable: false),
                Source = table.Column<string>(type: "character varying(16)", maxLength: 16, nullable: false),
                Status = table.Column<string>(type: "character varying(16)", maxLength: 16, nullable: false),
                Model = table.Column<string>(type: "text", nullable: false),
                StartedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                FinishedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                Passed = table.Column<int>(type: "integer", nullable: false),
                Total = table.Column<int>(type: "integer", nullable: false),
                InfraErrors = table.Column<int>(type: "integer", nullable: false),
                StartedByUserId = table.Column<long>(type: "bigint", nullable: true),
                ReportFileName = table.Column<string>(type: "text", nullable: true),
                CaseSetHash = table.Column<string>(type: "text", nullable: true),
                Error = table.Column<string>(type: "text", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_EvalRuns", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "EvalCaseResults",
            columns: table => new
            {
                Id = table.Column<long>(type: "bigint", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                RunId = table.Column<long>(type: "bigint", nullable: false),
                CaseId = table.Column<string>(type: "text", nullable: false),
                Category = table.Column<string>(type: "text", nullable: false),
                Tag = table.Column<string>(type: "text", nullable: false),
                Passed = table.Column<bool>(type: "boolean", nullable: false),
                Outcomes = table.Column<string>(type: "jsonb", nullable: false),
                Detail = table.Column<string>(type: "jsonb", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_EvalCaseResults", x => x.Id);
                table.ForeignKey(
                    name: "FK_EvalCaseResults_EvalRuns_RunId",
                    column: x => x.RunId,
                    principalTable: "EvalRuns",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateIndex(
            name: "IX_EvalCaseResults_RunId",
            table: "EvalCaseResults",
            column: "RunId");

        migrationBuilder.CreateIndex(
            name: "IX_EvalRuns_ReportFileName",
            table: "EvalRuns",
            column: "ReportFileName",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_EvalRuns_Set_StartedAt",
            table: "EvalRuns",
            columns: new[] { "Set", "StartedAt" });
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "EvalCaseResults");

        migrationBuilder.DropTable(
            name: "EvalRuns");
    }
}
