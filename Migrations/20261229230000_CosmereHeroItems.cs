using DndMcpAICsharpFun.Infrastructure.Persistence;

using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DndMcpAICsharpFun.Migrations;

/// <summary>
/// What other people may do to a Cosmere hero's sheet, as checked functions: a DM's gift and correction, handing over an
/// item or money, and revealing a secret item. The counterparts of the D&amp;D ones, on "CosmereSheets" and
/// "CosmereHeroStates". Raw SQL only, so the model is as before.
/// </summary>
[DbContext(typeof(AppDbContext))]
[Migration("20261229230000_CosmereHeroItems")]
public sealed class CosmereHeroItems : Migration
{
    private const string Checked = "LANGUAGE plpgsql SECURITY DEFINER SET search_path = public, pg_temp";

    // Called only by the functions below, never by the app.
    private static readonly string[] Inner =
    [
        "app_cosmere_same_item(jsonb, jsonb)", "app_cosmere_put_item(jsonb, jsonb, integer)",
        "app_cosmere_new_version(bigint, text, jsonb)",
    ];

    private static readonly string[] Outer =
    [
        "app_cosmere_give(bigint, jsonb)", "app_cosmere_hand_over(bigint, bigint, bigint, jsonb, integer)",
        "app_cosmere_hand_over_money(bigint, bigint, numeric)", "app_cosmere_reveal(bigint, text)",
        "app_cosmere_correct(bigint, bigint, jsonb, integer, integer, integer, date, text, text, text)",
    ];

    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        // The same thing, wherever it is and however many: a secret one never joins an open one.
        migrationBuilder.Sql("""
            CREATE FUNCTION app_cosmere_same_item(a jsonb, b jsonb) RETURNS boolean
            LANGUAGE sql IMMUTABLE SET search_path = public, pg_temp AS $$
                SELECT lower(btrim(a ->> 'Name')) = lower(btrim(b ->> 'Name'))
                   AND (a ->> 'RecordId') IS NOT DISTINCT FROM (b ->> 'RecordId')
                   AND COALESCE((a ->> 'Secret')::boolean, false) = COALESCE((b ->> 'Secret')::boolean, false)
            $$;
            """);

        // The lines with that many more of the item, carried and not worn. Null when there is no room.
        migrationBuilder.Sql("""
            CREATE FUNCTION app_cosmere_put_item(lines jsonb, item jsonb, pieces integer) RETURNS jsonb
            LANGUAGE plpgsql IMMUTABLE SET search_path = public, pg_temp AS $$
            DECLARE
                at integer;
            BEGIN
                SELECT e.ordinality - 1 INTO at FROM jsonb_array_elements(lines) WITH ORDINALITY e
                 WHERE app_cosmere_same_item(e.value, item)
                   AND COALESCE((e.value ->> 'Carried')::boolean, true) AND NOT COALESCE((e.value ->> 'Worn')::boolean, false)
                   AND COALESCE((e.value ->> 'Quantity')::integer, 1) + pieces <= 9999
                 ORDER BY e.ordinality LIMIT 1;
                IF at IS NOT NULL THEN
                    RETURN jsonb_set(lines, ARRAY[at::text, 'Quantity'],
                        to_jsonb(COALESCE((lines -> at ->> 'Quantity')::integer, 1) + pieces));
                END IF;
                IF jsonb_array_length(lines) >= 200 THEN RETURN NULL; END IF;
                RETURN lines || jsonb_build_array(jsonb_build_object(
                    'Name', btrim(item ->> 'Name'), 'Quantity', pieces, 'Carried', true, 'Worn', false,
                    'RecordId', item ->> 'RecordId', 'Secret', COALESCE((item ->> 'Secret')::boolean, false)));
            END
            $$;
            """);

        // The newest version again with other equipment. Everyone who sees the hero sees its versions' names, so the
        // caller gives none for a secret item.
        migrationBuilder.Sql("""
            CREATE FUNCTION app_cosmere_new_version(hid bigint, label text, equipment jsonb) RETURNS void
            LANGUAGE plpgsql SET search_path = public, pg_temp AS $$
            BEGIN
                INSERT INTO "CosmereSheets" ("HeroId", "Label", "Level", "CreatedAt", "Sheet")
                SELECT hid, left(label, 100), s."Level", clock_timestamp(), jsonb_set(s."Sheet", '{Equipment}', equipment)
                  FROM "CosmereSheets" s WHERE s."HeroId" = hid ORDER BY s."Id" DESC LIMIT 1;
                UPDATE "CosmereHeroStates" SET "UpdatedAt" = clock_timestamp() WHERE "HeroId" = hid;
            END
            $$;
            """);

