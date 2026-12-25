using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DndMcpAICsharpFun.Migrations;

/// <summary>
/// One hero hands an item or coins to another: what one loses the other gets, with the log entry, in one checked step. The
/// app sends only which item and how many, never a sheet.
/// </summary>
public partial class _20261225201916_HandOver : Migration
{
    private const string ItemFunction =
        "app_hero_hand_over_item(bigint, bigint, bigint, text, boolean, numeric, boolean, integer)";

    private const string CoinsFunction = "app_hero_hand_over_coins(bigint, bigint, text, integer)";

    // Called by the two above only.
    private const string Check = "app_hand_over_check(bigint, bigint)";
    private const string Line = "app_equipment_line(jsonb)";

    // What C# trims off a name.
    private const string Blank = "E' \\t\\n\\r\\f\\u000B\\u00A0'";

    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        // Who may, the campaign's lock and both state rows; null when the gift may go on.
        migrationBuilder.Sql("""
            CREATE FUNCTION app_hand_over_check(giver bigint, taker bigint) RETURNS text
            LANGUAGE plpgsql SET search_path = public, pg_temp AS $fn$
            DECLARE
                cid bigint;
                owner_id bigint;
                was text;
                role text;
            BEGIN
                IF public.app_user_id() IS NULL OR giver IS NULL OR taker IS NULL OR giver = taker THEN
                    RETURN 'NotAllowed';
                END IF;
                SELECT h."CampaignId" INTO cid FROM public."Heroes" h WHERE h."Id" = giver;
                IF cid IS NULL OR COALESCE(public.app_campaign_role(cid), '') NOT IN ('Owner','CoDm','Player')
                   OR NOT EXISTS (SELECT 1 FROM public."Heroes" h WHERE h."Id" = taker AND h."CampaignId" = cid) THEN
                    RETURN 'NotAllowed';
                END IF;
                -- The lock a new fight and a change of a hero's place take too.
                PERFORM pg_advisory_xact_lock(7007, cid::integer);
                -- Everything is read again: it may have changed while this waited.
                role := COALESCE(public.app_campaign_role(cid), '');
                SELECT h."UserId", h."Standing" INTO owner_id, was FROM public."Heroes" h
                 WHERE h."Id" = giver AND h."CampaignId" = cid;
                IF NOT FOUND OR public.app_campaign_archived(cid)
                   OR NOT (role IN ('Owner','CoDm')
                           OR (role = 'Player' AND owner_id = public.app_user_id() AND was = 'Active'))
                   OR NOT EXISTS (SELECT 1 FROM public."Heroes" h
                                   WHERE h."Id" = taker AND h."CampaignId" = cid AND h."Standing" = 'Active') THEN
                    RETURN 'NotAllowed';
                END IF;
                -- Lower id first, so two heroes that give to each other can't block each other. A fighter that joins takes
                -- its row too, so the answer about the fight holds until the end.
                PERFORM 1 FROM public."HeroStates" WHERE "HeroId" = LEAST(giver, taker) FOR UPDATE;
                PERFORM 1 FROM public."HeroStates" WHERE "HeroId" = GREATEST(giver, taker) FOR UPDATE;
                IF public.app_hero_in_fight(giver) OR public.app_hero_in_fight(taker) THEN RETURN 'InFight'; END IF;
                RETURN NULL;
            END
            $fn$;
            """);

        // An entry of a sheet's equipment as EquipmentLinesConverter reads it; null for one it skips.
        migrationBuilder.Sql($$"""
            CREATE FUNCTION app_equipment_line(entry jsonb) RETURNS jsonb
            LANGUAGE plpgsql IMMUTABLE SET search_path = public, pg_temp AS $fn$
            DECLARE
                p record;
                name text;
                quantity numeric := 1;
                carried boolean := true;
                weight numeric;
                secret boolean := false;
            BEGIN
                IF jsonb_typeof(entry) = 'string' THEN
                    name := entry #>> '{}';
                ELSIF jsonb_typeof(entry) = 'object' THEN
                    FOR p IN SELECT lower(e.key) AS key, e.value, jsonb_typeof(e.value) AS kind FROM jsonb_each(entry) e LOOP
                        CASE p.key
                            WHEN 'name' THEN name := CASE WHEN p.kind = 'string' THEN p.value #>> '{}' END;
                            WHEN 'quantity' THEN
                                quantity := CASE WHEN p.kind = 'number'
                                    THEN trunc(GREATEST(LEAST(p.value::numeric, 9999), 1)) ELSE 1 END;
                            WHEN 'carried' THEN carried := p.value <> 'false'::jsonb;
                            WHEN 'weight' THEN
                                weight := CASE WHEN p.kind = 'number' THEN
                                    CASE WHEN p.value::numeric >= 0 THEN LEAST(p.value::numeric, 100000) END END;
                            WHEN 'secret' THEN secret := p.value <> 'false'::jsonb;
                            ELSE NULL;
                        END CASE;
                    END LOOP;
                END IF;
                name := btrim(name, {{Blank}});
                IF COALESCE(name, '') = '' THEN RETURN NULL; END IF;
                RETURN jsonb_build_object('Name', name, 'Quantity', quantity::integer, 'Carried', carried,
                                          'Weight', weight, 'Secret', secret);
            END
            $fn$;
            """);

