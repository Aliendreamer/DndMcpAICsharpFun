using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DndMcpAICsharpFun.Migrations;

/// <summary>
/// A hero that is a fighter in a running fight gets no new version, no change of its spell loadouts, and is not deleted,
/// whoever asks. What a fight uses up is on <c>HeroStates</c> and stays open. Cascades and system mode pass.
/// </summary>
public partial class _20261225102434_FightLocksHero : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.Sql("""
            CREATE FUNCTION app_hero_fight_guard() RETURNS trigger LANGUAGE plpgsql SECURITY DEFINER
            SET search_path = public, pg_temp AS $fn$
            DECLARE
                hid bigint;
            BEGIN
                IF pg_trigger_depth() = 1 AND NOT public.app_is_system() THEN
                    IF TG_TABLE_NAME = 'Heroes' THEN
                        hid := OLD."Id";
                        -- The lock a new fight takes too, before the hero's own rows.
                        IF OLD."CampaignId" IS NOT NULL THEN
                            PERFORM pg_advisory_xact_lock(7007, OLD."CampaignId"::integer);
                        END IF;
                    ELSE
                        IF TG_OP = 'DELETE' THEN hid := OLD."HeroId"; ELSE hid := NEW."HeroId"; END IF;
                        -- Joining a fight takes this row too, so the answer below holds until the end.
                        PERFORM 1 FROM public."HeroStates" WHERE "HeroId" = hid FOR UPDATE;
                    END IF;
                    -- Answers only to who may see the hero; row-level security refuses everyone else.
                    IF public.app_hero_in_fight(hid) THEN
                        RAISE EXCEPTION 'A hero in a running fight is not changed from outside it'
                            USING ERRCODE = '42501', CONSTRAINT = 'Hero_in_fight';
                    END IF;
                END IF;
                IF TG_OP = 'DELETE' THEN RETURN OLD; END IF;
                RETURN NEW;
            END
            $fn$;
            """);
        migrationBuilder.Sql("REVOKE ALL ON FUNCTION app_hero_fight_guard() FROM PUBLIC;");
        migrationBuilder.Sql("""
            CREATE TRIGGER "HeroSnapshots_fight_guard" BEFORE INSERT OR UPDATE ON "HeroSnapshots"
            FOR EACH ROW EXECUTE FUNCTION app_hero_fight_guard();
            """);
        migrationBuilder.Sql("""
            CREATE TRIGGER "HeroSpellLoadouts_fight_guard" BEFORE INSERT OR UPDATE OR DELETE ON "HeroSpellLoadouts"
            FOR EACH ROW EXECUTE FUNCTION app_hero_fight_guard();
            """);
        // Named to come after Heroes_keep_dead, which has its own answer for a dead hero.
        migrationBuilder.Sql("""
            CREATE TRIGGER "Heroes_stay_in_fight" BEFORE DELETE ON "Heroes"
            FOR EACH ROW EXECUTE FUNCTION app_hero_fight_guard();
            """);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.Sql("""DROP TRIGGER "Heroes_stay_in_fight" ON "Heroes";""");
        migrationBuilder.Sql("""DROP TRIGGER "HeroSpellLoadouts_fight_guard" ON "HeroSpellLoadouts";""");
        migrationBuilder.Sql("""DROP TRIGGER "HeroSnapshots_fight_guard" ON "HeroSnapshots";""");
        migrationBuilder.Sql("DROP FUNCTION app_hero_fight_guard();");
    }
}