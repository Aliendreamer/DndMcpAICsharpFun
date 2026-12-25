using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DndMcpAICsharpFun.Migrations;

/// <summary>
/// Closes two ways round the conditions guard (deleting the state row, or moving it to another hero, and then making a
/// fresh one), and marking a hero dead now clears its conditions. A cascade from <c>Heroes</c> still deletes the row.
/// </summary>
public partial class _20261225081805_HeroConditionsGuard : Migration
{
    private const string Raise =
        "RAISE EXCEPTION 'only the campaign''s DMs change a hero''s conditions' USING ERRCODE = '42501';";

    private const string Allowed = """
        pg_trigger_depth() > 1 OR public.app_is_system()
        """;

    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        // A row that moves to another hero takes its conditions along, so only the system may move one that has any.
        migrationBuilder.Sql($"""
            CREATE OR REPLACE FUNCTION app_hero_conditions_guard() RETURNS trigger LANGUAGE plpgsql SECURITY DEFINER
            SET search_path = public, pg_temp AS $fn$
            DECLARE
                hid bigint;
            BEGIN
                IF TG_OP = 'INSERT' THEN
                    IF NEW."Conditions" = '[]'::jsonb THEN RETURN NEW; END IF;
                    hid := NEW."HeroId";
                ELSIF TG_OP = 'DELETE' THEN
                    IF OLD."Conditions" = '[]'::jsonb THEN RETURN OLD; END IF;
                    hid := OLD."HeroId";
                ELSIF NEW."HeroId" = OLD."HeroId" THEN
                    IF NEW."Conditions" IS NOT DISTINCT FROM OLD."Conditions" THEN RETURN NEW; END IF;
                    hid := OLD."HeroId";
                ELSE
                    IF (OLD."Conditions" = '[]'::jsonb AND NEW."Conditions" = '[]'::jsonb) OR {Allowed} THEN
                        RETURN NEW;
                    END IF;
                    {Raise}
                END IF;

                IF {Allowed}
                   OR COALESCE(public.app_campaign_role(
                          (SELECT h."CampaignId" FROM public."Heroes" h WHERE h."Id" = hid)), '') IN ('Owner','CoDm') THEN
                    IF TG_OP = 'DELETE' THEN RETURN OLD; END IF;
                    RETURN NEW;
                END IF;
                {Raise}
            END
            $fn$;
            """);
        migrationBuilder.Sql("""DROP TRIGGER "HeroStates_conditions_guard" ON "HeroStates";""");
        migrationBuilder.Sql("""
            CREATE TRIGGER "HeroStates_conditions_guard" BEFORE INSERT OR UPDATE OR DELETE ON "HeroStates"
            FOR EACH ROW EXECUTE FUNCTION app_hero_conditions_guard();
            """);

        migrationBuilder.Sql(Mark("""
            "ShortRest" = NULL, "TempHp" = 0, "Conditions" = '[]'::jsonb, "UpdatedAt" = clock_timestamp()
            """));
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        // The bodies of HeroConditions and OneActiveHero, unchanged.
        migrationBuilder.Sql(Mark("""
            "ShortRest" = NULL, "TempHp" = 0, "UpdatedAt" = clock_timestamp()
            """));

        migrationBuilder.Sql("""DROP TRIGGER "HeroStates_conditions_guard" ON "HeroStates";""");
        migrationBuilder.Sql($"""
            CREATE OR REPLACE FUNCTION app_hero_conditions_guard() RETURNS trigger LANGUAGE plpgsql SECURITY DEFINER
            SET search_path = public, pg_temp AS $fn$
            BEGIN
                IF TG_OP = 'INSERT' THEN
                    IF NEW."Conditions" = '[]'::jsonb THEN RETURN NEW; END IF;
                ELSIF NEW."Conditions" IS NOT DISTINCT FROM OLD."Conditions" THEN
                    RETURN NEW;
                END IF;

                IF {Allowed}
                   OR COALESCE(public.app_campaign_role(
                          (SELECT h."CampaignId" FROM public."Heroes" h WHERE h."Id" = NEW."HeroId")), '') IN ('Owner','CoDm') THEN
                    RETURN NEW;
                END IF;
                {Raise}
            END
            $fn$;
            """);
        migrationBuilder.Sql("""
            CREATE TRIGGER "HeroStates_conditions_guard" BEFORE INSERT OR UPDATE ON "HeroStates"
            FOR EACH ROW EXECUTE FUNCTION app_hero_conditions_guard();
            """);
    }

    /// <summary><c>app_hero_mark</c> as OneActiveHero made it; <paramref name="dead"/> is what marking a hero dead sets
    /// in its state. Replacing the function keeps its grants.</summary>
    private static string Mark(string dead) => $$"""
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
                UPDATE public."HeroStates" SET {{dead.Trim()}}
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
            END IF;
            IF becomes = 'Active' THEN
                UPDATE public."CampaignMembers" SET "HeroNeedsYes" = false
                 WHERE "CampaignId" = cid AND "UserId" = owner_id AND "HeroNeedsYes";
            END IF;
            RETURN 'Changed';
        END
        $fn$;
        """;
}