        migrationBuilder.Sql($"""
            CREATE FUNCTION app_cosmere_give(hid bigint, item jsonb) RETURNS text
            {Checked} AS $$
            DECLARE
                cid bigint;
                hero_name text;
                sheet jsonb;
                lines jsonb;
                pieces integer := (item ->> 'Quantity')::integer;
                secret boolean := COALESCE((item ->> 'Secret')::boolean, false);
                what text := btrim(item ->> 'Name');
            BEGIN
                SELECT h."CampaignId" INTO cid FROM "Heroes" h WHERE h."Id" = hid AND h."Game" = 'Cosmere';
                IF app_user_id() IS NULL OR cid IS NULL OR COALESCE(what, '') = '' OR length(what) > 200
                   OR pieces IS NULL OR pieces NOT BETWEEN 1 AND 9999 THEN
                    RETURN 'NotAllowed';
                END IF;
                -- The lock a change of the hero's place takes too; who may is asked after waiting for it.
                PERFORM pg_advisory_xact_lock(7007, cid::integer);
                IF app_campaign_archived(cid) OR COALESCE(app_campaign_role(cid), '') NOT IN ('Owner','CoDm') THEN
                    RETURN 'NotAllowed';
                END IF;
                SELECT h."Name" INTO hero_name FROM "Heroes" h
                 WHERE h."Id" = hid AND h."CampaignId" = cid AND h."Standing" = 'Active';
                IF NOT FOUND THEN RETURN 'NotAllowed'; END IF;
                -- Every save of a sheet holds this row first.
                PERFORM 1 FROM "CosmereHeroStates" WHERE "HeroId" = hid FOR UPDATE;

                SELECT s."Sheet" INTO sheet FROM "CosmereSheets" s WHERE s."HeroId" = hid ORDER BY s."Id" DESC LIMIT 1;
                IF jsonb_typeof(sheet -> 'Equipment') IS DISTINCT FROM 'array' THEN RETURN 'Unreadable'; END IF;
                lines := app_cosmere_put_item(sheet -> 'Equipment', item, pieces);
                IF lines IS NULL THEN RETURN 'NotAllowed'; END IF;
                PERFORM app_cosmere_new_version(hid, CASE WHEN secret THEN ''
                    WHEN pieces = 1 THEN 'Got ' || what ELSE 'Got ' || pieces || ' × ' || what END, lines);

                INSERT INTO "CampaignLogEntries"
                       ("CampaignId", "UserId", "Kind", "Hidden", "ForHeroId", "CreatedAt", "PayloadJson")
                VALUES (cid, app_user_id(), 'Gift', secret, CASE WHEN secret THEN hid END, clock_timestamp(),
                        jsonb_build_object('HeroId', hid, 'Hero', hero_name, 'Item', what, 'Quantity', pieces, 'Cosmere', true)::text);
                RETURN 'Given';
            END
            $$;
            """);

