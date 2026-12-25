using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DndMcpAICsharpFun.Migrations;

/// <summary>
/// One active hero per person in a campaign. A hero is active, former or dead; the app's login cannot write that, and
/// brings a hero into a campaign only while the person's place is free. <c>SECURITY DEFINER</c> functions make every
/// other change and check the caller themselves. Each function takes the campaign's lock (7007) before the person's
/// (7006) and before any hero row, and starting a fight takes the campaign's lock too, so a change and a fight can't
/// cross. Heroes and their state rows are written in that order.
/// </summary>
public partial class _20261224231045_OneActiveHero : Migration
{
    private const string Sys = "app_is_system() OR app_is_definer()";

    private const string Dm = "COALESCE(public.app_campaign_role(cid), '') IN ('Owner','CoDm')";

    private const string Fight =
        "EXISTS (SELECT 1 FROM public.\"Combats\" c WHERE c.\"CampaignId\" = cid AND c.\"Status\" = 'Active')";

    /// <summary>Called by other functions only.</summary>
    private static readonly string[] Internal =
    [
        "app_hero_place_of(bigint, bigint)", "app_hero_usable(bigint, bigint, bigint)",
        "app_hero_put_active(bigint, bigint)",
    ];

    private static readonly string[] Granted =
    [
        "app_hero_place(bigint)", "app_hero_change(bigint, bigint)", "app_hero_request_cancel(bigint)",
        "app_hero_request_answer(bigint, bigint, bigint, boolean)", "app_hero_requests(bigint)",
        "app_hero_mark(bigint, boolean)", "app_hero_activate(bigint)",
    ];

    private static readonly string[] TriggerFunctions =
    [
        "app_fight_lock()", "app_hero_guard_place()", "app_hero_keep_dead()", "app_hero_taken_out()",
        "app_hero_session_take()",
    ];

    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<string>(
            name: "Standing",
            table: "Heroes",
            type: "character varying(16)",
            maxLength: 16,
            nullable: false,
            defaultValue: "Active");

        migrationBuilder.AddColumn<bool>(
            name: "HeroNeedsYes",
            table: "CampaignMembers",
            type: "boolean",
            nullable: false,
            defaultValue: false);

        // Where a person has several heroes in a campaign, the one saved last stays active.
        migrationBuilder.Sql("SELECT set_config('app.mode', 'system', true);");
        migrationBuilder.Sql("""
            UPDATE "Heroes" h SET "Standing" = 'Former'
             WHERE h."CampaignId" IS NOT NULL AND h."Id" <> (
                SELECT o."Id" FROM "Heroes" o
                 WHERE o."CampaignId" = h."CampaignId" AND o."UserId" = h."UserId"
                 ORDER BY (SELECT max(s."CreatedAt") FROM "HeroSnapshots" s WHERE s."HeroId" = o."Id") DESC NULLS LAST,
                          o."Id" DESC
                 LIMIT 1);
            """);
        migrationBuilder.Sql("SELECT set_config('app.mode', '', true);");

