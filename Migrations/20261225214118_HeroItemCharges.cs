using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DndMcpAICsharpFun.Migrations;

/// <summary>
/// Used item charges on <c>HeroStates</c>, and the trigger that keeps them in step with the sheet. Sheets are written by
/// the app and by several database functions; the trigger covers them all. An entry holds one place for each copy of
/// the sheet, so a copy that goes can be told from the others.
/// </summary>
public partial class _20261225214118_HeroItemCharges : Migration
{
    private const string Counts = "app_sheet_item_counts(text)";
    private const string Fit = "app_hero_item_charges_fit()";

    // What C# trims off a name.
    private const string Blank = "E' \\t\\n\\r\\f\\u000B\\u00A0'";

    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<string>(
            name: "ItemCharges",
            table: "HeroStates",
            type: "jsonb",
            nullable: false,
            defaultValueSql: "'[]'::jsonb");

        // How many of each item a sheet holds, by the secret mark ('0' open, '1' secret) and the lower-case name, at
        // most ItemChargeRules.MostCopies (20); null for a sheet whose equipment can't be read.
        migrationBuilder.Sql("""
            CREATE FUNCTION app_sheet_item_counts(sheet text) RETURNS jsonb
            LANGUAGE plpgsql IMMUTABLE SET search_path = public, pg_temp AS $fn$
            DECLARE
                doc jsonb;
            BEGIN
                IF sheet IS NOT JSON OBJECT THEN RETURN NULL; END IF;
                doc := sheet::jsonb;
                IF jsonb_typeof(doc -> 'Equipment') NOT IN ('array','null') THEN RETURN NULL; END IF;
                RETURN (
                    SELECT COALESCE(jsonb_object_agg(k.item, k.quantity), '{}'::jsonb) FROM (
                        SELECT CASE WHEN (l.line ->> 'Secret')::boolean THEN '1' ELSE '0' END
                                   || lower(l.line ->> 'Name') AS item,
                               LEAST(sum((l.line ->> 'Quantity')::integer), 20) AS quantity
                          FROM (SELECT public.app_equipment_line(e.value) AS line
                                  FROM jsonb_array_elements(CASE WHEN jsonb_typeof(doc -> 'Equipment') = 'array'
                                           THEN doc -> 'Equipment' ELSE '[]'::jsonb END) e) l
                         WHERE l.line IS NOT NULL
                         GROUP BY 1) k);
            END
            $fn$;
            """);

