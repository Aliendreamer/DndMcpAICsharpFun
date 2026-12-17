using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

using DndMcpAICsharpFun.Infrastructure.Persistence;

#nullable disable

namespace DndMcpAICsharpFun.Migrations;

/// <summary>
/// The schema Akka.Persistence.Sql journals and snapshots into. Akka makes its own tables (<c>autoInitialize</c>) as the
/// runtime login, so that login gets USAGE and CREATE here, on the owner login. No row-level security: nothing in
/// this schema is user data a page reads; actors read it. No EF entity lives here.
/// </summary>
[DbContext(typeof(AppDbContext))]
[Migration("20261217090000_AddAkkaSchema")]
public partial class _20261217090000_AddAkkaSchema : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.Sql("""
            CREATE SCHEMA IF NOT EXISTS akka;
            GRANT USAGE, CREATE ON SCHEMA akka TO dnd_app;
            """);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.Sql("DROP SCHEMA IF EXISTS akka CASCADE;");
    }
}