        migrationBuilder.Sql($"""
            CREATE FUNCTION app_cosmere_hand_over(giver bigint, taker bigint, seen bigint, item jsonb, quantity integer) RETURNS text
            {Checked} AS $$
            DECLARE
                answer text;
                mine record;
                theirs jsonb;
                entry jsonb;
                kept jsonb := '[]'::jsonb;
                added jsonb;
                size integer;
                rest integer := quantity;
                secret boolean := COALESCE((item ->> 'Secret')::boolean, false);
                named text;
                what text;
                cid bigint;
                giver_name text;
                taker_name text;
            BEGIN
                IF item IS NULL OR COALESCE(btrim(item ->> 'Name'), '') = '' OR quantity IS NULL THEN RETURN 'NotAllowed'; END IF;
                answer := app_hand_over_check(giver, taker);
                IF answer IS NOT NULL THEN RETURN answer; END IF;
                -- Every save of a sheet holds this row first. Lower id first, so two that give to each other can't block each other.
                PERFORM 1 FROM "CosmereHeroStates" WHERE "HeroId" = LEAST(giver, taker) FOR UPDATE;
                PERFORM 1 FROM "CosmereHeroStates" WHERE "HeroId" = GREATEST(giver, taker) FOR UPDATE;

                SELECT s."Id", s."Sheet" INTO mine FROM "CosmereSheets" s WHERE s."HeroId" = giver ORDER BY s."Id" DESC LIMIT 1;
                IF NOT FOUND OR mine."Id" IS DISTINCT FROM seen THEN RETURN 'Changed'; END IF;
                IF jsonb_typeof(mine."Sheet" -> 'Equipment') IS DISTINCT FROM 'array' THEN RETURN 'Unreadable'; END IF;
                IF COALESCE((item ->> 'Worn')::boolean, false) THEN RETURN 'Worn'; END IF;

                -- The pieces come off the matching lines in order; every other line stays as it was.
                FOR entry IN SELECT e.value FROM jsonb_array_elements(mine."Sheet" -> 'Equipment') WITH ORDINALITY e ORDER BY e.ordinality LOOP
                    size := COALESCE((entry ->> 'Quantity')::integer, 1);
                    IF rest > 0 AND app_cosmere_same_item(entry, item) AND NOT COALESCE((entry ->> 'Worn')::boolean, false)
                       AND COALESCE((entry ->> 'Carried')::boolean, true) = COALESCE((item ->> 'Carried')::boolean, true) THEN
                        named := COALESCE(named, btrim(entry ->> 'Name'));
                        IF size > rest THEN
                            kept := kept || jsonb_build_array(jsonb_set(entry, ARRAY['Quantity'], to_jsonb(size - rest)));
                        END IF;
                        rest := rest - LEAST(rest, size);
                    ELSE
                        kept := kept || jsonb_build_array(entry);
                    END IF;
                END LOOP;
                IF quantity < 1 OR rest > 0 THEN RETURN 'NotEnough'; END IF;

                SELECT s."Sheet" INTO theirs FROM "CosmereSheets" s WHERE s."HeroId" = taker ORDER BY s."Id" DESC LIMIT 1;
                IF jsonb_typeof(theirs -> 'Equipment') IS DISTINCT FROM 'array' THEN RETURN 'CannotTake'; END IF;
                added := app_cosmere_put_item(theirs -> 'Equipment', jsonb_set(item, ARRAY['Name'], to_jsonb(named)), quantity);
                IF added IS NULL THEN RETURN 'CannotTake'; END IF;

                SELECT h."CampaignId", h."Name" INTO cid, giver_name FROM "Heroes" h WHERE h."Id" = giver;
                SELECT h."Name" INTO taker_name FROM "Heroes" h WHERE h."Id" = taker;
                what := CASE WHEN quantity = 1 THEN named ELSE quantity || ' × ' || named END;
                PERFORM app_cosmere_new_version(giver, CASE WHEN secret THEN '' ELSE 'Gave ' || what || ' to ' || taker_name END, kept);
                PERFORM app_cosmere_new_version(taker, CASE WHEN secret THEN '' ELSE 'Got ' || what || ' from ' || giver_name END, added);
                INSERT INTO "CampaignLogEntries"
                       ("CampaignId", "UserId", "Kind", "Hidden", "ForHeroId", "CreatedAt", "PayloadJson")
                VALUES (cid, app_user_id(), 'HandOver', secret, CASE WHEN secret THEN taker END, clock_timestamp(),
                        jsonb_build_object('FromHeroId', giver, 'From', giver_name, 'ToHeroId', taker, 'To', taker_name,
                                           'Item', named, 'Quantity', quantity, 'Coin', NULL)::text);
                RETURN 'Given';
            END
            $$;
            """);