        // SECURITY DEFINER: whoever writes a version, the hero's state follows it.
        migrationBuilder.Sql($$"""
            CREATE FUNCTION app_hero_item_charges_fit() RETURNS trigger
            LANGUAGE plpgsql SECURITY DEFINER SET search_path = public, pg_temp AS $fn$
            DECLARE
                unused CONSTANT jsonb := '{"Spent":0,"Gone":false}';
                stored jsonb;
                fitted jsonb := '[]'::jsonb;
                now_counts jsonb;
                was_counts jsonb;
                version record;
                item record;
                -- Index 1 is the open items of a name, 2 the secret ones.
                copies jsonb[];
                counts integer[];
                had integer[];
                key text;
                side integer;
                other integer;
                excess integer;
                moves integer;
                moved jsonb;
            BEGIN
                SELECT s."ItemCharges" INTO stored FROM public."HeroStates" s
                 WHERE s."HeroId" = NEW."HeroId" FOR UPDATE;
                IF stored IS NULL OR stored = '[]'::jsonb THEN RETURN NULL; END IF;
                now_counts := public.app_sheet_item_counts(NEW."CharacterJson");
                IF now_counts IS NULL THEN RETURN NULL; END IF;
                -- The newest earlier version that can be read says how many there were.
                FOR version IN SELECT s."CharacterJson" FROM public."HeroSnapshots" s
                                WHERE s."HeroId" = NEW."HeroId" AND s."Id" <> NEW."Id"
                                ORDER BY s."CreatedAt" DESC, s."Id" DESC LOOP
                    was_counts := public.app_sheet_item_counts(version."CharacterJson");
                    EXIT WHEN was_counts IS NOT NULL;
                END LOOP;

                FOR item IN
                    SELECT lower(btrim(e.value ->> 'Name', {{Blank}})) AS wanted,
                           (array_agg(e.value ->> 'Name' ORDER BY e.ordinality))[1] AS name
                      FROM jsonb_array_elements(stored) WITH ORDINALITY e
                     GROUP BY 1 ORDER BY min(e.ordinality)
                LOOP
                    FOR side IN 1..2 LOOP
                        key := (side - 1)::text || item.wanted;
                        copies[side] := COALESCE((
                            SELECT e.value -> 'Copies' FROM jsonb_array_elements(stored) WITH ORDINALITY e
                             WHERE lower(btrim(e.value ->> 'Name', {{Blank}})) = item.wanted
                               AND (e.value ->> 'Secret')::boolean = (side = 2)
                             ORDER BY e.ordinality LIMIT 1), '[]'::jsonb);
                        counts[side] := COALESCE((now_counts ->> key)::integer, 0);
                        had[side] := CASE WHEN was_counts IS NULL THEN jsonb_array_length(copies[side])
                                          ELSE COALESCE((was_counts ->> key)::integer, 0) END;
                    END LOOP;

                    FOR side IN 1..2 LOOP
                        other := 3 - side;
                        excess := jsonb_array_length(copies[side]) - counts[side];
                        CONTINUE WHEN excess <= 0;
                        -- Into the places the other mark gained (a reveal), never onto a copy that was there before.
                        moves := LEAST(excess, GREATEST(counts[other] - had[other], 0));

                        -- What can't move goes: destroyed copies first, then the last ones.
                        copies[side] := (
                            SELECT COALESCE(jsonb_agg(k.value ORDER BY k.ordinality), '[]'::jsonb) FROM (
                                SELECT e.value, e.ordinality FROM jsonb_array_elements(copies[side]) WITH ORDINALITY e
                                 ORDER BY (e.value ->> 'Gone')::boolean, e.ordinality
                                 LIMIT counts[side] + moves) k);

                        CONTINUE WHEN moves = 0;
                        SELECT COALESCE(jsonb_agg(e.value ORDER BY e.ordinality), '[]'::jsonb) INTO moved
                          FROM jsonb_array_elements(copies[side]) WITH ORDINALITY e WHERE e.ordinality > counts[side];
                        copies[side] := (
                            SELECT COALESCE(jsonb_agg(e.value ORDER BY e.ordinality), '[]'::jsonb)
                              FROM jsonb_array_elements(copies[side]) WITH ORDINALITY e
                             WHERE e.ordinality <= counts[side]);
                        copies[other] := copies[other] || COALESCE((
                            SELECT jsonb_agg(unused)
                              FROM generate_series(1, had[other] - jsonb_array_length(copies[other]))), '[]'::jsonb)
                            || moved;
                    END LOOP;

                    FOR side IN 1..2 LOOP
                        copies[side] := copies[side] || COALESCE((
                            SELECT jsonb_agg(unused)
                              FROM generate_series(1, counts[side] - jsonb_array_length(copies[side]))), '[]'::jsonb);
                        -- An item with every copy full has no entry.
                        IF EXISTS (SELECT 1 FROM jsonb_array_elements(copies[side]) c
                                    WHERE (c.value ->> 'Spent')::integer > 0 OR (c.value ->> 'Gone')::boolean) THEN
                            fitted := fitted || jsonb_build_array(jsonb_build_object(
                                'Name', item.name, 'Secret', side = 2, 'Copies', copies[side]));
                        END IF;
                    END LOOP;
                END LOOP;

                IF fitted <> stored THEN
                    UPDATE public."HeroStates" SET "ItemCharges" = fitted, "UpdatedAt" = clock_timestamp()
                     WHERE "HeroId" = NEW."HeroId";
                END IF;
                RETURN NULL;
            END
            $fn$;
            """);
        migrationBuilder.Sql($"REVOKE ALL ON FUNCTION {Counts} FROM PUBLIC, dnd_app;");
        migrationBuilder.Sql($"REVOKE ALL ON FUNCTION {Fit} FROM PUBLIC, dnd_app;");
        migrationBuilder.Sql("""
            CREATE TRIGGER "HeroSnapshots_item_charges" AFTER INSERT ON "HeroSnapshots"
            FOR EACH ROW EXECUTE FUNCTION app_hero_item_charges_fit();
            """);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.Sql("""DROP TRIGGER "HeroSnapshots_item_charges" ON "HeroSnapshots";""");
        migrationBuilder.Sql($"DROP FUNCTION {Fit};");
        migrationBuilder.Sql($"DROP FUNCTION {Counts};");
        migrationBuilder.DropColumn(
            name: "ItemCharges",
            table: "HeroStates");
    }
}