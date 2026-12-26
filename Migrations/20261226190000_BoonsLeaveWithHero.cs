using DndMcpAICsharpFun.Infrastructure.Persistence;

using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DndMcpAICsharpFun.Migrations;

/// <summary>
/// A hero that leaves its campaign keeps no boon: there is no day to count. A trigger, since a hero leaves by many ways
/// (moved, released, its player gone, the campaign deleted). Raw SQL only, so the model is as before.
/// </summary>
[DbContext(typeof(AppDbContext))]
[Migration("20261226190000_BoonsLeaveWithHero")]
public sealed class BoonsLeaveWithHero : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.Sql("SET LOCAL lock_timeout = '3s';");
        migrationBuilder.Sql("""
            CREATE FUNCTION app_boons_leave_with_hero() RETURNS trigger
            LANGUAGE plpgsql SECURITY DEFINER SET search_path = public, pg_temp AS $fn$
            BEGIN
                UPDATE public."HeroStates" SET "Boons" = '[]'::jsonb, "UpdatedAt" = clock_timestamp()
                 WHERE "HeroId" = NEW."Id" AND "Boons" <> '[]'::jsonb;
                RETURN NULL;
            END
            $fn$;
            """);
        migrationBuilder.Sql("""
            CREATE TRIGGER "Heroes_boons_leave" AFTER UPDATE OF "CampaignId" ON "Heroes" FOR EACH ROW
            WHEN (OLD."CampaignId" IS DISTINCT FROM NEW."CampaignId") EXECUTE FUNCTION app_boons_leave_with_hero();
            """);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.Sql("""DROP TRIGGER "Heroes_boons_leave" ON "Heroes";""");
        migrationBuilder.Sql("DROP FUNCTION app_boons_leave_with_hero();");
    }
}