        migrationBuilder.Sql($"""
            CREATE FUNCTION app_cosmere_hand_over_money(giver bigint, taker bigint, amount numeric) RETURNS text
            {Checked} AS $$
            DECLARE
                answer text;
                has numeric;
                gets numeric;
            BEGIN
                IF amount IS NULL OR amount <= 0 OR amount <> round(amount, 2) THEN RETURN 'NotAllowed'; END IF;
                answer := app_hand_over_check(giver, taker);
                IF answer IS NOT NULL THEN RETURN answer; END IF;
                PERFORM 1 FROM "CosmereHeroStates" WHERE "HeroId" = LEAST(giver, taker) FOR UPDATE;
                PERFORM 1 FROM "CosmereHeroStates" WHERE "HeroId" = GREATEST(giver, taker) FOR UPDATE;
                SELECT s."Money" INTO has FROM "CosmereHeroStates" s WHERE s."HeroId" = giver;
                SELECT s."Money" INTO gets FROM "CosmereHeroStates" s WHERE s."HeroId" = taker;
                IF has IS NULL OR gets IS NULL THEN RETURN 'NotAllowed'; END IF;
                IF has < amount THEN RETURN 'NotEnough'; END IF;
                IF gets + amount > 9999999 THEN RETURN 'CannotTake'; END IF;
                UPDATE "CosmereHeroStates" SET "UpdatedAt" = clock_timestamp(),
                       "Money" = "Money" + CASE WHEN "HeroId" = giver THEN -amount ELSE amount END
                 WHERE "HeroId" IN (giver, taker);
                INSERT INTO "CampaignLogEntries"
                       ("CampaignId", "UserId", "Kind", "Hidden", "ForHeroId", "CreatedAt", "PayloadJson")
                SELECT f."CampaignId", app_user_id(), 'HandOver', false, NULL, clock_timestamp(),
                       jsonb_build_object('FromHeroId', giver, 'From', f."Name", 'ToHeroId', taker, 'To', t."Name",
                                          'Item', NULL, 'Quantity', 0, 'Coin', NULL, 'Money', amount)::text
                  FROM "Heroes" f, "Heroes" t WHERE f."Id" = giver AND t."Id" = taker;
                RETURN 'Given';
            END
            $$;
            """);

        migrationBuilder.Sql($"""
            CREATE FUNCTION app_cosmere_reveal(hid bigint, item text) RETURNS text
            {Checked} AS $$
            DECLARE
                cid bigint;
                owner_id bigint;
                role text;
                old jsonb;
                lines jsonb;
                wanted text := lower(btrim(item));
            BEGIN
                SELECT h."CampaignId", h."UserId" INTO cid, owner_id FROM "Heroes" h WHERE h."Id" = hid AND h."Game" = 'Cosmere';
                IF NOT FOUND OR app_user_id() IS NULL OR COALESCE(wanted, '') = '' THEN RETURN 'NotAllowed'; END IF;
                IF cid IS NULL THEN
                    IF owner_id IS DISTINCT FROM app_user_id() THEN RETURN 'NotAllowed'; END IF;
                ELSE
                    PERFORM pg_advisory_xact_lock(7007, cid::integer);
                    role := COALESCE(app_campaign_role(cid), '');
                    IF app_campaign_archived(cid) OR NOT (role IN ('Owner','CoDm') OR (owner_id = app_user_id() AND role = 'Player'))
                       OR NOT EXISTS (SELECT 1 FROM "Heroes" h WHERE h."Id" = hid AND h."CampaignId" = cid) THEN
                        RETURN 'NotAllowed';
                    END IF;
                END IF;
                PERFORM 1 FROM "CosmereHeroStates" WHERE "HeroId" = hid FOR UPDATE;

                SELECT s."Sheet" -> 'Equipment' INTO old FROM "CosmereSheets" s WHERE s."HeroId" = hid ORDER BY s."Id" DESC LIMIT 1;
                IF jsonb_typeof(old) IS DISTINCT FROM 'array' THEN RETURN 'Unreadable'; END IF;
                SELECT COALESCE(jsonb_agg(
                           CASE WHEN lower(btrim(l.value ->> 'Name')) = wanted AND COALESCE((l.value ->> 'Secret')::boolean, false)
                                THEN jsonb_set(l.value, ARRAY['Secret'], 'false') ELSE l.value END
                           ORDER BY l.ordinality), '[]'::jsonb)
                  INTO lines FROM jsonb_array_elements(old) WITH ORDINALITY l;
                -- Only a change makes a new version: a second press finds nothing secret.
                IF lines IS DISTINCT FROM old THEN PERFORM app_cosmere_new_version(hid, '', lines); END IF;

                UPDATE "CampaignLogEntries" SET "Hidden" = false, "ForHeroId" = NULL
                 WHERE "CampaignId" = cid AND "ForHeroId" = hid AND lower("PayloadJson"::jsonb ->> 'Item') = wanted;
                RETURN 'Given';
            END
            $$;
            """);

