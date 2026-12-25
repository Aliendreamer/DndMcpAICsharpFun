using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DndMcpAICsharpFun.Migrations;

/// <inheritdoc />
public partial class _20261225175333_SecretGifts : Migration
{
    private const string Log = "\"CampaignLogEntries\"";

    private const string Read =
        "app_is_system() OR app_is_definer() OR app_is_admin() OR app_campaign_role(\"CampaignId\") IN ('Owner','CoDm') " +
        "OR (app_campaign_role(\"CampaignId\") IS NOT NULL AND NOT \"Hidden\")";

    // A hidden entry that names a hero is read by that hero's owner too, while the hero and they are in the campaign.
    private const string ReadOwnSecret =
        " OR (app_campaign_role(\"CampaignId\") IS NOT NULL AND EXISTS (SELECT 1 FROM \"Heroes\" h " +
        "WHERE h.\"Id\" = \"CampaignLogEntries\".\"ForHeroId\" AND h.\"UserId\" = app_user_id() " +
        "AND h.\"CampaignId\" = \"CampaignLogEntries\".\"CampaignId\"))";

    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        // Never queue behind a running query for long: every later query of the table would wait behind this one.
        migrationBuilder.Sql("SET LOCAL lock_timeout = '3s';");

        migrationBuilder.AddColumn<long>(
            name: "ForHeroId",
            table: "CampaignLogEntries",
            type: "bigint",
            nullable: true);

        migrationBuilder.Sql($"""
            ALTER TABLE {Log} ADD CONSTRAINT "CK_CampaignLogEntries_ForHero" CHECK ("ForHeroId" IS NULL OR "Hidden");
            """);
        SelectPolicy(migrationBuilder, Read + ReadOwnSecret);

        // The function of 20261225110751_StartingEquipment with the mark added: the same checks, rights and search path.
        migrationBuilder.Sql("DROP FUNCTION app_hero_give(bigint, bigint, text);");
        migrationBuilder.Sql("""
            CREATE FUNCTION app_hero_give(hid bigint, seen bigint, item text, secret boolean) RETURNS text
            LANGUAGE plpgsql SECURITY DEFINER SET search_path = public, pg_temp AS $fn$
            DECLARE
                cid bigint;
                newest record;
                sheet jsonb;
                line jsonb;
                stamp timestamptz;
            BEGIN
                SELECT h."CampaignId" INTO cid FROM public."Heroes" h WHERE h."Id" = hid;
                IF public.app_user_id() IS NULL OR cid IS NULL OR public.app_campaign_archived(cid)
                   OR NOT COALESCE(public.app_campaign_role(cid), '') IN ('Owner','CoDm')
                   OR COALESCE(btrim(item), '') = '' OR length(item) > 200 OR secret IS NULL THEN
                    RETURN 'NotAllowed';
                END IF;
                -- The lock a new fight and a change of the hero's place take too.
                PERFORM pg_advisory_xact_lock(7007, cid::integer);
                IF NOT EXISTS (SELECT 1 FROM public."Heroes" h
                                WHERE h."Id" = hid AND h."CampaignId" = cid AND h."Standing" = 'Active') THEN
                    RETURN 'NotAllowed';
                END IF;
                IF public.app_hero_in_fight(hid) THEN RETURN 'InFight'; END IF;
                -- Every save of a sheet holds this row first.
                PERFORM 1 FROM public."HeroStates" WHERE "HeroId" = hid FOR UPDATE;

                SELECT s."Id", s."Level", s."CreatedAt", s."CharacterJson" INTO newest
                  FROM public."HeroSnapshots" s WHERE s."HeroId" = hid ORDER BY s."CreatedAt" DESC LIMIT 1;
                IF NOT FOUND OR newest."Id" IS DISTINCT FROM seen THEN RETURN 'Changed'; END IF;
                IF NOT newest."CharacterJson" IS JSON OBJECT THEN RETURN 'Unreadable'; END IF;
                sheet := newest."CharacterJson"::jsonb;
                -- A secret item is a line of its own, so it never joins an open one.
                line := CASE WHEN secret
                    THEN jsonb_build_object('Name', btrim(item), 'Quantity', 1, 'Carried', true, 'Secret', true)
                    ELSE to_jsonb(btrim(item)) END;
                sheet := jsonb_set(sheet, '{Equipment}',
                    CASE WHEN jsonb_typeof(sheet -> 'Equipment') = 'array' THEN sheet -> 'Equipment' ELSE '[]'::jsonb END
                    || jsonb_build_array(line));

                stamp := GREATEST(clock_timestamp(), newest."CreatedAt" + interval '1 millisecond');
                -- Everyone who sees the hero sees the names of its versions, so a secret one has none.
                INSERT INTO public."HeroSnapshots"
                       ("HeroId", "SessionNumber", "SessionLabel", "Level", "CreatedAt", "CharacterJson")
                VALUES (hid, 0, CASE WHEN secret THEN '' ELSE 'Magic item: ' || btrim(item) END,
                        newest."Level", stamp, sheet::text);
                UPDATE public."HeroStates" SET "UpdatedAt" = stamp WHERE "HeroId" = hid;
                RETURN 'Given';
            END
            $fn$;
            """);
        Rights(migrationBuilder, "app_hero_give(bigint, bigint, text, boolean)");

