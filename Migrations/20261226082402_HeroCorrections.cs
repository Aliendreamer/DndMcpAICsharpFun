using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DndMcpAICsharpFun.Migrations;

/// <summary>
/// The DM corrects a hero: automatic entries in the History that nobody changes, <c>app_correct_hero</c>, and a Co-DM no
/// longer writes the Owner's hero.
/// </summary>
public partial class _20261226082402_HeroCorrections : Migration
{
    private const string Table = "\"CampaignHistoryEntries\"";
    private const string Sys = "app_is_system() OR app_is_definer()";
    private const string Member = "app_is_admin() OR app_campaign_role(\"CampaignId\") IS NOT NULL";
    private const string Dm = "app_campaign_role(\"CampaignId\") IN ('Owner','CoDm')";
    private const string DmLive = "NOT app_campaign_archived(\"CampaignId\") AND " + Dm;
    private const string Mine = "\"Kind\" = 'Written' AND NOT \"Secret\" AND \"HeroId\" IS NULL";

    // A secret entry is read by the DMs, admins and the hero's owner while the hero and they are in the campaign.
    private const string ReadSecret =
        "(NOT \"Secret\" OR app_is_admin() OR " + Dm + " OR EXISTS (SELECT 1 FROM \"Heroes\" h " +
        "WHERE h.\"Id\" = \"CampaignHistoryEntries\".\"HeroId\" AND h.\"UserId\" = app_user_id() " +
        "AND h.\"CampaignId\" = \"CampaignHistoryEntries\".\"CampaignId\"))";

    private const string Correct =
        "app_correct_hero(bigint, bigint, text, integer, integer, integer, date, text, text, text)";

    private const string CorrectedSince = "app_hero_corrected_since(bigint, bigint)";

    // Who writes a hero's rows: its owner while they play there. Before this migration a Co-DM wrote the Owner's too.
    private const string OwnHero = "hero_user = app_user_id() AND app_campaign_role(cid) IN ('Owner','CoDm','Player')";

    private const string CoDmToo =
        "(" + OwnHero + ") OR (app_campaign_role(cid) = 'CoDm' AND hero_user = app_campaign_owner(cid))";

    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        // Never queue behind a running query for long: every later query of the table would wait behind this one.
        migrationBuilder.Sql("SET LOCAL lock_timeout = '3s';");

        migrationBuilder.AddColumn<long>(
            name: "HeroId",
            table: "CampaignHistoryEntries",
            type: "bigint",
            nullable: true);

        migrationBuilder.AddColumn<string>(
            name: "Kind",
            table: "CampaignHistoryEntries",
            type: "character varying(16)",
            maxLength: 16,
            nullable: false,
            defaultValue: "Written");

        migrationBuilder.AddColumn<bool>(
            name: "Secret",
            table: "CampaignHistoryEntries",
            type: "boolean",
            nullable: false,
            defaultValue: false);

        migrationBuilder.CreateIndex(
            name: "IX_CampaignHistoryEntries_HeroId",
            table: "CampaignHistoryEntries",
            column: "HeroId");

        migrationBuilder.AddForeignKey(
            name: "FK_CampaignHistoryEntries_Heroes_HeroId",
            table: "CampaignHistoryEntries",
            column: "HeroId",
            principalTable: "Heroes",
            principalColumn: "Id",
            onDelete: ReferentialAction.SetNull);

        Policies(
            migrationBuilder,
            select: $"{Sys} OR (({Member}) AND {ReadSecret})",
            insert: $"{Sys} OR ({DmLive} AND \"CreatedByUserId\" = app_user_id() AND {Mine})",
            write: $"{Sys} OR ({DmLive} AND {Mine})");
        HeroWritable(migrationBuilder, OwnHero);

