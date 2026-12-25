using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DndMcpAICsharpFun.Migrations;

/// <summary>
/// A given item takes the used charges of its copies with it: <c>app_hero_hand_over_item</c> gets the positions of the
/// copies that go. The function is written once here, with and without them, so <see cref="Down"/> restores the one of
/// <c>HandOver</c>. Its checks are those of <c>HandOver</c>.
/// </summary>
public partial class _20261225220047_HandOverCharges : Migration
{
    private const string Without =
        "app_hero_hand_over_item(bigint, bigint, bigint, text, boolean, numeric, boolean, integer)";

    private const string With =
        "app_hero_hand_over_item(bigint, bigint, bigint, text, boolean, numeric, boolean, integer, integer[])";

    // What C# trims off a name.
    private const string Blank = "E' \\t\\n\\r\\f\\u000B\\u00A0'";

    // ItemChargeRules.MostCopies: what lies beyond has no counter and is full.
    private const int MostCopies = 20;

    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder) =>
        Replace(migrationBuilder, Without, With, charges: true);

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder) =>
        Replace(migrationBuilder, With, Without, charges: false);

    private static void Replace(MigrationBuilder migrationBuilder, string old, string next, bool charges)
    {
        migrationBuilder.Sql($"DROP FUNCTION {old};");
        migrationBuilder.Sql(ItemFunction(charges));
        migrationBuilder.Sql($"REVOKE ALL ON FUNCTION {next} FROM PUBLIC;");
        migrationBuilder.Sql($"GRANT EXECUTE ON FUNCTION {next} TO dnd_app;");
    }

    private static string ItemFunction(bool charges)
    {
        string Charges(string sql) => charges ? sql : "";

        return $$"""
            CREATE FUNCTION app_hero_hand_over_item(giver bigint, taker bigint, seen bigint, item text, carried boolean,
                weight numeric, secret boolean, quantity integer{{Charges(", copies integer[]")}}) RETURNS text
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
                {{Charges(ChargeVariables)}}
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
                    {{Charges(CountMine)}}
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
                {{Charges(CheckPositions)}}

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
                    {{Charges(CountTheirs)}}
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
                {{Charges(MoveCharges)}}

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
            """;
    }

    // Copies of the given name and secret mark, on all its lines: a position names one of them.
    private const string ChargeVariables = """
        held integer := 0;
        had integer := 0;
        chosen integer[];
        used jsonb;
        moved jsonb;
        remaining jsonb;
        received jsonb;
        holding record;
        """;

    private const string CountMine = """
        IF lower(line ->> 'Name') = wanted AND (line ->> 'Secret')::boolean = secret THEN
            held := held + (line ->> 'Quantity')::integer;
        END IF;
        """;

    private const string CountTheirs = """
        IF lower(line ->> 'Name') = wanted AND (line ->> 'Secret')::boolean = secret THEN
            had := had + (line ->> 'Quantity')::integer;
        END IF;
        """;

    // As many positions as pieces, each a different copy the giver has.
    private const string CheckPositions = """
        IF copies IS NOT NULL AND (cardinality(copies) <> quantity
           OR (SELECT count(DISTINCT c) FROM unnest(copies) c WHERE c >= 0 AND c < held) <> quantity) THEN
            RETURN 'Changed';
        END IF;
        """;

    // Before the versions are written, so the trigger on them finds both states fitting the sheets. A position without a
    // stored copy is a full one.
    private static readonly string MoveCharges = $$"""
        chosen := COALESCE(copies, ARRAY(SELECT generate_series(held - quantity, held - 1)));
        SELECT COALESCE((SELECT e.value -> 'Copies' FROM jsonb_array_elements(s."ItemCharges") e
                          WHERE lower(btrim(e.value ->> 'Name', {{Blank}})) = wanted
                            AND (e.value ->> 'Secret')::boolean = secret LIMIT 1), '[]'::jsonb)
          INTO used FROM public."HeroStates" s WHERE s."HeroId" = giver;
        SELECT jsonb_agg(COALESCE(used -> p, '{"Spent":0,"Gone":false}'::jsonb) ORDER BY p)
          INTO moved FROM unnest(chosen) p;
        SELECT COALESCE(jsonb_agg(COALESCE(used -> i, '{"Spent":0,"Gone":false}'::jsonb) ORDER BY i), '[]'::jsonb)
          INTO remaining FROM generate_series(0, LEAST(held, {{MostCopies}}) - 1) i WHERE i <> ALL (chosen);
        remaining := remaining || COALESCE((SELECT jsonb_agg('{"Spent":0,"Gone":false}'::jsonb)
            FROM generate_series(1, LEAST(held - quantity, {{MostCopies}}) - jsonb_array_length(remaining))), '[]'::jsonb);

        SELECT COALESCE((SELECT e.value -> 'Copies' FROM jsonb_array_elements(s."ItemCharges") e
                          WHERE lower(btrim(e.value ->> 'Name', {{Blank}})) = wanted
                            AND (e.value ->> 'Secret')::boolean = secret LIMIT 1), '[]'::jsonb)
          INTO used FROM public."HeroStates" s WHERE s."HeroId" = taker;
        SELECT jsonb_agg(k.piece ORDER BY k.side, k.place) INTO received FROM (
            SELECT 0 AS side, i::bigint AS place, COALESCE(used -> i, '{"Spent":0,"Gone":false}'::jsonb) AS piece
              FROM generate_series(0, LEAST(had, {{MostCopies}}) - 1) i
            UNION ALL
            SELECT 1, m.ordinality, m.value FROM jsonb_array_elements(moved) WITH ORDINALITY m
            ORDER BY side, place LIMIT {{MostCopies}}) k;

        -- An item with every copy full has no entry.
        FOR holding IN SELECT * FROM (VALUES (giver, remaining), (taker, received)) v(hero, list) LOOP
            UPDATE public."HeroStates" s SET "ItemCharges" =
                COALESCE((SELECT jsonb_agg(e.value ORDER BY e.ordinality)
                            FROM jsonb_array_elements(s."ItemCharges") WITH ORDINALITY e
                           WHERE lower(btrim(e.value ->> 'Name', {{Blank}})) <> wanted
                              OR (e.value ->> 'Secret')::boolean <> secret), '[]'::jsonb)
                || CASE WHEN EXISTS (SELECT 1 FROM jsonb_array_elements(holding.list) c
                                      WHERE (c.value ->> 'Spent')::integer > 0 OR (c.value ->> 'Gone')::boolean)
                        THEN jsonb_build_array(jsonb_build_object('Name', named, 'Secret', secret, 'Copies', holding.list))
                        ELSE '[]'::jsonb END
             WHERE s."HeroId" = holding.hero;
        END LOOP;
        """;
}