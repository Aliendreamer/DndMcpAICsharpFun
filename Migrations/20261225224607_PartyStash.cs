using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace DndMcpAICsharpFun.Migrations;

/// <summary>
/// The party's stash, with its row-level security: members and admins read it (a watcher of a public campaign does not),
/// the Owner and Co-DMs of a live campaign write it. <c>app_hero_receive</c> adds several items and experience to a hero
/// in one new version, with the checks, rights and search path of <c>app_hero_give</c>.
/// </summary>
public partial class _20261225224607_PartyStash : Migration
{
    private const string Receive = "app_hero_receive(bigint, bigint, jsonb, integer)";

    // What C# trims off a name.
    private const string Blank = "E' \\t\\n\\r\\f\\u000B\\u00A0'";

    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "CampaignStashes",
            columns: table => new
            {
                CampaignId = table.Column<long>(type: "bigint", nullable: false),
                UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                Coins_Copper = table.Column<int>(type: "integer", nullable: false),
                Coins_Electrum = table.Column<int>(type: "integer", nullable: false),
                Coins_Gold = table.Column<int>(type: "integer", nullable: false),
                Coins_Platinum = table.Column<int>(type: "integer", nullable: false),
                Coins_Silver = table.Column<int>(type: "integer", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_CampaignStashes", x => x.CampaignId);
                table.CheckConstraint("CK_CampaignStashes_Coins", "\"Coins_Copper\" BETWEEN 0 AND 1000000 AND \"Coins_Silver\" BETWEEN 0 AND 1000000 AND \"Coins_Electrum\" BETWEEN 0 AND 1000000 AND \"Coins_Gold\" BETWEEN 0 AND 1000000 AND \"Coins_Platinum\" BETWEEN 0 AND 1000000");
                table.ForeignKey(
                    name: "FK_CampaignStashes_Campaigns_CampaignId",
                    column: x => x.CampaignId,
                    principalTable: "Campaigns",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "CampaignStashItems",
            columns: table => new
            {
                Id = table.Column<long>(type: "bigint", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                CampaignId = table.Column<long>(type: "bigint", nullable: false),
                Name = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                Quantity = table.Column<int>(type: "integer", nullable: false),
                AddedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_CampaignStashItems", x => x.Id);
                table.CheckConstraint("CK_CampaignStashItems_Name", "char_length(\"Name\") BETWEEN 1 AND 200");
                table.CheckConstraint("CK_CampaignStashItems_Quantity", "\"Quantity\" BETWEEN 1 AND 999");
                table.ForeignKey(
                    name: "FK_CampaignStashItems_Campaigns_CampaignId",
                    column: x => x.CampaignId,
                    principalTable: "Campaigns",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateIndex(
            name: "IX_CampaignStashItems_CampaignId_Id",
            table: "CampaignStashItems",
            columns: new[] { "CampaignId", "Id" });

        const string read = "app_is_system() OR app_is_definer() OR app_is_admin() OR app_campaign_belongs(\"CampaignId\")";
        const string write = "app_is_system() OR app_is_definer() OR (NOT app_campaign_archived(\"CampaignId\") " +
                             "AND app_campaign_role(\"CampaignId\") IN ('Owner','CoDm'))";

        // The coins' row goes only with its campaign.
        foreach (var (table, rights) in new[]
                 {
                     ("CampaignStashes", "SELECT, INSERT, UPDATE"),
                     ("CampaignStashItems", "SELECT, INSERT, UPDATE, DELETE"),
                 })
        {
            migrationBuilder.Sql($"""REVOKE ALL ON TABLE "{table}" FROM PUBLIC, dnd_app;""");
            migrationBuilder.Sql($"""GRANT {rights} ON TABLE "{table}" TO dnd_app;""");
            migrationBuilder.Sql($"""ALTER TABLE "{table}" ENABLE ROW LEVEL SECURITY;""");
            migrationBuilder.Sql($"""ALTER TABLE "{table}" FORCE ROW LEVEL SECURITY;""");
            migrationBuilder.Sql($"""CREATE POLICY "{table}_select" ON "{table}" FOR SELECT USING ({read});""");
            migrationBuilder.Sql($"""CREATE POLICY "{table}_insert" ON "{table}" FOR INSERT WITH CHECK ({write});""");
            migrationBuilder.Sql(
                $"""CREATE POLICY "{table}_update" ON "{table}" FOR UPDATE USING ({write}) WITH CHECK ({write});""");
        }

        migrationBuilder.Sql(
            $"""CREATE POLICY "CampaignStashItems_delete" ON "CampaignStashItems" FOR DELETE USING ({write});""");

        // The log tells what goes in and out, so its stash entries are read by whoever reads the stash: this narrows the
        // log's own policy, which lets a watcher of a public campaign read. Never queue long behind a running query.
        migrationBuilder.Sql("SET LOCAL lock_timeout = '3s';");
        migrationBuilder.Sql($"""
            CREATE POLICY "CampaignLogEntries_select_stash" ON "CampaignLogEntries" AS RESTRICTIVE FOR SELECT
                USING ("Kind" <> 'Stash' OR {read});
            """);

        migrationBuilder.Sql($$"""
            CREATE FUNCTION app_hero_receive(hid bigint, seen bigint, items jsonb, xp integer) RETURNS text
            LANGUAGE plpgsql SECURITY DEFINER SET search_path = public, pg_temp AS $fn$
            DECLARE
                cid bigint;
                newest record;
                sheet jsonb;
                given jsonb := COALESCE(items, '[]'::jsonb);
                lines jsonb;
                label text;
                stamp timestamptz;
            BEGIN
                SELECT h."CampaignId" INTO cid FROM public."Heroes" h WHERE h."Id" = hid;
                IF public.app_user_id() IS NULL OR cid IS NULL OR public.app_campaign_archived(cid)
                   OR NOT COALESCE(public.app_campaign_role(cid), '') IN ('Owner','CoDm')
                   OR xp IS NULL OR xp NOT BETWEEN 0 AND 1000000 OR jsonb_typeof(given) <> 'array' THEN
                    RETURN 'NotAllowed';
                END IF;
                IF jsonb_array_length(given) > 50 OR (jsonb_array_length(given) = 0 AND xp = 0)
                   OR EXISTS (SELECT 1 FROM jsonb_array_elements(given) e WHERE CASE
                        WHEN jsonb_typeof(e.value) <> 'object' THEN true
                        ELSE jsonb_typeof(e.value -> 'Name') IS DISTINCT FROM 'string'
                            OR btrim(e.value ->> 'Name', {{Blank}}) = '' OR length(e.value ->> 'Name') > 200
                            OR jsonb_typeof(e.value -> 'Secret') IS DISTINCT FROM 'boolean'
                            OR jsonb_typeof(e.value -> 'Quantity') IS DISTINCT FROM 'number'
                            OR (e.value ->> 'Quantity') !~ '^[1-9][0-9]{0,2}$'
                        END) THEN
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

                IF xp > 0 THEN
                    IF jsonb_typeof(sheet -> 'ExperiencePoints') <> 'number' THEN RETURN 'Unreadable'; END IF;
                    sheet := jsonb_set(sheet, '{ExperiencePoints}', to_jsonb(
                        LEAST(COALESCE((sheet ->> 'ExperiencePoints')::numeric, 0) + xp, 2147483647)));
                END IF;

                IF jsonb_array_length(given) > 0 THEN
                    -- A plain name stays a plain line; a secret item and a quantity need the object.
                    SELECT jsonb_agg(CASE
                               WHEN NOT (l.value ->> 'Secret')::boolean AND (l.value ->> 'Quantity') = '1'
                               THEN to_jsonb(btrim(l.value ->> 'Name', {{Blank}}))
                               ELSE jsonb_build_object('Name', btrim(l.value ->> 'Name', {{Blank}}),
                                        'Quantity', (l.value ->> 'Quantity')::integer, 'Carried', true)
                                    || CASE WHEN (l.value ->> 'Secret')::boolean
                                            THEN '{"Secret":true}'::jsonb ELSE '{}'::jsonb END
                               END ORDER BY l.ordinality)
                      INTO lines FROM jsonb_array_elements(given) WITH ORDINALITY AS l;
                    sheet := jsonb_set(sheet, '{Equipment}',
                        CASE WHEN jsonb_typeof(sheet -> 'Equipment') = 'array' THEN sheet -> 'Equipment' ELSE '[]'::jsonb END
                        || lines);
                END IF;

                -- Everyone who sees the hero sees the names of its versions: no item is named, secret ones not hinted at.
                label := CASE
                    WHEN EXISTS (SELECT 1 FROM jsonb_array_elements(given) e
                                  WHERE NOT (e.value ->> 'Secret')::boolean) THEN 'Treasure'
                    WHEN xp > 0 THEN 'Experience'
                    ELSE '' END;
                stamp := GREATEST(clock_timestamp(), newest."CreatedAt" + interval '1 millisecond');
                INSERT INTO public."HeroSnapshots"
                       ("HeroId", "SessionNumber", "SessionLabel", "Level", "CreatedAt", "CharacterJson")
                VALUES (hid, 0, label, newest."Level", stamp, sheet::text);
                UPDATE public."HeroStates" SET "UpdatedAt" = stamp WHERE "HeroId" = hid;
                RETURN 'Given';
            END
            $fn$;
            """);
        migrationBuilder.Sql($"REVOKE ALL ON FUNCTION {Receive} FROM PUBLIC;");
        migrationBuilder.Sql($"GRANT EXECUTE ON FUNCTION {Receive} TO dnd_app;");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.Sql($"DROP FUNCTION {Receive};");
        migrationBuilder.Sql("""DROP POLICY "CampaignLogEntries_select_stash" ON "CampaignLogEntries";""");
        // System mode: the log is under forced row-level security.
        migrationBuilder.Sql("""SELECT set_config('app.mode', 'system', true);""");
        // The older app does not know these kinds.
        migrationBuilder.Sql("""DELETE FROM "CampaignLogEntries" WHERE "Kind" IN ('Stash', 'Experience');""");

        // The policies go with their tables.
        migrationBuilder.DropTable(
            name: "CampaignStashes");

        migrationBuilder.DropTable(
            name: "CampaignStashItems");
    }
}