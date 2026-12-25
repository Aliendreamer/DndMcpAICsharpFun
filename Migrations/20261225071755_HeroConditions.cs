using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DndMcpAICsharpFun.Migrations;

/// <summary>
/// A hero has conditions, a fighter has death saves. Only the Owner and Co-DMs change a hero's conditions, and a hero that
/// changes its campaign loses them. <c>app_save_fight_hp</c> takes the conditions the hero keeps, and leaves a stable hero
/// at 0 hit points alive; the fourth argument makes it another function, so the old one is dropped.
/// </summary>
public partial class _20261225071755_HeroConditions : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<string>(
            name: "Conditions",
            table: "HeroStates",
            type: "jsonb",
            nullable: false,
            defaultValueSql: "'[]'::jsonb");

        migrationBuilder.AddColumn<int>(
            name: "DeathFailures",
            table: "Combatants",
            type: "integer",
            nullable: false,
            defaultValue: 0);

        migrationBuilder.AddColumn<int>(
            name: "DeathSaveRound",
            table: "Combatants",
            type: "integer",
            nullable: true);

        migrationBuilder.AddColumn<int>(
            name: "DeathSuccesses",
            table: "Combatants",
            type: "integer",
            nullable: false,
            defaultValue: 0);

        migrationBuilder.AddCheckConstraint(
            name: "CK_Combatants_DeathSaves",
            table: "Combatants",
            sql: "\"DeathSuccesses\" BETWEEN 0 AND 3 AND \"DeathFailures\" BETWEEN 0 AND 3");

        // A write that leaves the column as it is passes, so the player's own saves are not in the way. A change made by
        // another trigger (the clearing below) passes too.
        migrationBuilder.Sql("""
            CREATE FUNCTION app_hero_conditions_guard() RETURNS trigger LANGUAGE plpgsql SECURITY DEFINER
            SET search_path = public, pg_temp AS $fn$
            BEGIN
                IF TG_OP = 'INSERT' THEN
                    IF NEW."Conditions" = '[]'::jsonb THEN RETURN NEW; END IF;
                ELSIF NEW."Conditions" IS NOT DISTINCT FROM OLD."Conditions" THEN
                    RETURN NEW;
                END IF;

                IF pg_trigger_depth() > 1 OR public.app_is_system()
                   OR COALESCE(public.app_campaign_role(
                          (SELECT h."CampaignId" FROM public."Heroes" h WHERE h."Id" = NEW."HeroId")), '') IN ('Owner','CoDm') THEN
                    RETURN NEW;
                END IF;
                RAISE EXCEPTION 'only the campaign''s DMs change a hero''s conditions' USING ERRCODE = '42501';
            END
            $fn$;
            """);
        migrationBuilder.Sql("""
            CREATE TRIGGER "HeroStates_conditions_guard" BEFORE INSERT OR UPDATE ON "HeroStates"
            FOR EACH ROW EXECUTE FUNCTION app_hero_conditions_guard();
            """);

        migrationBuilder.Sql("""
            CREATE FUNCTION app_hero_conditions_clear() RETURNS trigger LANGUAGE plpgsql SECURITY DEFINER
            SET search_path = public, pg_temp AS $fn$
            BEGIN
                UPDATE public."HeroStates" SET "Conditions" = '[]'::jsonb, "UpdatedAt" = clock_timestamp()
                 WHERE "HeroId" = NEW."Id" AND "Conditions" <> '[]'::jsonb;
                RETURN NULL;
            END
            $fn$;
            """);
        migrationBuilder.Sql("""
            CREATE TRIGGER "Heroes_clear_conditions" AFTER UPDATE OF "CampaignId" ON "Heroes"
            FOR EACH ROW WHEN (OLD."CampaignId" IS DISTINCT FROM NEW."CampaignId")
            EXECUTE FUNCTION app_hero_conditions_clear();
            """);
        foreach (var fn in new[] { "app_hero_conditions_guard()", "app_hero_conditions_clear()" })
            migrationBuilder.Sql($"REVOKE ALL ON FUNCTION {fn} FROM PUBLIC, dnd_app;");

        migrationBuilder.Sql("DROP FUNCTION app_save_fight_hp(bigint, integer, integer);");
        // Null conditions leave the hero's as they are.
        migrationBuilder.Sql("""
            CREATE FUNCTION app_save_fight_hp(combatant bigint, hp integer, temp integer, conditions jsonb) RETURNS boolean
            LANGUAGE plpgsql SECURITY DEFINER SET search_path = public, pg_temp AS $fn$
            DECLARE
                hid bigint;
                cid bigint;
                stable boolean;
            BEGIN
                SELECT c."CampaignId" INTO cid FROM public."Combatants" x
                  JOIN public."Combats" c ON c."Id" = x."CombatId" WHERE x."Id" = combatant;
                IF cid IS NOT NULL THEN PERFORM pg_advisory_xact_lock(7007, cid::integer); END IF;

                SELECT x."HeroId", c."CampaignId", x."DeathSuccesses" = 3 INTO hid, cid, stable
                  FROM public."Combatants" x
                  JOIN public."Combats" c ON c."Id" = x."CombatId"
                  JOIN public."Heroes" h ON h."Id" = x."HeroId" AND h."CampaignId" = c."CampaignId"
                  JOIN public."Campaigns" k ON k."Id" = c."CampaignId"
                 WHERE x."Id" = combatant AND x."IsPlayer" AND c."Status" = 'Active' AND k."ArchivedAt" IS NULL;
                IF NOT FOUND THEN RETURN false; END IF;

                IF NOT public.app_is_system()
                   AND COALESCE(public.app_campaign_role(cid), '') NOT IN ('Owner','CoDm') THEN
                    RETURN false;
                END IF;

                IF hp > 0 THEN
                    IF EXISTS (SELECT 1 FROM public."Heroes" h WHERE h."Id" = hid AND h."Standing" = 'Dead') THEN
                        RETURN false;
                    END IF;
                ELSIF stable THEN
                    -- A stable hero stays as it is; one that was dead already has no conditions.
                    IF EXISTS (SELECT 1 FROM public."Heroes" h WHERE h."Id" = hid AND h."Standing" = 'Dead') THEN
                        conditions := '[]'::jsonb;
                    END IF;
                ELSE
                    -- The hero's row before the member's, as a delete of the hero takes them.
                    DECLARE
                        uid bigint;
                    BEGIN
                        UPDATE public."Heroes" SET "Standing" = 'Dead' WHERE "Id" = hid AND "Standing" = 'Active'
                        RETURNING "UserId" INTO uid;
                        IF FOUND THEN
                            UPDATE public."CampaignMembers" SET "HeroNeedsYes" = false
                             WHERE "CampaignId" = cid AND "UserId" = uid AND "HeroNeedsYes";
                        ELSE
                            UPDATE public."Heroes" SET "Standing" = 'Dead' WHERE "Id" = hid AND "Standing" <> 'Dead';
                        END IF;
                    END;
                    DELETE FROM public."HeroRequests" WHERE "HeroId" = hid;
                    temp := 0;
                    conditions := '[]'::jsonb;
                END IF;

                UPDATE public."HeroStates"
                   SET "CurrentHp" = GREATEST(hp, 0), "TempHp" = GREATEST(temp, 0),
                       "Conditions" = COALESCE(conditions, "Conditions"), "UpdatedAt" = clock_timestamp()
                 WHERE "HeroId" = hid;
                RETURN FOUND;
            END
            $fn$;
            """);
        migrationBuilder.Sql("REVOKE ALL ON FUNCTION app_save_fight_hp(bigint, integer, integer, jsonb) FROM PUBLIC;");
        migrationBuilder.Sql("GRANT EXECUTE ON FUNCTION app_save_fight_hp(bigint, integer, integer, jsonb) TO dnd_app;");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.Sql("""DROP TRIGGER "HeroStates_conditions_guard" ON "HeroStates";""");
        migrationBuilder.Sql("""DROP TRIGGER "Heroes_clear_conditions" ON "Heroes";""");
        migrationBuilder.Sql("DROP FUNCTION app_hero_conditions_guard();");
        migrationBuilder.Sql("DROP FUNCTION app_hero_conditions_clear();");
        migrationBuilder.Sql("DROP FUNCTION app_save_fight_hp(bigint, integer, integer, jsonb);");
        // The body of OneActiveHero, unchanged.
        migrationBuilder.Sql("""
            CREATE FUNCTION app_save_fight_hp(combatant bigint, hp integer, temp integer) RETURNS boolean LANGUAGE plpgsql SECURITY DEFINER
            SET search_path = public, pg_temp AS $fn$
            DECLARE
                hid bigint;
                cid bigint;
            BEGIN
                SELECT c."CampaignId" INTO cid FROM public."Combatants" x
                  JOIN public."Combats" c ON c."Id" = x."CombatId" WHERE x."Id" = combatant;
                IF cid IS NOT NULL THEN PERFORM pg_advisory_xact_lock(7007, cid::integer); END IF;

                SELECT x."HeroId", c."CampaignId" INTO hid, cid
                  FROM public."Combatants" x
                  JOIN public."Combats" c ON c."Id" = x."CombatId"
                  JOIN public."Heroes" h ON h."Id" = x."HeroId" AND h."CampaignId" = c."CampaignId"
                  JOIN public."Campaigns" k ON k."Id" = c."CampaignId"
                 WHERE x."Id" = combatant AND x."IsPlayer" AND c."Status" = 'Active' AND k."ArchivedAt" IS NULL;
                IF NOT FOUND THEN RETURN false; END IF;

                IF NOT public.app_is_system()
                   AND COALESCE(public.app_campaign_role(cid), '') NOT IN ('Owner','CoDm') THEN
                    RETURN false;
                END IF;

                IF hp > 0 THEN
                    IF EXISTS (SELECT 1 FROM public."Heroes" h WHERE h."Id" = hid AND h."Standing" = 'Dead') THEN
                        RETURN false;
                    END IF;
                ELSE
                    -- The hero's row before the member's, as a delete of the hero takes them.
                    DECLARE
                        uid bigint;
                    BEGIN
                        UPDATE public."Heroes" SET "Standing" = 'Dead' WHERE "Id" = hid AND "Standing" = 'Active'
                        RETURNING "UserId" INTO uid;
                        IF FOUND THEN
                            UPDATE public."CampaignMembers" SET "HeroNeedsYes" = false
                             WHERE "CampaignId" = cid AND "UserId" = uid AND "HeroNeedsYes";
                        ELSE
                            UPDATE public."Heroes" SET "Standing" = 'Dead' WHERE "Id" = hid AND "Standing" <> 'Dead';
                        END IF;
                    END;
                    DELETE FROM public."HeroRequests" WHERE "HeroId" = hid;
                    temp := 0;
                END IF;
                UPDATE public."HeroStates"
                   SET "CurrentHp" = GREATEST(hp, 0), "TempHp" = GREATEST(temp, 0), "UpdatedAt" = clock_timestamp()
                 WHERE "HeroId" = hid;
                RETURN FOUND;
            END
            $fn$;
            """);
        migrationBuilder.Sql("REVOKE ALL ON FUNCTION app_save_fight_hp(bigint, integer, integer) FROM PUBLIC;");
        migrationBuilder.Sql("GRANT EXECUTE ON FUNCTION app_save_fight_hp(bigint, integer, integer) TO dnd_app;");

        migrationBuilder.DropCheckConstraint(
            name: "CK_Combatants_DeathSaves",
            table: "Combatants");

        migrationBuilder.DropColumn(
            name: "Conditions",
            table: "HeroStates");

        migrationBuilder.DropColumn(
            name: "DeathFailures",
            table: "Combatants");

        migrationBuilder.DropColumn(
            name: "DeathSaveRound",
            table: "Combatants");

        migrationBuilder.DropColumn(
            name: "DeathSuccesses",
            table: "Combatants");
    }
}