        // Version, hit points and the History's entries together. The texts are written by the app; who reads them is the
        // policy's to say. The locks go 7007, 7005, the hero's state row.
        migrationBuilder.Sql("""
            CREATE FUNCTION app_correct_hero(hid bigint, seen bigint, sheet text, level integer, hp integer,
                temp integer, day date, title text, body text, secret_body text) RETURNS text
            LANGUAGE plpgsql SECURITY DEFINER SET search_path = public, pg_temp AS $fn$
            DECLARE
                cid bigint;
                owner_id bigint;
                standing text;
                state record;
                newest record;
                stamp timestamptz;
            BEGIN
                SELECT h."CampaignId", h."UserId" INTO cid, owner_id FROM public."Heroes" h WHERE h."Id" = hid;
                IF public.app_user_id() IS NULL OR cid IS NULL OR owner_id = public.app_user_id()
                   OR public.app_campaign_archived(cid)
                   OR NOT COALESCE(public.app_campaign_role(cid), '') IN ('Owner','CoDm')
                   OR sheet IS NULL OR sheet IS NOT JSON OBJECT OR level IS NULL OR level < 0 OR day IS NULL
                   OR COALESCE(btrim(title), '') = '' OR (body IS NULL AND secret_body IS NULL)
                   OR COALESCE(hp, 0) < 0 OR COALESCE(temp, 0) < 0 THEN
                    RETURN 'NotAllowed';
                END IF;
                PERFORM pg_advisory_xact_lock(7007, cid::integer);
                PERFORM pg_advisory_xact_lock(7005, cid::integer);
                -- Again: the role may have gone while this waited for the lock.
                IF NOT COALESCE(public.app_campaign_role(cid), '') IN ('Owner','CoDm') THEN RETURN 'NotAllowed'; END IF;
                SELECT h."Standing" INTO standing FROM public."Heroes" h
                 WHERE h."Id" = hid AND h."CampaignId" = cid AND h."UserId" = owner_id;
                IF NOT FOUND THEN RETURN 'Gone'; END IF;
                IF EXISTS (SELECT 1 FROM public."CampaignSessions" s
                            WHERE s."CampaignId" = cid AND s."EndedAt" IS NULL) THEN
                    RETURN 'InSession';
                END IF;
                IF EXISTS (SELECT 1 FROM public."Combats" c WHERE c."CampaignId" = cid AND c."Status" = 'Active') THEN
                    RETURN 'InFight';
                END IF;
                -- Every save of a sheet holds this row first.
                SELECT s."CurrentHp", s."TempHp" INTO state FROM public."HeroStates" s WHERE s."HeroId" = hid FOR UPDATE;
                IF NOT FOUND THEN RETURN 'Gone'; END IF;
                SELECT s."Id", s."CreatedAt", s."CharacterJson" INTO newest
                  FROM public."HeroSnapshots" s WHERE s."HeroId" = hid ORDER BY s."CreatedAt" DESC LIMIT 1;
                IF NOT FOUND OR newest."Id" IS DISTINCT FROM seen THEN RETURN 'Stale'; END IF;
                IF newest."CharacterJson" IS NOT JSON OBJECT THEN RETURN 'Unreadable'; END IF;
                IF standing = 'Dead' AND (COALESCE(hp, state."CurrentHp") <> state."CurrentHp"
                                          OR COALESCE(temp, state."TempHp") <> state."TempHp") THEN
                    RETURN 'Dead';
                END IF;

                stamp := GREATEST(clock_timestamp(), newest."CreatedAt" + interval '1 millisecond');
                INSERT INTO public."HeroSnapshots"
                       ("HeroId", "SessionNumber", "SessionLabel", "Level", "CreatedAt", "CharacterJson")
                -- A version that only secret changes made says nothing of them, as a secret gift's doesn't.
                VALUES (hid, 0, CASE WHEN body IS NULL THEN '' ELSE 'Correction' END, level, stamp, sheet);
                UPDATE public."HeroStates"
                   SET "CurrentHp" = COALESCE(hp, "CurrentHp"), "TempHp" = COALESCE(temp, "TempHp"), "UpdatedAt" = stamp
                 WHERE "HeroId" = hid;
                INSERT INTO public."CampaignHistoryEntries"
                       ("CampaignId", "Title", "SessionDate", "Body", "CreatedByUserId", "CreatedAt", "UpdatedAt",
                        "Kind", "Secret", "HeroId")
                SELECT cid, title, day, e.text, public.app_user_id(), stamp, stamp, 'Correction', e.secret, hid
                  FROM (VALUES (body, false), (secret_body, true)) AS e(text, secret)
                 WHERE e.text IS NOT NULL
                 ORDER BY e.secret;
                RETURN 'Changed';
            END
            $fn$;
            """);