        migrationBuilder.CreateTable(
            name: "HeroRequests",
            columns: table => new
            {
                CampaignId = table.Column<long>(type: "bigint", nullable: false),
                UserId = table.Column<long>(type: "bigint", nullable: false),
                HeroId = table.Column<long>(type: "bigint", nullable: false),
                State = table.Column<string>(type: "character varying(16)", maxLength: 16, nullable: false),
                CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_HeroRequests", x => new { x.CampaignId, x.UserId });
                table.ForeignKey(
                    name: "FK_HeroRequests_CampaignMembers_CampaignId_UserId",
                    columns: x => new { x.CampaignId, x.UserId },
                    principalTable: "CampaignMembers",
                    principalColumns: new[] { "CampaignId", "UserId" },
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_HeroRequests_Heroes_HeroId",
                    column: x => x.HeroId,
                    principalTable: "Heroes",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateIndex(
            name: "UX_Heroes_OneActive",
            table: "Heroes",
            columns: new[] { "CampaignId", "UserId" },
            unique: true,
            filter: "\"Standing\" = 'Active' AND \"CampaignId\" IS NOT NULL");

        migrationBuilder.CreateIndex(
            name: "IX_HeroRequests_HeroId",
            table: "HeroRequests",
            column: "HeroId");

        // A person reads their own request, the Owner and Co-DMs those of their campaign; only the functions write.
        migrationBuilder.Sql("""REVOKE ALL ON TABLE "HeroRequests" FROM PUBLIC, dnd_app;""");
        migrationBuilder.Sql("""GRANT SELECT ON TABLE "HeroRequests" TO dnd_app;""");
        migrationBuilder.Sql("""ALTER TABLE "HeroRequests" ENABLE ROW LEVEL SECURITY;""");
        migrationBuilder.Sql("""ALTER TABLE "HeroRequests" FORCE ROW LEVEL SECURITY;""");
        migrationBuilder.Sql($"""
            CREATE POLICY "HeroRequests_select" ON "HeroRequests" FOR SELECT
            USING ({Sys} OR "UserId" = app_user_id() OR app_campaign_role("CampaignId") IN ('Owner','CoDm'));
            """);
        migrationBuilder.Sql($"""CREATE POLICY "HeroRequests_insert" ON "HeroRequests" FOR INSERT WITH CHECK ({Sys});""");
        migrationBuilder.Sql($"""CREATE POLICY "HeroRequests_update" ON "HeroRequests" FOR UPDATE USING ({Sys}) WITH CHECK ({Sys});""");
        migrationBuilder.Sql($"""CREATE POLICY "HeroRequests_delete" ON "HeroRequests" FOR DELETE USING ({Sys});""");

        CreateFunctions(migrationBuilder);
        foreach (var fn in Internal)
            migrationBuilder.Sql($"REVOKE ALL ON FUNCTION {fn} FROM PUBLIC, dnd_app;");
        foreach (var fn in Granted)
        {
            migrationBuilder.Sql($"REVOKE ALL ON FUNCTION {fn} FROM PUBLIC;");
            migrationBuilder.Sql($"GRANT EXECUTE ON FUNCTION {fn} TO dnd_app;");
        }

        CreateTriggers(migrationBuilder);
        ReplaceFunctions(migrationBuilder, oneActive: true);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        ReplaceFunctions(migrationBuilder, oneActive: false);

        migrationBuilder.Sql("""DROP TRIGGER "Combats_lock_campaign" ON "Combats";""");
        foreach (var trigger in new[] { "Heroes_guard_place", "Heroes_keep_dead", "Heroes_taken_out", "Heroes_take_session" })
            migrationBuilder.Sql($"""DROP TRIGGER "{trigger}" ON "Heroes";""");
        foreach (var fn in TriggerFunctions.Concat(Granted).Concat(Internal))
            migrationBuilder.Sql($"DROP FUNCTION {fn};");

        migrationBuilder.DropTable(
            name: "HeroRequests");

        migrationBuilder.DropIndex(
            name: "UX_Heroes_OneActive",
            table: "Heroes");

        migrationBuilder.DropColumn(
            name: "Standing",
            table: "Heroes");

        migrationBuilder.DropColumn(
            name: "HeroNeedsYes",
            table: "CampaignMembers");
    }

    private static void CreateFunctions(MigrationBuilder migrationBuilder)
    {
        // Whether this person may bring a hero in. None for someone who does not play there, or an archived campaign.
        migrationBuilder.Sql("""
            CREATE FUNCTION app_hero_place_of(cid bigint, uid bigint) RETURNS text LANGUAGE sql STABLE SECURITY DEFINER
            SET search_path = public, pg_temp AS $fn$
                SELECT CASE
                    WHEN uid IS NULL OR public.app_campaign_archived(cid) OR NOT public.app_session_plays(cid, uid)
                        THEN 'None'
                    WHEN EXISTS (SELECT 1 FROM public."Heroes" h
                                  WHERE h."CampaignId" = cid AND h."UserId" = uid AND h."Standing" = 'Active')
                        THEN 'Taken'
                    -- After a death, or when a DM took their own hero out: no swap in a running fight.
                    WHEN EXISTS (SELECT 1 FROM public."Combats" c WHERE c."CampaignId" = cid AND c."Status" = 'Active')
                         AND (EXISTS (SELECT 1 FROM public."Heroes" h
                                       WHERE h."CampaignId" = cid AND h."UserId" = uid AND h."Standing" = 'Dead')
                              OR EXISTS (SELECT 1 FROM public."CampaignMembers" m
                                          WHERE m."CampaignId" = cid AND m."UserId" = uid AND m."Role" <> 'Player'
                                            AND m."HeroNeedsYes"))
                        THEN 'AfterFight'
                    WHEN EXISTS (SELECT 1 FROM public."CampaignMembers" m
                                  WHERE m."CampaignId" = cid AND m."UserId" = uid AND m."Role" = 'Player'
                                    AND m."HeroNeedsYes")
                        THEN 'NeedsYes'
                    ELSE 'Free'
                END
            $fn$;
            """);

        migrationBuilder.Sql("""
            CREATE FUNCTION app_hero_place(cid bigint) RETURNS text LANGUAGE sql STABLE SECURITY DEFINER
            SET search_path = public, pg_temp AS $fn$
                SELECT public.app_hero_place_of(cid, public.app_user_id())
            $fn$;
            """);

        // A hero this person may change to: a practice hero of the campaign's edition, or a former one of the campaign.
        migrationBuilder.Sql("""
            CREATE FUNCTION app_hero_usable(cid bigint, uid bigint, hid bigint) RETURNS boolean LANGUAGE sql STABLE SECURITY DEFINER
            SET search_path = public, pg_temp AS $fn$
                SELECT EXISTS (
                    SELECT 1 FROM public."Heroes" h
                     WHERE h."Id" = hid AND h."UserId" = uid
                       AND ((h."CampaignId" IS NULL AND h."PracticeEdition" =
                                (SELECT c."Edition" FROM public."Campaigns" c WHERE c."Id" = cid))
                            OR (h."CampaignId" = cid AND h."Standing" = 'Former')))
            $fn$;
            """);

        migrationBuilder.Sql("""
            CREATE FUNCTION app_hero_put_active(cid bigint, hid bigint) RETURNS void LANGUAGE plpgsql SECURITY DEFINER
            SET search_path = public, pg_temp AS $fn$
            DECLARE
                owner_id bigint;
            BEGIN
                SELECT h."UserId" INTO owner_id FROM public."Heroes" h WHERE h."Id" = hid;
                -- A replaced hero's short rest is over, as a dead one's is.
                WITH replaced AS (
                    UPDATE public."Heroes" SET "Standing" = 'Former'
                     WHERE "CampaignId" = cid AND "UserId" = owner_id AND "Standing" = 'Active' AND "Id" <> hid
                    RETURNING "Id")
                UPDATE public."HeroStates" s SET "ShortRest" = NULL, "UpdatedAt" = clock_timestamp()
                  FROM replaced r WHERE s."HeroId" = r."Id" AND s."ShortRest" IS NOT NULL;
                UPDATE public."Heroes" SET "CampaignId" = cid, "PracticeEdition" = NULL, "Standing" = 'Active'
                 WHERE "Id" = hid;
                UPDATE public."CampaignMembers" SET "HeroNeedsYes" = false
                 WHERE "CampaignId" = cid AND "UserId" = owner_id AND "HeroNeedsYes";
                DELETE FROM public."HeroRequests" WHERE "CampaignId" = cid AND "UserId" = owner_id;
            END
            $fn$;
            """);

        // The caller's own hero becomes their active one, or the DM is asked.
        migrationBuilder.Sql($"""
            CREATE FUNCTION app_hero_change(cid bigint, hid bigint) RETURNS text LANGUAGE plpgsql SECURITY DEFINER
            SET search_path = public, pg_temp AS $fn$
            DECLARE
                caller bigint := public.app_user_id();
                place text;
                hero record;
            BEGIN
                IF caller IS NULL OR public.app_campaign_archived(cid) OR NOT public.app_session_plays(cid, caller) THEN
                    RETURN 'NotAllowed';
                END IF;
                PERFORM pg_advisory_xact_lock(7007, cid::integer);
                PERFORM pg_advisory_xact_lock(7006, caller::integer);

                SELECT h."UserId" AS user_id, h."CampaignId" AS campaign_id, h."PracticeEdition" AS edition
                  INTO hero FROM public."Heroes" h WHERE h."Id" = hid;
                IF NOT FOUND THEN RETURN 'Gone'; END IF;
                IF hero.user_id <> caller THEN RETURN 'NotAllowed'; END IF;
                IF hero.campaign_id IS NULL AND hero.edition IS DISTINCT FROM
                   (SELECT c."Edition" FROM public."Campaigns" c WHERE c."Id" = cid) THEN
                    RETURN 'EditionMismatch';
                END IF;
                IF NOT public.app_hero_usable(cid, caller, hid) THEN RETURN 'NotAllowed'; END IF;

                place := public.app_hero_place_of(cid, caller);
                -- The role may have gone while this waited for the lock.
                IF place = 'None' THEN RETURN 'NotAllowed'; END IF;
                -- The place already says that a fight runs; asked again here, the fight may have ended in between.
                IF place = 'AfterFight' OR (place = 'Taken' AND {Fight}) THEN RETURN 'InFight'; END IF;
                IF {Dm} OR place = 'Free' THEN
                    PERFORM public.app_hero_put_active(cid, hid);
                    RETURN 'Changed';
                END IF;

                INSERT INTO public."HeroRequests" ("CampaignId", "UserId", "HeroId", "State", "CreatedAt")
                VALUES (cid, caller, hid, 'Open', clock_timestamp())
                ON CONFLICT ("CampaignId", "UserId")
                DO UPDATE SET "HeroId" = excluded."HeroId", "State" = 'Open', "CreatedAt" = excluded."CreatedAt";
                RETURN 'Asked';
            END
            $fn$;
            """);

        migrationBuilder.Sql("""
            CREATE FUNCTION app_hero_request_cancel(cid bigint) RETURNS boolean LANGUAGE plpgsql SECURITY DEFINER
            SET search_path = public, pg_temp AS $fn$
            DECLARE
                caller bigint := public.app_user_id();
            BEGIN
                IF caller IS NULL OR public.app_campaign_archived(cid) THEN RETURN false; END IF;
                PERFORM pg_advisory_xact_lock(7007, cid::integer);
                PERFORM pg_advisory_xact_lock(7006, caller::integer);
                DELETE FROM public."HeroRequests" WHERE "CampaignId" = cid AND "UserId" = caller;
                RETURN FOUND;
            END
            $fn$;
            """);

        migrationBuilder.Sql($"""
            CREATE FUNCTION app_hero_request_answer(cid bigint, uid bigint, shown bigint, allow boolean) RETURNS text
            LANGUAGE plpgsql SECURITY DEFINER SET search_path = public, pg_temp AS $fn$
            DECLARE
                hid bigint;
            BEGIN
                IF public.app_user_id() IS NULL OR allow IS NULL OR public.app_campaign_archived(cid) OR NOT {Dm} THEN
                    RETURN 'NotAllowed';
                END IF;
                PERFORM pg_advisory_xact_lock(7007, cid::integer);
                PERFORM pg_advisory_xact_lock(7006, uid::integer);
                -- Again: the role may have gone while this waited for the lock.
                IF NOT {Dm} THEN RETURN 'NotAllowed'; END IF;

                SELECT r."HeroId" INTO hid FROM public."HeroRequests" r
                 WHERE r."CampaignId" = cid AND r."UserId" = uid AND r."State" = 'Open';
                -- The answer is to the hero the DM was shown, not to one asked for since.
                IF NOT FOUND OR hid IS DISTINCT FROM shown THEN RETURN 'Gone'; END IF;
                IF NOT allow THEN
                    UPDATE public."HeroRequests" SET "State" = 'Refused' WHERE "CampaignId" = cid AND "UserId" = uid;
                    RETURN 'Changed';
                END IF;
                IF {Fight} THEN RETURN 'InFight'; END IF;
                IF NOT public.app_session_plays(cid, uid) OR NOT public.app_hero_usable(cid, uid, hid) THEN
                    DELETE FROM public."HeroRequests" WHERE "CampaignId" = cid AND "UserId" = uid;
                    RETURN 'Gone';
                END IF;
                PERFORM public.app_hero_put_active(cid, hid);
                RETURN 'Changed';
            END
            $fn$;
            """);

        // A practice hero is its owner's alone, so the DMs read what they need of one here and nothing more.
        migrationBuilder.Sql($"""
            CREATE FUNCTION app_hero_requests(cid bigint) RETURNS TABLE (
                user_id bigint, hero_id bigint, name text, created_at timestamptz, classes text, level integer)
            LANGUAGE sql STABLE SECURITY DEFINER SET search_path = public, pg_temp AS $fn$
                SELECT r."UserId", r."HeroId", h."Name"::text, r."CreatedAt",
                       CASE WHEN s."CharacterJson" IS JSON OBJECT THEN (s."CharacterJson"::jsonb -> 'Classes')::text END,
                       COALESCE(s."Level", 0)
                  FROM public."HeroRequests" r
                  JOIN public."Heroes" h ON h."Id" = r."HeroId"
                  LEFT JOIN LATERAL (SELECT x."CharacterJson", x."Level" FROM public."HeroSnapshots" x
                                      WHERE x."HeroId" = h."Id"
                                      ORDER BY x."CreatedAt" DESC, x."Id" DESC LIMIT 1) s ON true
                 WHERE r."CampaignId" = cid AND r."State" = 'Open'
                   AND public.app_user_id() IS NOT NULL AND NOT public.app_campaign_archived(cid) AND {Dm}
                   AND public.app_hero_usable(cid, r."UserId", r."HeroId")
            $fn$;
            """);

        // Dead or alive, by the DMs, outside a fight.
        migrationBuilder.Sql($"""
            CREATE FUNCTION app_hero_mark(hid bigint, alive boolean) RETURNS text LANGUAGE plpgsql SECURITY DEFINER
            SET search_path = public, pg_temp AS $fn$
            DECLARE
                cid bigint;
                owner_id bigint;
                was text;
                becomes text;
            BEGIN
                SELECT h."CampaignId", h."UserId" INTO cid, owner_id FROM public."Heroes" h WHERE h."Id" = hid;
                IF public.app_user_id() IS NULL OR alive IS NULL OR cid IS NULL OR public.app_campaign_archived(cid)
                   OR NOT {Dm} THEN
                    RETURN 'NotAllowed';
                END IF;
                PERFORM pg_advisory_xact_lock(7007, cid::integer);
                PERFORM pg_advisory_xact_lock(7006, owner_id::integer);

                SELECT h."Standing" INTO was FROM public."Heroes" h WHERE h."Id" = hid AND h."CampaignId" = cid;
                IF NOT FOUND THEN RETURN 'Gone'; END IF;
                IF {Fight} THEN RETURN 'InFight'; END IF;
                -- Somebody else did it already.
                IF alive <> (was = 'Dead') THEN RETURN 'Gone'; END IF;

                IF NOT alive THEN
                    UPDATE public."Heroes" SET "Standing" = 'Dead' WHERE "Id" = hid;
                    UPDATE public."HeroStates" SET "ShortRest" = NULL, "TempHp" = 0, "UpdatedAt" = clock_timestamp()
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
            """);

        migrationBuilder.Sql($"""
            CREATE FUNCTION app_hero_activate(hid bigint) RETURNS text LANGUAGE plpgsql SECURITY DEFINER
            SET search_path = public, pg_temp AS $fn$
            DECLARE
                cid bigint;
                owner_id bigint;
            BEGIN
                SELECT h."CampaignId", h."UserId" INTO cid, owner_id FROM public."Heroes" h WHERE h."Id" = hid;
                IF public.app_user_id() IS NULL OR cid IS NULL OR public.app_campaign_archived(cid) OR NOT {Dm} THEN
                    RETURN 'NotAllowed';
                END IF;
                PERFORM pg_advisory_xact_lock(7007, cid::integer);
                PERFORM pg_advisory_xact_lock(7006, owner_id::integer);
                IF NOT EXISTS (SELECT 1 FROM public."Heroes" h
                                WHERE h."Id" = hid AND h."CampaignId" = cid AND h."Standing" = 'Former') THEN
                    RETURN 'Gone';
                END IF;
                IF {Fight} THEN RETURN 'InFight'; END IF;
                IF public.app_hero_place_of(cid, owner_id) IN ('Taken','None') THEN RETURN 'NotAllowed'; END IF;
                PERFORM public.app_hero_put_active(cid, hid);
                RETURN 'Changed';
            END
            $fn$;
            """);
    }

    private static void CreateTriggers(MigrationBuilder migrationBuilder)
    {
        // Before a fight starts: waits for a change of hero in the campaign, and holds the next one off.
        migrationBuilder.Sql("""
            CREATE FUNCTION app_fight_lock() RETURNS trigger LANGUAGE plpgsql SET search_path = public, pg_temp AS $fn$
            BEGIN
                PERFORM pg_advisory_xact_lock(7007, NEW."CampaignId"::integer);
                RETURN NEW;
            END
            $fn$;
            """);

        // A write of the app's login, not of a checked function: no change of standing, and into a campaign only on a
        // free place. A refused place reads as the unique index does.
        migrationBuilder.Sql("""
            CREATE FUNCTION app_hero_guard_place() RETURNS trigger LANGUAGE plpgsql SECURITY DEFINER
            SET search_path = public, pg_temp AS $fn$
            BEGIN
                IF TG_OP = 'UPDATE' THEN
                    IF NEW."Standing" IS DISTINCT FROM OLD."Standing" THEN
                        RAISE EXCEPTION 'A hero''s standing changes only through its functions' USING ERRCODE = '42501';
                    END IF;
                    IF NEW."CampaignId" IS NOT DISTINCT FROM OLD."CampaignId" THEN RETURN NEW; END IF;
                ELSIF NEW."Standing" <> 'Active' THEN
                    RAISE EXCEPTION 'A new hero is active' USING ERRCODE = '42501';
                END IF;
                -- Whoever may not write the hero there is refused by row-level security, and learns nothing here.
                IF NEW."CampaignId" IS NULL OR NOT public.app_hero_writable(NEW."UserId", NEW."CampaignId") THEN
                    RETURN NEW;
                END IF;
                PERFORM pg_advisory_xact_lock(7007, NEW."CampaignId"::integer);
                PERFORM pg_advisory_xact_lock(7006, NEW."UserId"::integer);
                IF NEW."Standing" <> 'Active'
                   OR public.app_hero_place_of(NEW."CampaignId", NEW."UserId") IN ('Taken','AfterFight','NeedsYes') THEN
                    RAISE EXCEPTION 'The place for a hero is not free'
                        USING ERRCODE = 'unique_violation', CONSTRAINT = 'UX_Heroes_OneActive';
                END IF;
                RETURN NEW;
            END
            $fn$;
            """);

        // A new hero in place of a dead one waits until the fight is over, so the dead one is not deleted before.
        migrationBuilder.Sql("""
            CREATE FUNCTION app_hero_keep_dead() RETURNS trigger LANGUAGE plpgsql SECURITY DEFINER
            SET search_path = public, pg_temp AS $fn$
            BEGIN
                IF EXISTS (SELECT 1 FROM public."Combats" c
                            WHERE c."CampaignId" = OLD."CampaignId" AND c."Status" = 'Active') THEN
                    RAISE EXCEPTION 'A dead hero is not deleted during a fight'
                        USING ERRCODE = '42501', CONSTRAINT = 'Heroes_dead_in_fight';
                END IF;
                RETURN OLD;
            END
            $fn$;
            """);

        // A player who deletes their own active hero needs the DM's yes for the next one.
        migrationBuilder.Sql("""
            CREATE FUNCTION app_hero_taken_out() RETURNS trigger LANGUAGE plpgsql SECURITY DEFINER
            SET search_path = public, pg_temp AS $fn$
            BEGIN
                UPDATE public."CampaignMembers" SET "HeroNeedsYes" = true
                 WHERE "CampaignId" = OLD."CampaignId" AND "UserId" = OLD."UserId" AND OLD."UserId" = public.app_user_id();
                RETURN NULL;
            END
            $fn$;
            """);

        // A hero that becomes its player's active one is in the session its player is in. Named to run after
        // "Heroes_leave_session", which takes a hero that changed campaign out of the open sessions.
        migrationBuilder.Sql("""
            CREATE FUNCTION app_hero_session_take() RETURNS trigger LANGUAGE plpgsql SECURITY DEFINER
            SET search_path = public, pg_temp AS $fn$
            DECLARE
                sid bigint;
                came boolean := true;
            BEGIN
                IF TG_OP = 'UPDATE' THEN
                    came := NEW."CampaignId" IS DISTINCT FROM OLD."CampaignId";
                    IF NOT came AND NEW."Standing" = OLD."Standing" THEN
                        RETURN NULL;
                    END IF;
                END IF;
                -- A player who brought another hero no longer waits for the one they asked for.
                DELETE FROM public."HeroRequests"
                 WHERE "HeroId" = NEW."Id" OR (came AND "CampaignId" = NEW."CampaignId" AND "UserId" = NEW."UserId");
                sid := public.app_session_taking(NEW."CampaignId");
                IF sid IS NULL THEN RETURN NULL; END IF;
                PERFORM pg_advisory_xact_lock(7006, NEW."UserId"::integer);
                INSERT INTO public."CampaignSessionHeroes" ("SessionId", "HeroId", "CampaignId", "AddedAt")
                SELECT sid, NEW."Id", NEW."CampaignId", now() FROM public."CampaignSessionPlayers" p
                 WHERE p."SessionId" = sid AND p."UserId" = NEW."UserId" AND p."State" = 'Joined'
                ON CONFLICT DO NOTHING;
                RETURN NULL;
            END
            $fn$;
            """);

        foreach (var fn in TriggerFunctions)
            migrationBuilder.Sql($"REVOKE ALL ON FUNCTION {fn} FROM PUBLIC;");
        migrationBuilder.Sql("""
            CREATE TRIGGER "Combats_lock_campaign" BEFORE INSERT ON "Combats"
            FOR EACH ROW EXECUTE FUNCTION app_fight_lock();
            """);
        // The condition is read as the writing role: the trigger runs for those row-level security binds, not inside a
        // function or in system mode.
        migrationBuilder.Sql("""
            CREATE TRIGGER "Heroes_guard_place" BEFORE INSERT OR UPDATE ON "Heroes"
            FOR EACH ROW WHEN (row_security_active('public."Heroes"') AND NOT app_is_system() AND NOT app_is_definer())
            EXECUTE FUNCTION app_hero_guard_place();
            """);
        migrationBuilder.Sql("""
            CREATE TRIGGER "Heroes_keep_dead" BEFORE DELETE ON "Heroes"
            FOR EACH ROW WHEN (OLD."CampaignId" IS NOT NULL AND OLD."Standing" = 'Dead'
                AND row_security_active('public."Heroes"') AND NOT app_is_system() AND NOT app_is_definer())
            EXECUTE FUNCTION app_hero_keep_dead();
            """);
        migrationBuilder.Sql("""
            CREATE TRIGGER "Heroes_taken_out" AFTER DELETE ON "Heroes"
            FOR EACH ROW WHEN (OLD."CampaignId" IS NOT NULL AND OLD."Standing" = 'Active')
            EXECUTE FUNCTION app_hero_taken_out();
            """);
        migrationBuilder.Sql("""
            CREATE TRIGGER "Heroes_take_session" AFTER INSERT OR UPDATE ON "Heroes"
            FOR EACH ROW WHEN (NEW."CampaignId" IS NOT NULL AND NEW."Standing" = 'Active')
            EXECUTE FUNCTION app_hero_session_take();
            """);
    }

    /// <summary>The older functions that know a hero's standing; with <paramref name="oneActive"/> false, as they were.
    /// </summary>
    private static void ReplaceFunctions(MigrationBuilder migrationBuilder, bool oneActive)
    {
        migrationBuilder.Sql(ReleaseHero(oneActive));
        migrationBuilder.Sql(ReturnHero(oneActive));
        migrationBuilder.Sql(ReleaseMember(oneActive));
        migrationBuilder.Sql(SaveFightHp(oneActive));
        migrationBuilder.Sql(StateWritable(oneActive));
        migrationBuilder.Sql(AddAllHeroes(oneActive));
        migrationBuilder.Sql(SessionAnswer(oneActive));
        migrationBuilder.Sql(SetPlayer(oneActive));
        migrationBuilder.Sql(SetHero(oneActive));
    }

    // A hero that goes back to its player is alive and active: a practice hero has no other standing.
    private static string ReleaseHero(bool oneActive) => $$"""
        CREATE OR REPLACE FUNCTION app_release_hero(hid bigint) RETURNS void LANGUAGE plpgsql SECURITY DEFINER
        SET search_path = public, pg_temp AS $fn$
        DECLARE
            fight record;
            next_id bigint;
        BEGIN
            FOR fight IN
                SELECT c."Id" AS combat_id, c."CurrentTurnCombatantId" AS cur_id
                  FROM public."Combats" c
                  JOIN public."Combatants" x ON x."Id" = c."CurrentTurnCombatantId"
                 WHERE x."HeroId" = hid
            LOOP
                WITH ranked AS (
                    SELECT y."Id", y."HeroId", row_number() OVER (
                        ORDER BY (y."InitiativeRoll" IS NOT NULL) DESC, COALESCE(y."InitiativeRoll", 0) DESC,
                                 y."InitiativeModifier" DESC, y."IsPlayer" DESC, y."AddedOrder", y."Id") AS rn
                      FROM public."Combatants" y WHERE y."CombatId" = fight.combat_id)
                SELECT COALESCE(
                    (SELECT r."Id" FROM ranked r
                      WHERE r.rn > (SELECT q.rn FROM ranked q WHERE q."Id" = fight.cur_id)
                        AND r."HeroId" IS DISTINCT FROM hid ORDER BY r.rn LIMIT 1),
                    (SELECT r."Id" FROM ranked r WHERE r."HeroId" IS DISTINCT FROM hid ORDER BY r.rn LIMIT 1))
                  INTO next_id;
                UPDATE public."Combats" c SET "CurrentTurnCombatantId" = next_id WHERE c."Id" = fight.combat_id;
            END LOOP;
            DELETE FROM public."Combatants" x WHERE x."HeroId" = hid;
            DELETE FROM public."BastionHeroes" l
             USING public."Heroes" h, public."Bastions" b
             WHERE h."Id" = hid AND l."HeroId" = hid AND l."BastionId" = b."Id" AND b."UserId" <> h."UserId";
            {{(oneActive ? """
            -- Exhaustion 6 is dead.
            UPDATE public."HeroStates" s SET "Exhaustion" = 5, "UpdatedAt" = clock_timestamp()
              FROM public."Heroes" h
             WHERE s."HeroId" = hid AND h."Id" = hid AND h."Standing" = 'Dead' AND s."Exhaustion" > 5;
            """ : "")}}
            UPDATE public."Heroes" h
               SET "CampaignId" = NULL,{{(oneActive ? " \"Standing\" = 'Active'," : "")}}
                   "PracticeEdition" = (SELECT c."Edition" FROM public."Campaigns" c WHERE c."Id" = h."CampaignId")
             WHERE h."Id" = hid AND h."CampaignId" IS NOT NULL;
        END
        $fn$;
        """;

    private static string ReturnHero(bool oneActive) => $$"""
        CREATE OR REPLACE FUNCTION app_return_hero(hid bigint) RETURNS boolean LANGUAGE plpgsql SECURITY DEFINER
        SET search_path = public, pg_temp AS $fn$
        DECLARE
            hero_user bigint;
            cid bigint;
            archived boolean;
        BEGIN
            {{(oneActive ? """
            SELECT h."CampaignId" INTO cid FROM public."Heroes" h WHERE h."Id" = hid;
            IF cid IS NOT NULL THEN PERFORM pg_advisory_xact_lock(7007, cid::integer); END IF;
            """ : "")}}
            SELECT h."UserId", h."CampaignId" INTO hero_user, cid FROM public."Heroes" h WHERE h."Id" = hid;
            IF NOT FOUND OR cid IS NULL THEN RETURN false; END IF;
            SELECT c."ArchivedAt" IS NOT NULL INTO archived FROM public."Campaigns" c WHERE c."Id" = cid;
            IF archived THEN RETURN false; END IF;

            -- The hero's player (who must still play in the campaign), or system mode.
            IF NOT public.app_is_system() THEN
                IF public.app_user_id() IS NULL OR public.app_user_id() <> hero_user
                   OR COALESCE(public.app_campaign_role(cid), '') NOT IN ('Owner','CoDm','Player') THEN
                    RETURN false;
                END IF;
            END IF;

            {{(oneActive ? """
            -- A dead hero stays; taking the active one out leaves the next one to the DM.
            -- The hero's row before the member's, as a delete of the hero takes them.
            PERFORM 1 FROM public."Heroes" h WHERE h."Id" = hid FOR UPDATE;
            IF EXISTS (SELECT 1 FROM public."Heroes" h WHERE h."Id" = hid AND h."Standing" = 'Dead') THEN
                RETURN false;
            END IF;
            UPDATE public."CampaignMembers" m SET "HeroNeedsYes" = true
             WHERE m."CampaignId" = cid AND m."UserId" = hero_user
               AND EXISTS (SELECT 1 FROM public."Heroes" h WHERE h."Id" = hid AND h."Standing" = 'Active');
            """ : "")}}
            PERFORM public.app_release_hero(hid);
            RETURN true;
        END
        $fn$;
        """;

    private static string ReleaseMember(bool oneActive) => $$"""
        CREATE OR REPLACE FUNCTION app_release_member_core(cid bigint, uid bigint) RETURNS void LANGUAGE plpgsql SECURITY DEFINER
        SET search_path = public, pg_temp AS $fn$
        DECLARE
            member_hero bigint;
        BEGIN
            {{(oneActive ? """
            PERFORM pg_advisory_xact_lock(7007, cid::integer);
            DELETE FROM public."HeroRequests" r WHERE r."CampaignId" = cid AND r."UserId" = uid;
            """ : "")}}
            FOR member_hero IN
                SELECT h."Id" FROM public."Heroes" h WHERE h."CampaignId" = cid AND h."UserId" = uid
            LOOP
                PERFORM public.app_release_hero(member_hero);
            END LOOP;

            DELETE FROM public."BastionHeroes" l
             USING public."Bastions" b, public."Heroes" h
             WHERE l."BastionId" = b."Id" AND l."HeroId" = h."Id"
               AND b."CampaignId" = cid AND b."UserId" = uid AND h."UserId" <> uid;
            UPDATE public."Bastions" b SET "CampaignId" = NULL WHERE b."CampaignId" = cid AND b."UserId" = uid;

            DELETE FROM public."CampaignMaps" l
             USING public."Maps" m
             WHERE l."MapId" = m."Id" AND l."CampaignId" = cid AND m."UserId" = uid;
        END
        $fn$;
        """;

    // With 0 hit points the hero is dead in the same call. One that is dead keeps its 0.
    private static string SaveFightHp(bool oneActive) => $$"""
        CREATE OR REPLACE FUNCTION app_save_fight_hp(combatant bigint, hp integer, temp integer) RETURNS boolean LANGUAGE plpgsql SECURITY DEFINER
        SET search_path = public, pg_temp AS $fn$
        DECLARE
            hid bigint;
            cid bigint;
        BEGIN
            {{(oneActive ? """
            SELECT c."CampaignId" INTO cid FROM public."Combatants" x
              JOIN public."Combats" c ON c."Id" = x."CombatId" WHERE x."Id" = combatant;
            IF cid IS NOT NULL THEN PERFORM pg_advisory_xact_lock(7007, cid::integer); END IF;
            """ : "")}}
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

            {{(oneActive ? """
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
            """ : "")}}
            UPDATE public."HeroStates"
               SET "CurrentHp" = GREATEST(hp, 0), "TempHp" = GREATEST(temp, 0), "UpdatedAt" = clock_timestamp()
             WHERE "HeroId" = hid;
            RETURN FOUND;
        END
        $fn$;
        """;

    private static string StateWritable(bool oneActive) => $$"""
        CREATE OR REPLACE FUNCTION app_hero_state_writable(hid bigint) RETURNS boolean LANGUAGE sql STABLE SECURITY DEFINER
        SET search_path = public, pg_temp AS $fn$
            SELECT COALESCE((SELECT (h."CampaignId" IS NULL OR NOT app_campaign_archived(h."CampaignId"))
                                    AND (h."UserId" = app_user_id()
                                         OR COALESCE(app_campaign_role(h."CampaignId") IN ('Owner','CoDm'), false))
                                    {{(oneActive ? "AND h.\"Standing\" <> 'Dead'" : "")}}
                               FROM public."Heroes" h WHERE h."Id" = hid), false)
        $fn$;
        """;

    /// <summary>Only active heroes come into a session; the rows of heroes that died or were replaced stay.</summary>
    private static string Active(bool oneActive) => oneActive ? " AND h.\"Standing\" = 'Active'" : "";

    // A hero on its way out (returned to its player, which takes no lock the session functions take) is waited for,
    // and then read as it is.
    private static string Hold(bool oneActive) => oneActive ? " FOR SHARE" : "";

    private static string AddAllHeroes(bool oneActive) => $$"""
        CREATE OR REPLACE FUNCTION app_session_add_all_heroes(cid bigint, sid bigint, uid bigint) RETURNS boolean
        LANGUAGE plpgsql SECURITY DEFINER SET search_path = public, pg_temp AS $fn$
        DECLARE
            n integer;
        BEGIN
            INSERT INTO public."CampaignSessionHeroes" ("SessionId", "HeroId", "CampaignId", "AddedAt")
            SELECT sid, h."Id", cid, now() FROM public."Heroes" h
             WHERE h."CampaignId" = cid AND h."UserId" = uid{{Active(oneActive)}}{{Hold(oneActive)}}
            ON CONFLICT DO NOTHING;
            GET DIAGNOSTICS n = ROW_COUNT;
            RETURN n > 0;
        END
        $fn$;
        """;

    private static string SessionAnswer(bool oneActive) => $$"""
        CREATE OR REPLACE FUNCTION app_session_answer(
            cid bigint, sid bigint, joins boolean, heroes bigint[], OUT result text, OUT changed bigint[])
        LANGUAGE plpgsql SECURITY DEFINER SET search_path = public, pg_temp AS $fn$
        DECLARE
            caller bigint := public.app_user_id();
            picked bigint[] := COALESCE(heroes, '{}'::bigint[]);
            touched boolean := false;
            n integer;
        BEGIN
            changed := '{}';
            IF caller IS NULL OR joins IS NULL OR public.app_campaign_archived(cid)
               OR NOT public.app_session_plays(cid, caller) THEN
                result := 'NotAllowed'; RETURN;
            END IF;
            PERFORM pg_advisory_xact_lock(7006, caller::integer);
            IF sid IS NULL OR sid IS DISTINCT FROM public.app_session_taking(cid) THEN
                result := 'SessionGone'; RETURN;
            END IF;
            IF EXISTS (SELECT 1 FROM public."CampaignSessionPlayers" p
                        WHERE p."SessionId" = sid AND p."UserId" = caller AND p."State" = 'TakenOut') THEN
                result := 'TakenOut'; RETURN;
            END IF;

            IF joins THEN
                {{(oneActive ? """
                -- Held until the end, so what is checked here is still so when the rows are written.
                PERFORM 1 FROM public."Heroes" h
                 WHERE h."Id" = ANY(picked) AND h."CampaignId" = cid AND h."UserId" = caller
                 ORDER BY h."Id" FOR SHARE;
                """ : "")}}
                IF EXISTS (SELECT 1 FROM unnest(picked) x(id) WHERE NOT EXISTS (
                               SELECT 1 FROM public."Heroes" h
                                WHERE h."Id" = x.id AND h."CampaignId" = cid AND h."UserId" = caller{{Active(oneActive)}})) THEN
                    result := 'NotAllowed'; RETURN;
                END IF;
                DELETE FROM public."CampaignSessionHeroes" sh USING public."Heroes" h
                 WHERE sh."SessionId" = sid AND sh."HeroId" = h."Id" AND h."UserId" = caller{{Active(oneActive)}}
                   AND NOT (sh."HeroId" = ANY(picked));
                GET DIAGNOSTICS n = ROW_COUNT;
                touched := n > 0;
                INSERT INTO public."CampaignSessionHeroes" ("SessionId", "HeroId", "CampaignId", "AddedAt")
                SELECT sid, h."Id", cid, now() FROM public."Heroes" h WHERE h."Id" = ANY(picked)
                ON CONFLICT DO NOTHING;
                GET DIAGNOSTICS n = ROW_COUNT;
                touched := touched OR n > 0;
                touched := public.app_session_put_state(cid, sid, caller, 'Joined') OR touched;
                changed := public.app_session_leave_others(cid, caller);
            ELSE
                touched := public.app_session_put_state(cid, sid, caller, 'NotToday');
            END IF;

            IF touched THEN changed := array_append(changed, cid); END IF;
            result := 'Saved';
        END
        $fn$;
        """;

    private static string SetPlayer(bool oneActive) => $$"""
        CREATE OR REPLACE FUNCTION app_session_set_player(
            cid bigint, sid bigint, uid bigint, is_in boolean, OUT result text, OUT changed bigint[])
        LANGUAGE plpgsql SECURITY DEFINER SET search_path = public, pg_temp AS $fn$
        BEGIN
            changed := '{}';
            IF public.app_user_id() IS NULL OR is_in IS NULL OR public.app_campaign_archived(cid)
               OR COALESCE(public.app_campaign_role(cid), '') NOT IN ('Owner','CoDm')
               OR NOT public.app_session_plays(cid, uid) THEN
                result := 'NotAllowed'; RETURN;
            END IF;
            PERFORM pg_advisory_xact_lock(7006, uid::integer);
            IF sid IS NULL OR sid IS DISTINCT FROM public.app_session_taking(cid) THEN
                result := 'SessionGone'; RETURN;
            END IF;
            result := 'Saved';

            IF NOT is_in THEN
                IF public.app_session_put_state(cid, sid, uid, 'TakenOut') THEN changed := ARRAY[cid]; END IF;
                RETURN;
            END IF;

            IF NOT public.app_session_put_state(cid, sid, uid, 'Joined') THEN RETURN; END IF;
            IF NOT EXISTS (SELECT 1 FROM public."CampaignSessionHeroes" sh
                             JOIN public."Heroes" h ON h."Id" = sh."HeroId"
                            WHERE sh."SessionId" = sid AND h."UserId" = uid{{Active(oneActive)}}) THEN
                PERFORM public.app_session_add_all_heroes(cid, sid, uid);
            END IF;
            changed := array_append(public.app_session_leave_others(cid, uid), cid);
        END
        $fn$;
        """;

    private static string SetHero(bool oneActive) => $$"""
        CREATE OR REPLACE FUNCTION app_session_set_hero(
            cid bigint, sid bigint, hid bigint, is_in boolean, OUT result text, OUT changed bigint[])
        LANGUAGE plpgsql SECURITY DEFINER SET search_path = public, pg_temp AS $fn$
        DECLARE
            owner_id bigint;
            touched boolean;
            n integer;
        BEGIN
            changed := '{}';
            SELECT h."UserId" INTO owner_id FROM public."Heroes" h
             WHERE h."Id" = hid AND h."CampaignId" = cid{{Active(oneActive)}};
            IF public.app_user_id() IS NULL OR is_in IS NULL OR owner_id IS NULL OR public.app_campaign_archived(cid)
               OR COALESCE(public.app_campaign_role(cid), '') NOT IN ('Owner','CoDm')
               OR NOT public.app_session_plays(cid, owner_id) THEN
                result := 'NotAllowed'; RETURN;
            END IF;
            PERFORM pg_advisory_xact_lock(7006, owner_id::integer);
            {{(oneActive ? """
            -- Again: the hero may have been replaced or returned, and the caller's role taken, while this waited.
            PERFORM 1 FROM public."Heroes" h
             WHERE h."Id" = hid AND h."CampaignId" = cid AND h."UserId" = owner_id AND h."Standing" = 'Active'
               FOR SHARE;
            IF NOT FOUND OR public.app_campaign_archived(cid)
               OR COALESCE(public.app_campaign_role(cid), '') NOT IN ('Owner','CoDm') THEN
                result := 'NotAllowed'; RETURN;
            END IF;
            """ : "")}}
            IF sid IS NULL OR sid IS DISTINCT FROM public.app_session_taking(cid) THEN
                result := 'SessionGone'; RETURN;
            END IF;
            result := 'Saved';

            IF NOT is_in THEN
                DELETE FROM public."CampaignSessionHeroes" WHERE "SessionId" = sid AND "HeroId" = hid;
                GET DIAGNOSTICS n = ROW_COUNT;
                IF n > 0 THEN changed := ARRAY[cid]; END IF;
                RETURN;
            END IF;

            touched := public.app_session_put_state(cid, sid, owner_id, 'Joined');
            IF touched THEN
                DELETE FROM public."CampaignSessionHeroes" sh USING public."Heroes" h
                 WHERE sh."SessionId" = sid AND sh."HeroId" = h."Id" AND h."UserId" = owner_id AND h."Id" <> hid{{Active(oneActive)}};
                changed := public.app_session_leave_others(cid, owner_id);
            END IF;
            INSERT INTO public."CampaignSessionHeroes" ("SessionId", "HeroId", "CampaignId", "AddedAt")
            VALUES (sid, hid, cid, now()) ON CONFLICT DO NOTHING;
            GET DIAGNOSTICS n = ROW_COUNT;
            IF touched OR n > 0 THEN changed := array_append(changed, cid); END IF;
        END
        $fn$;
        """;
}