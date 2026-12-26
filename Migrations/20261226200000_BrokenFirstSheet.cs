using DndMcpAICsharpFun.Infrastructure.Persistence;

using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DndMcpAICsharpFun.Migrations;

/// <summary>
/// The trigger that makes a hero's state reads the sheet in steps of its own. In one statement the planner worked the
/// cast to jsonb out before the CASE that guards it, so a sheet that is no JSON was refused on a fresh connection. Raw SQL
/// only, so the model is as before.
/// </summary>
[DbContext(typeof(AppDbContext))]
[Migration("20261226200000_BrokenFirstSheet")]
public sealed class BrokenFirstSheet : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder) =>
        migrationBuilder.Sql("""
            CREATE OR REPLACE FUNCTION app_hero_state_create() RETURNS trigger LANGUAGE plpgsql SECURITY DEFINER
            SET search_path = public, pg_temp AS $fn$
            DECLARE
                doc jsonb;
                hp integer := 0;
            BEGIN
                IF NEW."CharacterJson" IS JSON OBJECT THEN
                    doc := NEW."CharacterJson"::jsonb;
                    IF jsonb_typeof(doc -> 'CurrentHitPoints') = 'number' THEN
                        hp := LEAST(GREATEST((doc ->> 'CurrentHitPoints')::numeric, 0), 2147483647)::integer;
                    END IF;
                END IF;
                INSERT INTO public."HeroStates" ("HeroId", "CurrentHp", "TempHp", "UsedSlots", "UsedPactSlots", "SpentHitDice",
                                                 "Exhaustion", "UpdatedAt")
                SELECT h."Id", hp, 0, array_fill(0, ARRAY[9]), 0, jsonb_build_object(), 0, now()
                  FROM public."Heroes" h WHERE h."Id" = NEW."HeroId"
                ON CONFLICT ("HeroId") DO NOTHING;
                RETURN NULL;
            END
            $fn$;
            """);

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        // The older app works with this function too.
    }
}