        migrationBuilder.Sql($$"""
            CREATE FUNCTION app_hero_hand_over_item(giver bigint, taker bigint, seen bigint, item text, carried boolean,
                weight numeric, secret boolean, quantity integer) RETURNS text
            LANGUAGE plpgsql SECURITY DEFINER SET search_path = public, pg_temp AS $fn$
            DECLARE
                wanted text := lower(btrim(item, {{Blank}}));
                answer text;
                mine record;
                theirs record;
                mine_sheet jsonb;
                their_sheet jsonb;
                mine_lines jsonb;
                their_lines jsonb;
                entry jsonb;
                line jsonb;
                kept jsonb := '[]'::jsonb;
                added jsonb := '[]'::jsonb;
                named text;
                rest integer := quantity;
                taken integer;
                size integer;
                plain integer;
                joined boolean := false;
                folded boolean := false;
                cid bigint;
                giver_name text;
                taker_name text;
                what text;
                stamp timestamptz;
            BEGIN
                IF COALESCE(wanted, '') = '' OR seen IS NULL OR carried IS NULL OR secret IS NULL OR quantity IS NULL THEN
                    RETURN 'NotAllowed';
                END IF;
                answer := public.app_hand_over_check(giver, taker);
                IF answer IS NOT NULL THEN RETURN answer; END IF;

                SELECT s."Id", s."Level", s."CreatedAt", s."CharacterJson" INTO mine
                  FROM public."HeroSnapshots" s WHERE s."HeroId" = giver ORDER BY s."CreatedAt" DESC LIMIT 1;
                IF NOT FOUND OR mine."Id" <> seen THEN RETURN 'Changed'; END IF;
                IF NOT mine."CharacterJson" IS JSON OBJECT THEN RETURN 'Unreadable'; END IF;
                mine_sheet := mine."CharacterJson"::jsonb;
                IF jsonb_typeof(mine_sheet -> 'Equipment') NOT IN ('array','null') THEN RETURN 'Unreadable'; END IF;
                mine_lines := CASE WHEN jsonb_typeof(mine_sheet -> 'Equipment') = 'array'
                    THEN mine_sheet -> 'Equipment' ELSE '[]'::jsonb END;

                -- The pieces come off the matching entries in order; every other entry stays as it was.
                FOR entry IN SELECT e.value FROM jsonb_array_elements(mine_lines) WITH ORDINALITY e ORDER BY e.ordinality LOOP
                    line := public.app_equipment_line(entry);
                    IF rest > 0 AND lower(line ->> 'Name') = wanted
                       AND (line ->> 'Carried')::boolean = carried AND (line ->> 'Secret')::boolean = secret
                       AND (line ->> 'Weight')::numeric IS NOT DISTINCT FROM weight THEN
                        named := COALESCE(named, line ->> 'Name');
                        size := (line ->> 'Quantity')::integer;
                        taken := LEAST(rest, size);
                        rest := rest - taken;
                        IF taken < size THEN
                            kept := kept || jsonb_build_array(jsonb_strip_nulls(line || jsonb_build_object(
                                'Quantity', size - taken, 'Secret', CASE WHEN secret THEN true END)));
                        END IF;
                    ELSE
                        kept := kept || jsonb_build_array(entry);
                    END IF;
                END LOOP;
                IF quantity < 1 OR rest > 0 THEN RETURN 'NotEnough'; END IF;

                -- A worked-out text that names a secret item is hidden from others only while the sheet has a line of that
                -- name, so it goes with the last one.
                IF secret AND jsonb_typeof(mine_sheet #> '{Derived,Breakdowns}') = 'object'
                   AND NOT EXISTS (SELECT 1 FROM jsonb_array_elements(kept) e
                                    WHERE lower(public.app_equipment_line(e.value) ->> 'Name') = wanted) THEN
                    mine_sheet := jsonb_set(mine_sheet, '{Derived,Breakdowns}', COALESCE(
                        (SELECT jsonb_object_agg(b.key, b.value) FROM jsonb_each(mine_sheet #> '{Derived,Breakdowns}') b
                          WHERE COALESCE(strpos(lower(b.value #>> '{}'), wanted), 0) = 0),
                        '{}'::jsonb));
                END IF;

                SELECT s."Level", s."CreatedAt", s."CharacterJson" INTO theirs
                  FROM public."HeroSnapshots" s WHERE s."HeroId" = taker ORDER BY s."CreatedAt" DESC LIMIT 1;
                IF NOT FOUND OR NOT theirs."CharacterJson" IS JSON OBJECT THEN RETURN 'CannotTake'; END IF;
                their_sheet := theirs."CharacterJson"::jsonb;
                IF jsonb_typeof(their_sheet -> 'Equipment') NOT IN ('array','null') THEN RETURN 'CannotTake'; END IF;
                their_lines := CASE WHEN jsonb_typeof(their_sheet -> 'Equipment') = 'array'
                    THEN their_sheet -> 'Equipment' ELSE '[]'::jsonb END;

                -- Equal plain names are one line on the page, so they are counted, and joined, as one. What is given
                -- arrives as carried.
                SELECT count(*) INTO plain FROM jsonb_array_elements(their_lines) e
                 WHERE jsonb_typeof(e.value) = 'string'
                   AND lower(public.app_equipment_line(e.value) ->> 'Name') = wanted AND weight IS NULL AND NOT secret;
                FOR entry IN SELECT e.value FROM jsonb_array_elements(their_lines) WITH ORDINALITY e ORDER BY e.ordinality LOOP
                    line := public.app_equipment_line(entry);
                    IF lower(line ->> 'Name') = wanted
                       AND (line ->> 'Carried')::boolean AND (line ->> 'Secret')::boolean = secret
                       AND (line ->> 'Weight')::numeric IS NOT DISTINCT FROM weight THEN
                        size := CASE WHEN jsonb_typeof(entry) = 'string' THEN plain ELSE (line ->> 'Quantity')::integer END;
                        IF NOT joined AND size + quantity <= 9999 THEN
                            joined := true;
                            folded := jsonb_typeof(entry) = 'string';
                            added := added || jsonb_build_array(jsonb_strip_nulls(line || jsonb_build_object(
                                'Quantity', size + quantity, 'Secret', CASE WHEN secret THEN true END)));
                            CONTINUE;
                        END IF;
                        CONTINUE WHEN folded AND jsonb_typeof(entry) = 'string';
                    END IF;
                    added := added || jsonb_build_array(entry);
                END LOOP;
                IF NOT joined THEN
                    added := added || jsonb_build_array(jsonb_strip_nulls(jsonb_build_object(
                        'Name', named, 'Quantity', quantity, 'Carried', true, 'Weight', weight,
                        'Secret', CASE WHEN secret THEN true END)));
                END IF;

                SELECT h."CampaignId", h."Name" INTO cid, giver_name FROM public."Heroes" h WHERE h."Id" = giver;
                SELECT h."Name" INTO taker_name FROM public."Heroes" h WHERE h."Id" = taker;
                what := CASE WHEN quantity = 1 THEN named ELSE quantity || ' × ' || named END;

                -- Everyone who sees a hero sees the names of its versions, so a secret item has none.
                stamp := GREATEST(clock_timestamp(), mine."CreatedAt" + interval '1 millisecond');
                INSERT INTO public."HeroSnapshots"
                       ("HeroId", "SessionNumber", "SessionLabel", "Level", "CreatedAt", "CharacterJson")
                VALUES (giver, 0, CASE WHEN secret THEN '' ELSE 'Gave ' || what || ' to ' || taker_name END,
                        mine."Level", stamp, jsonb_set(mine_sheet, '{Equipment}', kept)::text);
                UPDATE public."HeroStates" SET "UpdatedAt" = stamp WHERE "HeroId" = giver;

                stamp := GREATEST(clock_timestamp(), theirs."CreatedAt" + interval '1 millisecond');
                INSERT INTO public."HeroSnapshots"
                       ("HeroId", "SessionNumber", "SessionLabel", "Level", "CreatedAt", "CharacterJson")
                VALUES (taker, 0, CASE WHEN secret THEN '' ELSE 'Got ' || what || ' from ' || giver_name END,
                        theirs."Level", stamp, jsonb_set(their_sheet, '{Equipment}', added)::text);
                UPDATE public."HeroStates" SET "UpdatedAt" = stamp WHERE "HeroId" = taker;

                INSERT INTO public."CampaignLogEntries"
                       ("CampaignId", "UserId", "Kind", "Hidden", "ForHeroId", "CreatedAt", "PayloadJson")
                VALUES (cid, public.app_user_id(), 'HandOver', secret, CASE WHEN secret THEN taker END, clock_timestamp(),
                        jsonb_build_object('FromHeroId', giver, 'From', giver_name, 'ToHeroId', taker, 'To', taker_name,
                                           'Item', named, 'Quantity', quantity, 'Coin', NULL)::text);
                RETURN 'Given';
            END
            $fn$;
            """);
        Grant(migrationBuilder, ItemFunction);

