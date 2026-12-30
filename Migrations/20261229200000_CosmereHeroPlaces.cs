using DndMcpAICsharpFun.Infrastructure.Persistence;

using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DndMcpAICsharpFun.Migrations;

/// <summary>
/// The functions about who plays which hero, for the heroes of both games: a hero fits a campaign of its game, world, era
/// and edition, a request shows a Cosmere hero's path and level, and a raised one has some health. Raw SQL only, so the
/// model is as before.
/// </summary>
[DbContext(typeof(AppDbContext))]
[Migration("20261229200000_CosmereHeroPlaces")]
public sealed class CosmereHeroPlaces : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.Sql("""
            CREATE OR REPLACE FUNCTION app_hero_usable(cid bigint, uid bigint, hid bigint) RETURNS boolean LANGUAGE sql STABLE SECURITY DEFINER
            SET search_path = public, pg_temp AS $fn$
                SELECT EXISTS (
                    SELECT 1 FROM public."Heroes" h
                     WHERE h."Id" = hid AND h."UserId" = uid
                       AND ((h."CampaignId" IS NULL AND EXISTS (
                                SELECT 1 FROM public."Campaigns" c WHERE c."Id" = cid
                                   AND (c."Game", c."World", c."Era", c."Edition")
                                       IS NOT DISTINCT FROM (h."Game", h."World", h."Era", h."PracticeEdition")))
                            OR (h."CampaignId" = cid AND h."Standing" = 'Former')))
            $fn$;
            """);

        migrationBuilder.Sql("""
            CREATE OR REPLACE FUNCTION app_hero_change(cid bigint, hid bigint) RETURNS text LANGUAGE plpgsql SECURITY DEFINER
            SET search_path = public, pg_temp AS $fn$
            DECLARE
                caller bigint := public.app_user_id();
                place text;
                hero record;
            BEGIN
                IF caller IS NULL OR public.app_campaign_archived(cid) OR NOT public.app_session_plays(cid, caller) THEN
                    RETURN 'NotAllowed';
                END IF;
                PERFORM pg_advisory_xact_lock(7007, cid::integer);
                PERFORM pg_advisory_xact_lock(7006, caller::integer);

                SELECT h."UserId" AS user_id, h."CampaignId" AS campaign_id INTO hero FROM public."Heroes" h WHERE h."Id" = hid;
                IF NOT FOUND THEN RETURN 'Gone'; END IF;
                IF hero.user_id <> caller THEN RETURN 'NotAllowed'; END IF;
                IF NOT public.app_hero_usable(cid, caller, hid) THEN
                    -- An own hero in no campaign can only be of other rules than this campaign's.
                    RETURN CASE WHEN hero.campaign_id IS NULL THEN 'EditionMismatch' ELSE 'NotAllowed' END;
                END IF;

                place := public.app_hero_place_of(cid, caller);
                -- The role may have gone while this waited for the lock.
                IF place = 'None' THEN RETURN 'NotAllowed'; END IF;
                -- The place already says that a fight runs; asked again here, the fight may have ended in between.
                IF place = 'AfterFight' OR (place = 'Taken' AND EXISTS (
                    SELECT 1 FROM public."Combats" c WHERE c."CampaignId" = cid AND c."Status" = 'Active')) THEN
                    RETURN 'InFight';
                END IF;
                IF COALESCE(public.app_campaign_role(cid), '') IN ('Owner','CoDm') OR place = 'Free' THEN
                    PERFORM public.app_hero_put_active(cid, hid);
                    RETURN 'Changed';
                END IF;

                INSERT INTO public."HeroRequests" ("CampaignId", "UserId", "HeroId", "State", "CreatedAt")
                VALUES (cid, caller, hid, 'Open', clock_timestamp())
                ON CONFLICT ("CampaignId", "UserId")
                DO UPDATE SET "HeroId" = excluded."HeroId", "State" = 'Open', "CreatedAt" = excluded."CreatedAt";
                RETURN 'Asked';
            END
            $fn$;
            """);

        // A Cosmere hero's starting path and level stand where a D&D hero's classes do.
        migrationBuilder.Sql("""
            CREATE OR REPLACE FUNCTION app_hero_requests(cid bigint) RETURNS TABLE (
                user_id bigint, hero_id bigint, name text, created_at timestamptz, classes text, level integer)
            LANGUAGE sql STABLE SECURITY DEFINER SET search_path = public, pg_temp AS $fn$
                SELECT r."UserId", r."HeroId", h."Name"::text, r."CreatedAt",
                       CASE WHEN h."Game" = 'Cosmere' THEN
                                CASE WHEN COALESCE(k."Sheet" ->> 'StartingPath', '') <> '' THEN jsonb_build_array(
                                    jsonb_build_object('Class', k."Sheet" ->> 'StartingPath', 'Level', k."Level"))::text END
                            WHEN s."CharacterJson" IS JSON OBJECT THEN (s."CharacterJson"::jsonb -> 'Classes')::text END,
                       COALESCE(s."Level", k."Level", 0)
                  FROM public."HeroRequests" r
                  JOIN public."Heroes" h ON h."Id" = r."HeroId"
                  LEFT JOIN LATERAL (SELECT x."CharacterJson", x."Level" FROM public."HeroSnapshots" x
                                      WHERE x."HeroId" = h."Id"
                                      ORDER BY x."CreatedAt" DESC, x."Id" DESC LIMIT 1) s ON true
                  LEFT JOIN LATERAL (SELECT x."Sheet", x."Level" FROM public."CosmereSheets" x
                                      WHERE x."HeroId" = h."Id" ORDER BY x."Id" DESC LIMIT 1) k ON true
                 WHERE r."CampaignId" = cid AND r."State" = 'Open'
                   AND public.app_user_id() IS NOT NULL AND NOT public.app_campaign_archived(cid)
                   AND COALESCE(public.app_campaign_role(cid), '') IN ('Owner','CoDm')
                   AND public.app_hero_usable(cid, r."UserId", r."HeroId")
            $fn$;
            """);

        migrationBuilder.Sql("""
            CREATE OR REPLACE FUNCTION app_hero_mark(hid bigint, alive boolean) RETURNS text LANGUAGE plpgsql SECURITY DEFINER
            SET search_path = public, pg_temp AS $fn$
            DECLARE
                cid bigint;
                owner_id bigint;
                was text;
                becomes text;
            BEGIN
                SELECT h."CampaignId", h."UserId" INTO cid, owner_id FROM public."Heroes" h WHERE h."Id" = hid;
                IF public.app_user_id() IS NULL OR alive IS NULL OR cid IS NULL OR public.app_campaign_archived(cid)
                   OR NOT COALESCE(public.app_campaign_role(cid), '') IN ('Owner','CoDm') THEN
                    RETURN 'NotAllowed';
                END IF;
                PERFORM pg_advisory_xact_lock(7007, cid::integer);
                PERFORM pg_advisory_xact_lock(7006, owner_id::integer);

                SELECT h."Standing" INTO was FROM public."Heroes" h WHERE h."Id" = hid AND h."CampaignId" = cid;
                IF NOT FOUND THEN RETURN 'Gone'; END IF;
                IF EXISTS (SELECT 1 FROM public."Combats" c WHERE c."CampaignId" = cid AND c."Status" = 'Active') THEN
                    RETURN 'InFight';
                END IF;
                -- Somebody else did it already.
                IF alive <> (was = 'Dead') THEN RETURN 'Gone'; END IF;

                IF NOT alive THEN
                    UPDATE public."Heroes" SET "Standing" = 'Dead' WHERE "Id" = hid;
                    UPDATE public."HeroStates" SET "ShortRest" = NULL, "TempHp" = 0, "Conditions" = '[]'::jsonb, "UpdatedAt" = clock_timestamp()
                     WHERE "HeroId" = hid;
                    DELETE FROM public."HeroRequests" WHERE "HeroId" = hid;
                    becomes := was;
                ELSE
                    becomes := CASE WHEN EXISTS (
                        SELECT 1 FROM public."Heroes" h
                         WHERE h."CampaignId" = cid AND h."UserId" = owner_id AND h."Standing" = 'Active')
                        THEN 'Former' ELSE 'Active' END;
                    UPDATE public."Heroes" SET "Standing" = becomes WHERE "Id" = hid;
                    UPDATE public."HeroStates"
                       SET "CurrentHp" = GREATEST("CurrentHp", 1), "Exhaustion" = LEAST("Exhaustion", 5),
                           "UpdatedAt" = clock_timestamp()
                     WHERE "HeroId" = hid;
                    UPDATE public."CosmereHeroStates"
                       SET "Health" = GREATEST("Health", 1), "UpdatedAt" = clock_timestamp()
                     WHERE "HeroId" = hid;
                END IF;
                IF becomes = 'Active' THEN
                    UPDATE public."CampaignMembers" SET "HeroNeedsYes" = false
                     WHERE "CampaignId" = cid AND "UserId" = owner_id AND "HeroNeedsYes";
                END IF;
                RETURN 'Changed';
            END
            $fn$;
            """);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        // For D&D heroes these functions do what the older ones did, so the older app works with them too.
    }
}
