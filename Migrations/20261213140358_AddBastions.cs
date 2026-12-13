using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace DndMcpAICsharpFun.Migrations;

/// <inheritdoc />
public partial class _20261213140358_AddBastions : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<bool>(
            name: "UsesBastions",
            table: "Campaigns",
            type: "boolean",
            nullable: false,
            defaultValue: false);

        migrationBuilder.CreateTable(
            name: "Bastions",
            columns: table => new
            {
                Id = table.Column<long>(type: "bigint", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                UserId = table.Column<long>(type: "bigint", nullable: false),
                Name = table.Column<string>(type: "text", nullable: false),
                CampaignId = table.Column<long>(type: "bigint", nullable: true),
                FunLevel = table.Column<int>(type: "integer", nullable: false),
                FunTicks = table.Column<string>(type: "jsonb", nullable: false),
                TurnDays = table.Column<int>(type: "integer", nullable: false),
                Day = table.Column<int>(type: "integer", nullable: false),
                Layout = table.Column<string>(type: "jsonb", nullable: false),
                Stores = table.Column<string>(type: "jsonb", nullable: false),
                StoreGold = table.Column<int>(type: "integer", nullable: false),
                CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Bastions", x => x.Id);
                table.ForeignKey(
                    name: "FK_Bastions_Campaigns_CampaignId",
                    column: x => x.CampaignId,
                    principalTable: "Campaigns",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.SetNull);
            });

        migrationBuilder.CreateTable(
            name: "BastionHeroes",
            columns: table => new
            {
                BastionId = table.Column<long>(type: "bigint", nullable: false),
                HeroId = table.Column<long>(type: "bigint", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_BastionHeroes", x => new { x.BastionId, x.HeroId });
                table.ForeignKey(
                    name: "FK_BastionHeroes_Bastions_BastionId",
                    column: x => x.BastionId,
                    principalTable: "Bastions",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_BastionHeroes_Heroes_HeroId",
                    column: x => x.HeroId,
                    principalTable: "Heroes",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "BastionTurns",
            columns: table => new
            {
                Id = table.Column<long>(type: "bigint", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                BastionId = table.Column<long>(type: "bigint", nullable: false),
                Number = table.Column<int>(type: "integer", nullable: false),
                Day = table.Column<int>(type: "integer", nullable: false),
                Record = table.Column<string>(type: "jsonb", nullable: false),
                CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_BastionTurns", x => x.Id);
                table.ForeignKey(
                    name: "FK_BastionTurns_Bastions_BastionId",
                    column: x => x.BastionId,
                    principalTable: "Bastions",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateIndex(
            name: "IX_BastionHeroes_HeroId",
            table: "BastionHeroes",
            column: "HeroId");

        migrationBuilder.CreateIndex(
            name: "IX_Bastions_CampaignId",
            table: "Bastions",
            column: "CampaignId");

        migrationBuilder.CreateIndex(
            name: "IX_Bastions_UserId",
            table: "Bastions",
            column: "UserId");

        migrationBuilder.CreateIndex(
            name: "IX_BastionTurns_BastionId_Number",
            table: "BastionTurns",
            columns: new[] { "BastionId", "Number" },
            unique: true);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "BastionHeroes");

        migrationBuilder.DropTable(
            name: "BastionTurns");

        migrationBuilder.DropTable(
            name: "Bastions");

        migrationBuilder.DropColumn(
            name: "UsesBastions",
            table: "Campaigns");
    }
}
