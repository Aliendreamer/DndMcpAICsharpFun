using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DndMcpAICsharpFun.Migrations;

/// <summary>Short and long rests: the open rest and the last long rest on <c>HeroStates</c>, rest entries in the campaign
/// log, and a rest closed when its hero joins a fight.</summary>
public partial class _20261223221331_HeroRests : Migration
{
    private const string Sys = "app_is_system() OR app_is_definer()";

    /// <summary>The log's insert policy, with the kinds a Player may add.</summary>
    private static string LogInsertPolicy(string playerKinds) => $"""
        DROP POLICY "CampaignLogEntries_insert" ON "CampaignLogEntries";
        CREATE POLICY "CampaignLogEntries_insert" ON "CampaignLogEntries" FOR INSERT WITH CHECK (
            {Sys} OR (NOT app_campaign_archived("CampaignId") AND "UserId" = app_user_id()
                      AND (app_campaign_role("CampaignId") IN ('Owner','CoDm')
                           OR (app_campaign_role("CampaignId") = 'Player' AND "Kind" IN ({playerKinds}) AND NOT "Hidden"))));
        """;

    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<DateTime>(
            name: "LastLongRestAt",
            table: "HeroStates",
            type: "timestamp with time zone",
            nullable: true);

        migrationBuilder.AddColumn<string>(
            name: "ShortRest",
            table: "HeroStates",
            type: "jsonb",
            nullable: true);

        migrationBuilder.Sql(LogInsertPolicy("'Roll', 'Rest'"));

        // A hero joining a running fight has its open short rest closed; what was rolled stays. The row is locked first,
        // rest or not: a rest being saved at this moment is waited for and then seen, and one that asks later waits here
        // until the fighter is stored. Only the fight's own campaign's heroes.
        migrationBuilder.Sql("""
            CREATE FUNCTION app_rest_close_for_fight() RETURNS trigger LANGUAGE plpgsql SECURITY DEFINER
            SET search_path = public, pg_temp AS $fn$
            BEGIN
                IF NOT EXISTS (SELECT 1 FROM public."Combats" c
                                 JOIN public."Heroes" h ON h."CampaignId" = c."CampaignId"
                                WHERE c."Id" = NEW."CombatId" AND c."Status" = 'Active' AND h."Id" = NEW."HeroId") THEN
                    RETURN NULL;
                END IF;
                PERFORM 1 FROM public."HeroStates" WHERE "HeroId" = NEW."HeroId" FOR UPDATE;
                UPDATE public."HeroStates" SET "ShortRest" = NULL, "UpdatedAt" = clock_timestamp()
                 WHERE "HeroId" = NEW."HeroId" AND "ShortRest" IS NOT NULL;
                RETURN NULL;
            END
            $fn$;
            """);
        migrationBuilder.Sql("REVOKE ALL ON FUNCTION app_rest_close_for_fight() FROM PUBLIC;");
        migrationBuilder.Sql("""
            CREATE TRIGGER "Combatants_close_short_rest" AFTER INSERT OR UPDATE OF "HeroId" ON "Combatants"
            FOR EACH ROW WHEN (NEW."HeroId" IS NOT NULL) EXECUTE FUNCTION app_rest_close_for_fight();
            """);

        // A Player cannot change a log entry, and a hero finishes its party rest after the DM wrote it: this adds or
        // replaces that hero's line, for someone who may change the hero, in an entry of its campaign that names it.
        migrationBuilder.Sql("""
            CREATE FUNCTION app_rest_log_add(hero bigint, entry bigint, line jsonb) RETURNS boolean LANGUAGE plpgsql
            SECURITY DEFINER SET search_path = public, pg_temp AS $fn$
            DECLARE
                payload jsonb;
                place bigint;
            BEGIN
                IF line IS NULL OR NOT public.app_hero_state_writable(hero) THEN RETURN false; END IF;
                -- Locked, so two heroes finishing at once both get their line.
                SELECT l."PayloadJson"::jsonb INTO payload
                  FROM public."CampaignLogEntries" l
                  JOIN public."Heroes" h ON h."Id" = hero AND h."CampaignId" = l."CampaignId"
                 WHERE l."Id" = entry AND l."Kind" = 'Rest' AND l."PayloadJson" IS JSON OBJECT
                   FOR UPDATE OF l;
                IF NOT FOUND OR jsonb_typeof(payload -> 'Heroes') IS DISTINCT FROM 'array' THEN RETURN false; END IF;
                SELECT e.ord - 1 INTO place
                  FROM jsonb_array_elements(payload -> 'Heroes') WITH ORDINALITY e(value, ord)
                 WHERE e.value ->> 'HeroId' = hero::text LIMIT 1;
                IF place IS NULL THEN RETURN false; END IF;
                UPDATE public."CampaignLogEntries"
                   SET "PayloadJson" = jsonb_set(payload, ARRAY['Heroes', place::text, 'Gains'], line)::text
                 WHERE "Id" = entry;
                RETURN FOUND;
            END
            $fn$;
            """);
        migrationBuilder.Sql("REVOKE ALL ON FUNCTION app_rest_log_add(bigint, bigint, jsonb) FROM PUBLIC;");
        migrationBuilder.Sql("GRANT EXECUTE ON FUNCTION app_rest_log_add(bigint, bigint, jsonb) TO dnd_app;");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.Sql("DROP FUNCTION app_rest_log_add(bigint, bigint, jsonb);");
        migrationBuilder.Sql("""DROP TRIGGER "Combatants_close_short_rest" ON "Combatants";""");
        migrationBuilder.Sql("DROP FUNCTION app_rest_close_for_fight();");
        migrationBuilder.Sql(LogInsertPolicy("'Roll'"));

        migrationBuilder.DropColumn(
            name: "LastLongRestAt",
            table: "HeroStates");

        migrationBuilder.DropColumn(
            name: "ShortRest",
            table: "HeroStates");
    }
}
