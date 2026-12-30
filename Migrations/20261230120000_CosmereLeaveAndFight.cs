using DndMcpAICsharpFun.Infrastructure.Persistence;

using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DndMcpAICsharpFun.Migrations;

/// <summary>
/// Rules of Cosmere play. A hero that leaves its campaign leaves that calendar behind: the open short rest and the
/// healed injuries go, and the others no longer heal by days. A hero that dies loses its open short rest. And a running Cosmere fight counts as a fight wherever
/// heroes are swapped, marked or deleted. Raw SQL only, so the model is as before.
/// </summary>
[DbContext(typeof(AppDbContext))]
[Migration("20261230120000_CosmereLeaveAndFight")]
public sealed class CosmereLeaveAndFight : Migration
{
    /// <summary>The functions that ask whether a fight runs, as they were last written.</summary>
    private const string Asking =
        "'app_hero_place_of', 'app_hero_change', 'app_hero_request_answer', 'app_hero_mark', 'app_hero_activate', 'app_hero_keep_dead'";

    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        // A trigger, since a hero leaves by many ways. Deleting a campaign moves its heroes first, so the day is there.
        migrationBuilder.Sql("""
            CREATE FUNCTION app_cosmere_ailments_leave() RETURNS trigger LANGUAGE plpgsql SECURITY DEFINER
            SET search_path = public, pg_temp AS $fn$
            DECLARE
                today integer;
            BEGIN
                SELECT c."Day" INTO today FROM public."Campaigns" c WHERE c."Id" = OLD."CampaignId";
                UPDATE public."CosmereHeroStates" s
                   SET "Play" = s."Play" || jsonb_build_object(
                           'Rest', NULL,
                           'Injuries', COALESCE((
                               SELECT jsonb_agg(x.i || '{"Day": null}'::jsonb ORDER BY x.n)
                                 FROM jsonb_array_elements(s."Play" -> 'Injuries') WITH ORDINALITY AS x(i, n)
                                WHERE NOT COALESCE((x.i ->> 'Day')::integer + (x.i ->> 'Days')::integer <= today, false)),
                               '[]'::jsonb)),
                       "UpdatedAt" = clock_timestamp()
                 WHERE s."HeroId" = NEW."Id" AND s."Play" <> '{}'::jsonb;
                RETURN NULL;
            END
            $fn$;
            """);
        migrationBuilder.Sql("REVOKE ALL ON FUNCTION app_cosmere_ailments_leave() FROM PUBLIC;");
        migrationBuilder.Sql("""
            CREATE TRIGGER "Heroes_cosmere_ailments_leave" AFTER UPDATE OF "CampaignId" ON "Heroes" FOR EACH ROW
            WHEN (OLD."CampaignId" IS NOT NULL AND OLD."CampaignId" IS DISTINCT FROM NEW."CampaignId")
            EXECUTE FUNCTION app_cosmere_ailments_leave();
            """);

        // As a D&D hero's: its helper is free from then on, so a raised hero rolls its rest anew.
        migrationBuilder.Sql("""
            CREATE FUNCTION app_cosmere_rest_ends() RETURNS trigger LANGUAGE plpgsql SECURITY DEFINER
            SET search_path = public, pg_temp AS $fn$
            BEGIN
                UPDATE public."CosmereHeroStates" s
                   SET "Play" = s."Play" || '{"Rest": null}'::jsonb, "UpdatedAt" = clock_timestamp()
                 WHERE s."HeroId" = NEW."Id" AND s."Play" <> '{}'::jsonb;
                RETURN NULL;
            END
            $fn$;
            """);
        migrationBuilder.Sql("REVOKE ALL ON FUNCTION app_cosmere_rest_ends() FROM PUBLIC;");
        migrationBuilder.Sql("""
            CREATE TRIGGER "Heroes_cosmere_rest_ends" AFTER UPDATE OF "Standing" ON "Heroes" FOR EACH ROW
            WHEN (OLD."Standing" <> 'Dead' AND NEW."Standing" = 'Dead') EXECUTE FUNCTION app_cosmere_rest_ends();
            """);

        migrationBuilder.Sql("""
            CREATE FUNCTION app_campaign_fighting(cid bigint) RETURNS boolean LANGUAGE sql STABLE SECURITY DEFINER
            SET search_path = public, pg_temp AS $fn$
                SELECT EXISTS (SELECT 1 FROM public."Combats" c WHERE c."CampaignId" = cid AND c."Status" = 'Active')
                    OR EXISTS (SELECT 1 FROM public."CosmereFights" f WHERE f."CampaignId" = cid AND f."EndedAt" IS NULL)
            $fn$;
            """);
        migrationBuilder.Sql("REVOKE ALL ON FUNCTION app_campaign_fighting(bigint) FROM PUBLIC;");

        // Each keeps its body and grants; only the question "does a fight run" is asked of both games.
        migrationBuilder.Sql($"""
            DO $do$
            DECLARE
                fn record;
                changed text;
                done integer := 0;
            BEGIN
                FOR fn IN SELECT p.proname, pg_get_functiondef(p.oid) AS body FROM pg_proc p
                           WHERE p.pronamespace = 'public'::regnamespace AND p.proname IN ({Asking}) LOOP
                    changed := regexp_replace(fn.body,
                        'EXISTS \(\s*SELECT 1 FROM public\."Combats" c\s+WHERE c\."CampaignId" = ([A-Za-z_."]+) AND c\."Status" = ''Active''\)',
                        'public.app_campaign_fighting(\1)', 'g');
                    IF changed = fn.body THEN
                        RAISE EXCEPTION 'No fight check found in %', fn.proname;
                    END IF;
                    EXECUTE changed;
                    done := done + 1;
                END LOOP;
                IF done <> 6 THEN
                    RAISE EXCEPTION 'Expected 6 functions that ask about a fight, found %', done;
                END IF;
            END
            $do$;
            """);

        // As for a D&D fight: a start waits for a change of hero in the campaign, and holds the next one off.
        migrationBuilder.Sql("""
            CREATE TRIGGER "CosmereFights_lock_campaign" BEFORE INSERT ON "CosmereFights"
            FOR EACH ROW EXECUTE FUNCTION app_fight_lock();
            """);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.Sql("""DROP TRIGGER "CosmereFights_lock_campaign" ON "CosmereFights";""");
        migrationBuilder.Sql("""DROP TRIGGER "Heroes_cosmere_ailments_leave" ON "Heroes";""");
        migrationBuilder.Sql("DROP FUNCTION app_cosmere_ailments_leave();");
        migrationBuilder.Sql("""DROP TRIGGER "Heroes_cosmere_rest_ends" ON "Heroes";""");
        migrationBuilder.Sql("DROP FUNCTION app_cosmere_rest_ends();");
        // app_campaign_fighting stays: the six functions call it, and for D&D campaigns it answers as their old check did.
    }
}