        // Whether a correction was saved after the version an editor was opened from. Only the hero's owner is answered,
        // also after the hero left the campaign, whose History they then no longer read.
        migrationBuilder.Sql("""
            CREATE FUNCTION app_hero_corrected_since(hid bigint, seen bigint) RETURNS boolean
            LANGUAGE sql STABLE SECURITY DEFINER SET search_path = public, pg_temp AS $fn$
                SELECT EXISTS (
                    SELECT 1 FROM public."CampaignHistoryEntries" e
                      JOIN public."Heroes" h ON h."Id" = e."HeroId"
                      JOIN public."HeroSnapshots" s ON s."HeroId" = h."Id" AND s."Id" = seen
                     WHERE e."HeroId" = hid AND h."UserId" = app_user_id() AND e."Kind" = 'Correction'
                       AND e."CreatedAt" > s."CreatedAt")
            $fn$;
            """);
        foreach (var function in new[] { Correct, CorrectedSince })
        {
            migrationBuilder.Sql($"REVOKE ALL ON FUNCTION {function} FROM PUBLIC;");
            migrationBuilder.Sql($"GRANT EXECUTE ON FUNCTION {function} TO dnd_app;");
        }
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.Sql($"DROP FUNCTION {Correct};");
        migrationBuilder.Sql($"DROP FUNCTION {CorrectedSince};");
        HeroWritable(migrationBuilder, CoDmToo);
        // As CampaignHistoryAndPrivateNotes made them; the automatic entries stay as written ones.
        Policies(
            migrationBuilder,
            select: $"{Sys} OR {Member}",
            insert: $"{Sys} OR ({DmLive} AND \"CreatedByUserId\" = app_user_id())",
            write: $"{Sys} OR ({DmLive})");
        // A secret one would then be read by everyone, so it goes.
        migrationBuilder.Sql("SELECT set_config('app.mode', 'system', true);");
        migrationBuilder.Sql($"""DELETE FROM {Table} WHERE "Secret";""");
        migrationBuilder.Sql("SELECT set_config('app.mode', '', true);");

        migrationBuilder.DropForeignKey(
            name: "FK_CampaignHistoryEntries_Heroes_HeroId",
            table: "CampaignHistoryEntries");

        migrationBuilder.DropIndex(
            name: "IX_CampaignHistoryEntries_HeroId",
            table: "CampaignHistoryEntries");

        migrationBuilder.DropColumn(
            name: "HeroId",
            table: "CampaignHistoryEntries");

        migrationBuilder.DropColumn(
            name: "Kind",
            table: "CampaignHistoryEntries");

        migrationBuilder.DropColumn(
            name: "Secret",
            table: "CampaignHistoryEntries");
    }

    private static void Policies(MigrationBuilder migrationBuilder, string select, string insert, string write)
    {
        foreach (var (name, clause) in new[]
                 {
                     ("select", $"FOR SELECT USING ({select})"), ("insert", $"FOR INSERT WITH CHECK ({insert})"),
                     ("update", $"FOR UPDATE USING ({write}) WITH CHECK ({write})"), ("delete", $"FOR DELETE USING ({write})"),
                 })
        {
            migrationBuilder.Sql($"""DROP POLICY "CampaignHistoryEntries_{name}" ON {Table};""");
            migrationBuilder.Sql($"""CREATE POLICY "CampaignHistoryEntries_{name}" ON {Table} {clause};""");
        }
    }

    // Replaced in place, so the policies and the rights on it stay.
    private static void HeroWritable(MigrationBuilder migrationBuilder, string who) =>
        migrationBuilder.Sql($"""
            CREATE OR REPLACE FUNCTION app_hero_writable(hero_user bigint, cid bigint) RETURNS boolean
            LANGUAGE sql STABLE SECURITY DEFINER SET search_path = public, pg_temp AS $fn$
                SELECT COALESCE(CASE WHEN cid IS NULL THEN hero_user = app_user_id()
                    ELSE NOT app_campaign_archived(cid) AND ({who}) END, false)
            $fn$;
            """);
}
