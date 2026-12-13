using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DndMcpAICsharpFun.Migrations;

/// <inheritdoc />
public partial class _20261213233648_BookLastAction : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<string>(
            name: "LastAction",
            table: "IngestionRecords",
            type: "character varying(32)",
            maxLength: 32,
            nullable: true);

        migrationBuilder.AddColumn<DateTime>(
            name: "LastActionAt",
            table: "IngestionRecords",
            type: "timestamp with time zone",
            nullable: true);

        migrationBuilder.AddColumn<string>(
            name: "LastActionMessage",
            table: "IngestionRecords",
            type: "text",
            nullable: true);

        migrationBuilder.AddColumn<bool>(
            name: "LastActionOk",
            table: "IngestionRecords",
            type: "boolean",
            nullable: true);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropColumn(
            name: "LastAction",
            table: "IngestionRecords");

        migrationBuilder.DropColumn(
            name: "LastActionAt",
            table: "IngestionRecords");

        migrationBuilder.DropColumn(
            name: "LastActionMessage",
            table: "IngestionRecords");

        migrationBuilder.DropColumn(
            name: "LastActionOk",
            table: "IngestionRecords");
    }
}