        migrationBuilder.Sql($"""
            CREATE FUNCTION app_cosmere_correct(hid bigint, seen bigint, sheet jsonb, health integer, focus integer, investiture integer,
                day date, title text, body text, secret_body text) RETURNS text
            {Checked} AS $$
            DECLARE
                cid bigint;
                owner_id bigint;
                was text;
                newest record;
                stamp timestamptz;
            BEGIN
                SELECT h."CampaignId", h."UserId" INTO cid, owner_id FROM "Heroes" h WHERE h."Id" = hid AND h."Game" = 'Cosmere';
                IF app_user_id() IS NULL OR cid IS NULL OR owner_id = app_user_id()
                   OR jsonb_typeof(sheet) IS DISTINCT FROM 'object' OR (sheet ->> 'Level')::integer IS NULL OR day IS NULL
                   OR COALESCE(btrim(title), '') = '' OR (body IS NULL AND secret_body IS NULL)
                   OR health IS NULL OR focus IS NULL OR investiture IS NULL OR LEAST(health, focus, investiture) < 0 THEN
                    RETURN 'NotAllowed';
                END IF;
                PERFORM pg_advisory_xact_lock(7007, cid::integer);
                PERFORM pg_advisory_xact_lock(7005, cid::integer);
                IF app_campaign_archived(cid) OR COALESCE(app_campaign_role(cid), '') NOT IN ('Owner','CoDm') THEN
                    RETURN 'NotAllowed';
                END IF;
                SELECT h."Standing" INTO was FROM "Heroes" h WHERE h."Id" = hid AND h."CampaignId" = cid AND h."UserId" = owner_id;
                IF NOT FOUND THEN RETURN 'Gone'; END IF;
                IF was = 'Dead' THEN RETURN 'Dead'; END IF;
                IF EXISTS (SELECT 1 FROM "CampaignSessions" s WHERE s."CampaignId" = cid AND s."EndedAt" IS NULL) THEN
                    RETURN 'InSession';
                END IF;
                PERFORM 1 FROM "CosmereHeroStates" WHERE "HeroId" = hid FOR UPDATE;
                SELECT s."Id", s."Sheet" INTO newest FROM "CosmereSheets" s WHERE s."HeroId" = hid ORDER BY s."Id" DESC LIMIT 1;
                IF NOT FOUND OR newest."Id" IS DISTINCT FROM seen THEN RETURN 'Stale'; END IF;
                IF jsonb_typeof(newest."Sheet") IS DISTINCT FROM 'object' THEN RETURN 'Unreadable'; END IF;

                stamp := clock_timestamp();
                -- A version that only secret changes made says nothing of them.
                INSERT INTO "CosmereSheets" ("HeroId", "Label", "Level", "CreatedAt", "Sheet")
                VALUES (hid, CASE WHEN body IS NULL THEN '' ELSE 'Correction' END, (sheet ->> 'Level')::integer, stamp, sheet);
                UPDATE "CosmereHeroStates" SET "Health" = health, "Focus" = focus, "Investiture" = investiture, "UpdatedAt" = stamp
                 WHERE "HeroId" = hid;
                INSERT INTO "CampaignHistoryEntries"
                       ("CampaignId", "Title", "SessionDate", "Body", "CreatedByUserId", "CreatedAt", "UpdatedAt",
                        "Kind", "Secret", "HeroId")
                SELECT cid, title, day, e.text, app_user_id(), stamp, stamp, 'Correction', e.secret, hid
                  FROM (VALUES (body, false), (secret_body, true)) AS e(text, secret)
                 WHERE e.text IS NOT NULL
                 ORDER BY e.secret;
                RETURN 'Changed';
            END
            $$;
            """);

        foreach (var function in Inner.Concat(Outer)) migrationBuilder.Sql($"REVOKE ALL ON FUNCTION {function} FROM PUBLIC;");
        foreach (var function in Outer) migrationBuilder.Sql($"GRANT EXECUTE ON FUNCTION {function} TO dnd_app;");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        foreach (var function in Outer.Concat(Inner.Reverse())) migrationBuilder.Sql($"DROP FUNCTION {function};");
    }
}