        migrationBuilder.Sql("""
            CREATE FUNCTION app_hero_hand_over_coins(giver bigint, taker bigint, coin text, amount integer) RETURNS text
            LANGUAGE plpgsql SECURITY DEFINER SET search_path = public, pg_temp AS $fn$
            DECLARE
                answer text;
                has integer;
                holds integer;
                cid bigint;
                giver_name text;
                taker_name text;
            BEGIN
                IF coin IS NULL OR coin NOT IN ('Copper','Silver','Electrum','Gold','Platinum') OR amount IS NULL THEN
                    RETURN 'NotAllowed';
                END IF;
                answer := public.app_hand_over_check(giver, taker);
                IF answer IS NOT NULL THEN RETURN answer; END IF;

                SELECT CASE coin WHEN 'Copper' THEN s."Coins_Copper" WHEN 'Silver' THEN s."Coins_Silver"
                                 WHEN 'Electrum' THEN s."Coins_Electrum" WHEN 'Gold' THEN s."Coins_Gold"
                                 ELSE s."Coins_Platinum" END
                  INTO has FROM public."HeroStates" s WHERE s."HeroId" = giver;
                IF amount < 1 OR has IS NULL OR has < amount THEN RETURN 'NotEnough'; END IF;
                SELECT CASE coin WHEN 'Copper' THEN s."Coins_Copper" WHEN 'Silver' THEN s."Coins_Silver"
                                 WHEN 'Electrum' THEN s."Coins_Electrum" WHEN 'Gold' THEN s."Coins_Gold"
                                 ELSE s."Coins_Platinum" END
                  INTO holds FROM public."HeroStates" s WHERE s."HeroId" = taker;
                -- The most a purse holds (Coins.Max).
                IF holds IS NULL OR holds + amount > 1000000 THEN RETURN 'CannotTake'; END IF;

                UPDATE public."HeroStates" s SET
                    "Coins_Copper" = s."Coins_Copper"
                        + CASE WHEN coin <> 'Copper' THEN 0 WHEN s."HeroId" = giver THEN -amount ELSE amount END,
                    "Coins_Silver" = s."Coins_Silver"
                        + CASE WHEN coin <> 'Silver' THEN 0 WHEN s."HeroId" = giver THEN -amount ELSE amount END,
                    "Coins_Electrum" = s."Coins_Electrum"
                        + CASE WHEN coin <> 'Electrum' THEN 0 WHEN s."HeroId" = giver THEN -amount ELSE amount END,
                    "Coins_Gold" = s."Coins_Gold"
                        + CASE WHEN coin <> 'Gold' THEN 0 WHEN s."HeroId" = giver THEN -amount ELSE amount END,
                    "Coins_Platinum" = s."Coins_Platinum"
                        + CASE WHEN coin <> 'Platinum' THEN 0 WHEN s."HeroId" = giver THEN -amount ELSE amount END,
                    "UpdatedAt" = clock_timestamp()
                 WHERE s."HeroId" IN (giver, taker);

                SELECT h."CampaignId", h."Name" INTO cid, giver_name FROM public."Heroes" h WHERE h."Id" = giver;
                SELECT h."Name" INTO taker_name FROM public."Heroes" h WHERE h."Id" = taker;
                INSERT INTO public."CampaignLogEntries"
                       ("CampaignId", "UserId", "Kind", "Hidden", "CreatedAt", "PayloadJson")
                VALUES (cid, public.app_user_id(), 'HandOver', false, clock_timestamp(),
                        jsonb_build_object('FromHeroId', giver, 'From', giver_name, 'ToHeroId', taker, 'To', taker_name,
                                           'Item', NULL, 'Quantity', amount, 'Coin', coin)::text);
                RETURN 'Given';
            END
            $fn$;
            """);
        Grant(migrationBuilder, CoinsFunction);

        foreach (var function in new[] { Check, Line })
            migrationBuilder.Sql($"REVOKE ALL ON FUNCTION {function} FROM PUBLIC;");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        foreach (var function in new[] { ItemFunction, CoinsFunction, Check, Line })
            migrationBuilder.Sql($"DROP FUNCTION {function};");
        // An older app can't read the kind's name. System mode: the log is under forced row-level security.
        migrationBuilder.Sql("""SELECT set_config('app.mode', 'system', true);""");
        migrationBuilder.Sql("""DELETE FROM "CampaignLogEntries" WHERE "Kind" = 'HandOver';""");
    }

    private static void Grant(MigrationBuilder migrationBuilder, string function)
    {
        migrationBuilder.Sql($"REVOKE ALL ON FUNCTION {function} FROM PUBLIC;");
        migrationBuilder.Sql($"GRANT EXECUTE ON FUNCTION {function} TO dnd_app;");
    }
}