        // The sheet's mark and the log's line are opened together, by the hero's owner or a DM.
        migrationBuilder.Sql("""
            CREATE FUNCTION app_hero_reveal(hid bigint, item text) RETURNS text
            LANGUAGE plpgsql SECURITY DEFINER SET search_path = public, pg_temp AS $fn$
            DECLARE
                cid bigint;
                owner bigint;
                role text;
                newest record;
                sheet jsonb;
                lines jsonb;
                stamp timestamptz;
                wanted text := lower(btrim(item));
            BEGIN
                SELECT h."CampaignId", h."UserId" INTO cid, owner FROM public."Heroes" h WHERE h."Id" = hid;
                IF NOT FOUND OR public.app_user_id() IS NULL OR COALESCE(wanted, '') = '' THEN RETURN 'NotAllowed'; END IF;
                IF cid IS NULL THEN
                    IF owner IS DISTINCT FROM public.app_user_id() THEN RETURN 'NotAllowed'; END IF;
                ELSE
                    role := COALESCE(public.app_campaign_role(cid), '');
                    IF public.app_campaign_archived(cid) OR NOT (role IN ('Owner','CoDm')
                        OR (owner = public.app_user_id() AND role = 'Player')) THEN
                        RETURN 'NotAllowed';
                    END IF;
                    PERFORM pg_advisory_xact_lock(7007, cid::integer);
                    IF NOT EXISTS (SELECT 1 FROM public."Heroes" h WHERE h."Id" = hid AND h."CampaignId" = cid) THEN
                        RETURN 'NotAllowed';
                    END IF;
                END IF;
                IF public.app_hero_in_fight(hid) THEN RETURN 'InFight'; END IF;
                PERFORM 1 FROM public."HeroStates" WHERE "HeroId" = hid FOR UPDATE;

                SELECT s."Level", s."CreatedAt", s."CharacterJson" INTO newest
                  FROM public."HeroSnapshots" s WHERE s."HeroId" = hid ORDER BY s."CreatedAt" DESC LIMIT 1;
                IF NOT FOUND THEN RETURN 'NotAllowed'; END IF;
                IF NOT newest."CharacterJson" IS JSON OBJECT THEN RETURN 'Unreadable'; END IF;
                sheet := newest."CharacterJson"::jsonb;
                IF jsonb_typeof(sheet -> 'Equipment') = 'array' THEN
                    SELECT COALESCE(jsonb_agg(
                               CASE WHEN lower(btrim(l.value ->> 'Name')) = wanted THEN l.value - 'Secret' ELSE l.value END
                               ORDER BY l.ordinality), '[]'::jsonb)
                      INTO lines FROM jsonb_array_elements(sheet -> 'Equipment') WITH ORDINALITY AS l;
                    -- Only a change makes a new version: a second press finds nothing secret.
                    IF lines IS DISTINCT FROM sheet -> 'Equipment' THEN
                        stamp := GREATEST(clock_timestamp(), newest."CreatedAt" + interval '1 millisecond');
                        INSERT INTO public."HeroSnapshots"
                               ("HeroId", "SessionNumber", "SessionLabel", "Level", "CreatedAt", "CharacterJson")
                        VALUES (hid, 0, '', newest."Level", stamp, jsonb_set(sheet, '{Equipment}', lines)::text);
                        UPDATE public."HeroStates" SET "UpdatedAt" = stamp WHERE "HeroId" = hid;
                    END IF;
                END IF;

                UPDATE public."CampaignLogEntries" SET "Hidden" = false, "ForHeroId" = NULL
                 WHERE "CampaignId" = cid AND "ForHeroId" = hid AND lower("PayloadJson"::jsonb ->> 'Item') = wanted;
                RETURN 'Given';
            END
            $fn$;
            """);
        Rights(migrationBuilder, "app_hero_reveal(bigint, text)");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.Sql("DROP FUNCTION app_hero_reveal(bigint, text);");
        migrationBuilder.Sql("DROP FUNCTION app_hero_give(bigint, bigint, text, boolean);");
        // The function as 20261225110751_StartingEquipment made it, so that migration can go back too.
        migrationBuilder.Sql("""
            CREATE FUNCTION app_hero_give(hid bigint, seen bigint, item text) RETURNS text LANGUAGE plpgsql SECURITY DEFINER
            SET search_path = public, pg_temp AS $fn$
            DECLARE
                cid bigint;
                newest record;
                sheet jsonb;
                stamp timestamptz;
            BEGIN
                SELECT h."CampaignId" INTO cid FROM public."Heroes" h WHERE h."Id" = hid;
                IF public.app_user_id() IS NULL OR cid IS NULL OR public.app_campaign_archived(cid)
                   OR NOT COALESCE(public.app_campaign_role(cid), '') IN ('Owner','CoDm')
                   OR COALESCE(btrim(item), '') = '' OR length(item) > 200 THEN
                    RETURN 'NotAllowed';
                END IF;
                PERFORM pg_advisory_xact_lock(7007, cid::integer);
                IF NOT EXISTS (SELECT 1 FROM public."Heroes" h
                                WHERE h."Id" = hid AND h."CampaignId" = cid AND h."Standing" = 'Active') THEN
                    RETURN 'NotAllowed';
                END IF;
                IF public.app_hero_in_fight(hid) THEN RETURN 'InFight'; END IF;
                PERFORM 1 FROM public."HeroStates" WHERE "HeroId" = hid FOR UPDATE;

                SELECT s."Id", s."Level", s."CreatedAt", s."CharacterJson" INTO newest
                  FROM public."HeroSnapshots" s WHERE s."HeroId" = hid ORDER BY s."CreatedAt" DESC LIMIT 1;
                IF NOT FOUND OR newest."Id" IS DISTINCT FROM seen THEN RETURN 'Changed'; END IF;
                IF NOT newest."CharacterJson" IS JSON OBJECT THEN RETURN 'Unreadable'; END IF;
                sheet := newest."CharacterJson"::jsonb;
                sheet := jsonb_set(sheet, '{Equipment}',
                    CASE WHEN jsonb_typeof(sheet -> 'Equipment') = 'array' THEN sheet -> 'Equipment' ELSE '[]'::jsonb END
                    || jsonb_build_array(btrim(item)));

                stamp := GREATEST(clock_timestamp(), newest."CreatedAt" + interval '1 millisecond');
                INSERT INTO public."HeroSnapshots"
                       ("HeroId", "SessionNumber", "SessionLabel", "Level", "CreatedAt", "CharacterJson")
                VALUES (hid, 0, 'Magic item: ' || btrim(item), newest."Level", stamp, sheet::text);
                UPDATE public."HeroStates" SET "UpdatedAt" = stamp WHERE "HeroId" = hid;
                RETURN 'Given';
            END
            $fn$;
            """);
        Rights(migrationBuilder, "app_hero_give(bigint, bigint, text)");
        SelectPolicy(migrationBuilder, Read);
        migrationBuilder.Sql($"""ALTER TABLE {Log} DROP CONSTRAINT "CK_CampaignLogEntries_ForHero";""");
        migrationBuilder.DropColumn(
            name: "ForHeroId",
            table: "CampaignLogEntries");
    }

    private static void SelectPolicy(MigrationBuilder migrationBuilder, string read)
    {
        migrationBuilder.Sql($"""DROP POLICY "CampaignLogEntries_select" ON {Log};""");
        migrationBuilder.Sql($"""CREATE POLICY "CampaignLogEntries_select" ON {Log} FOR SELECT USING ({read});""");
    }

    private static void Rights(MigrationBuilder migrationBuilder, string function)
    {
        migrationBuilder.Sql($"REVOKE ALL ON FUNCTION {function} FROM PUBLIC;");
        migrationBuilder.Sql($"GRANT EXECUTE ON FUNCTION {function} TO dnd_app;");
    }
}