using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DndMcpAICsharpFun.Migrations;

/// <summary>
/// Who joined a session and with which heroes. The two tables are read by the campaign's members and admins and written
/// by <c>SECURITY DEFINER</c> functions only, which check the caller themselves: joining also changes the user's own row
/// in another campaign. Every function that may change something returns the campaigns it changed. A hero that changes
/// campaign or owner, and a member who goes or becomes a Viewer, leave the open session; ended sessions keep their rows.
/// </summary>
public partial class _20261224201638_SessionAttendance : Migration
{
    private const string Sys = "app_is_system() OR app_is_definer()";

    private static readonly string[] Attendance = ["CampaignSessionPlayers", "CampaignSessionHeroes"];

    /// <summary>Called by other functions only.</summary>
    private static readonly string[] Internal =
    [
        "app_session_plays(bigint, bigint)", "app_session_put_state(bigint, bigint, bigint, text)",
        "app_session_leave_others(bigint, bigint)", "app_session_add_all_heroes(bigint, bigint, bigint)",
    ];

    private static readonly string[] Granted =
    [
        "app_campaign_belongs(bigint)", "app_session_taking(bigint)", "app_session_people(bigint)",
        "app_session_answer(bigint, bigint, boolean, bigint[])", "app_session_host(bigint, bigint)",
        "app_session_set_player(bigint, bigint, bigint, boolean)", "app_session_set_hero(bigint, bigint, bigint, boolean)",
    ];

    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "CampaignSessionHeroes",
            columns: table => new
            {
                SessionId = table.Column<long>(type: "bigint", nullable: false),
                HeroId = table.Column<long>(type: "bigint", nullable: false),
                CampaignId = table.Column<long>(type: "bigint", nullable: false),
                AddedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_CampaignSessionHeroes", x => new { x.SessionId, x.HeroId });
                table.ForeignKey(
                    name: "FK_CampaignSessionHeroes_Heroes_HeroId",
                    column: x => x.HeroId,
                    principalTable: "Heroes",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "CampaignSessionPlayers",
            columns: table => new
            {
                SessionId = table.Column<long>(type: "bigint", nullable: false),
                UserId = table.Column<long>(type: "bigint", nullable: false),
                CampaignId = table.Column<long>(type: "bigint", nullable: false),
                State = table.Column<string>(type: "character varying(16)", maxLength: 16, nullable: false),
                UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_CampaignSessionPlayers", x => new { x.SessionId, x.UserId });
                table.ForeignKey(
                    name: "FK_CampaignSessionPlayers_Users_UserId",
                    column: x => x.UserId,
                    principalTable: "Users",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateIndex(
            name: "IX_CampaignSessionHeroes_CampaignId_SessionId",
            table: "CampaignSessionHeroes",
            columns: new[] { "CampaignId", "SessionId" });

        migrationBuilder.CreateIndex(
            name: "IX_CampaignSessionHeroes_HeroId",
            table: "CampaignSessionHeroes",
            column: "HeroId");

        migrationBuilder.CreateIndex(
            name: "IX_CampaignSessionPlayers_CampaignId_SessionId",
            table: "CampaignSessionPlayers",
            columns: new[] { "CampaignId", "SessionId" });

        migrationBuilder.CreateIndex(
            name: "IX_CampaignSessionPlayers_UserId",
            table: "CampaignSessionPlayers",
            column: "UserId");

        // Owner of the campaign or an accepted member of it: unlike app_campaign_role, watching a public one is not enough.
        migrationBuilder.Sql("""
            CREATE FUNCTION app_campaign_belongs(cid bigint) RETURNS boolean LANGUAGE sql STABLE SECURITY DEFINER
            SET search_path = public, pg_temp AS $fn$
                SELECT EXISTS (SELECT 1 FROM public."Campaigns" c WHERE c."Id" = cid AND c."UserId" = app_user_id())
                    OR EXISTS (SELECT 1 FROM public."CampaignMembers" m
                                WHERE m."CampaignId" = cid AND m."UserId" = app_user_id() AND m."Status" = 'Accepted')
            $fn$;
            """);

        foreach (var table in Attendance)
        {
            migrationBuilder.Sql($"""
                ALTER TABLE "{table}" ADD CONSTRAINT "FK_{table}_CampaignSessions"
                FOREIGN KEY ("CampaignId", "SessionId") REFERENCES "CampaignSessions" ("CampaignId", "Id") ON DELETE CASCADE;
                """);
            migrationBuilder.Sql($"""REVOKE ALL ON TABLE "{table}" FROM PUBLIC, dnd_app;""");
            migrationBuilder.Sql($"""GRANT SELECT ON TABLE "{table}" TO dnd_app;""");
            migrationBuilder.Sql($"""ALTER TABLE "{table}" ENABLE ROW LEVEL SECURITY;""");
            migrationBuilder.Sql($"""ALTER TABLE "{table}" FORCE ROW LEVEL SECURITY;""");
            migrationBuilder.Sql($"""
                CREATE POLICY "{table}_select" ON "{table}" FOR SELECT
                USING ({Sys} OR app_is_admin() OR app_campaign_belongs("CampaignId"));
                """);
            // For the functions below: forced row-level security binds the owner they run as.
            migrationBuilder.Sql($"""CREATE POLICY "{table}_insert" ON "{table}" FOR INSERT WITH CHECK ({Sys});""");
            migrationBuilder.Sql($"""CREATE POLICY "{table}_update" ON "{table}" FOR UPDATE USING ({Sys}) WITH CHECK ({Sys});""");
            migrationBuilder.Sql($"""CREATE POLICY "{table}_delete" ON "{table}" FOR DELETE USING ({Sys});""");
        }

        // The open session of a live campaign while it was not quiet for 12 hours (SessionRepository.QuietTime), for who
        // may see the campaign's members. The id only, never the time of the last entry.
        migrationBuilder.Sql("""
            CREATE FUNCTION app_session_taking(cid bigint) RETURNS bigint LANGUAGE sql STABLE SECURITY DEFINER
            SET search_path = public, pg_temp AS $fn$
                SELECT s."Id" FROM public."CampaignSessions" s
                 WHERE s."CampaignId" = cid AND s."EndedAt" IS NULL AND NOT public.app_campaign_archived(cid)
                   AND (app_is_system() OR app_is_admin() OR public.app_campaign_belongs(cid))
                   AND now() - public.app_session_activity(s."CampaignId", s."Id") < interval '12 hours'
            $fn$;
            """);

        // Who plays: the member list is closed to a Player, so the names come from here.
        migrationBuilder.Sql("""
            CREATE FUNCTION app_session_people(cid bigint) RETURNS TABLE (user_id bigint, name text, role text)
            LANGUAGE sql STABLE SECURITY DEFINER SET search_path = public, pg_temp AS $fn$
                SELECT m."UserId", u."Username"::text, m."Role"::text
                  FROM public."CampaignMembers" m
                  JOIN public."Users" u ON u."Id" = m."UserId"
                 WHERE m."CampaignId" = cid AND m."Status" = 'Accepted' AND m."Role" IN ('Owner','CoDm','Player')
                   AND u."Status" <> 'Deleted'
                   AND (app_is_system() OR app_is_admin() OR public.app_campaign_belongs(cid))
            $fn$;
            """);

        migrationBuilder.Sql("""
            CREATE FUNCTION app_session_plays(cid bigint, uid bigint) RETURNS boolean LANGUAGE sql STABLE SECURITY DEFINER
            SET search_path = public, pg_temp AS $fn$
                SELECT EXISTS (SELECT 1 FROM public."CampaignMembers" m
                                WHERE m."CampaignId" = cid AND m."UserId" = uid AND m."Status" = 'Accepted'
                                  AND m."Role" IN ('Owner','CoDm','Player'))
            $fn$;
            """);

        // True when the row was added or its state changed.
        migrationBuilder.Sql("""
            CREATE FUNCTION app_session_put_state(cid bigint, sid bigint, uid bigint, new_state text) RETURNS boolean
            LANGUAGE plpgsql SECURITY DEFINER SET search_path = public, pg_temp AS $fn$
            DECLARE
                n integer;
            BEGIN
                INSERT INTO public."CampaignSessionPlayers" AS p ("SessionId", "UserId", "CampaignId", "State", "UpdatedAt")
                VALUES (sid, uid, cid, new_state, now())
                ON CONFLICT ("SessionId", "UserId") DO UPDATE SET "State" = excluded."State", "UpdatedAt" = now()
                  WHERE p."State" <> excluded."State";
                GET DIAGNOSTICS n = ROW_COUNT;
                RETURN n > 0;
            END
            $fn$;
            """);

        // One campaign at a time: the person's place in the open sessions of other campaigns ends.
        migrationBuilder.Sql("""
            CREATE FUNCTION app_session_leave_others(cid bigint, uid bigint) RETURNS bigint[]
            LANGUAGE sql SECURITY DEFINER SET search_path = public, pg_temp AS $fn$
                WITH gone AS (
                    UPDATE public."CampaignSessionPlayers" p SET "State" = 'Left', "UpdatedAt" = now()
                      FROM public."CampaignSessions" s
                     WHERE p."UserId" = uid AND p."CampaignId" <> cid AND p."State" = 'Joined'
                       AND s."Id" = p."SessionId" AND s."EndedAt" IS NULL
                    RETURNING p."CampaignId" AS campaign
                )
                SELECT COALESCE(array_agg(DISTINCT campaign), '{}'::bigint[]) FROM gone
            $fn$;
            """);

        // True when a hero was added.
        migrationBuilder.Sql("""
            CREATE FUNCTION app_session_add_all_heroes(cid bigint, sid bigint, uid bigint) RETURNS boolean
            LANGUAGE plpgsql SECURITY DEFINER SET search_path = public, pg_temp AS $fn$
            DECLARE
                n integer;
            BEGIN
                INSERT INTO public."CampaignSessionHeroes" ("SessionId", "HeroId", "CampaignId", "AddedAt")
                SELECT sid, h."Id", cid, now() FROM public."Heroes" h WHERE h."CampaignId" = cid AND h."UserId" = uid
                ON CONFLICT DO NOTHING;
                GET DIAGNOSTICS n = ROW_COUNT;
                RETURN n > 0;
            END
            $fn$;
            """);

        // A person's own answer: join with these heroes of theirs, or not today. Every function below locks the person
        // whose row it changes (7006), so that an answer and the DM's "take out" can't pass each other.
        migrationBuilder.Sql("""
            CREATE FUNCTION app_session_answer(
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
                    IF EXISTS (SELECT 1 FROM unnest(picked) x(id) WHERE NOT EXISTS (
                                   SELECT 1 FROM public."Heroes" h
                                    WHERE h."Id" = x.id AND h."CampaignId" = cid AND h."UserId" = caller)) THEN
                        result := 'NotAllowed'; RETURN;
                    END IF;
                    DELETE FROM public."CampaignSessionHeroes" sh USING public."Heroes" h
                     WHERE sh."SessionId" = sid AND sh."HeroId" = h."Id" AND h."UserId" = caller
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
            """);

        // The DM who runs the session is in it, with all their heroes; one who joined already keeps the heroes as they
        // are. SessionRepository.RunAsync decides which session goes on, so there is no 12 hour check here.
        migrationBuilder.Sql("""
            CREATE FUNCTION app_session_host(cid bigint, sid bigint) RETURNS bigint[]
            LANGUAGE plpgsql SECURITY DEFINER SET search_path = public, pg_temp AS $fn$
            DECLARE
                caller bigint := public.app_user_id();
                changed bigint[];
            BEGIN
                IF caller IS NULL OR public.app_campaign_archived(cid)
                   OR COALESCE(public.app_campaign_role(cid), '') NOT IN ('Owner','CoDm')
                   OR NOT EXISTS (SELECT 1 FROM public."CampaignSessions" s
                                   WHERE s."Id" = sid AND s."CampaignId" = cid AND s."EndedAt" IS NULL) THEN
                    RETURN '{}';
                END IF;
                PERFORM pg_advisory_xact_lock(7006, caller::integer);
                IF EXISTS (SELECT 1 FROM public."CampaignSessionPlayers" p
                            WHERE p."SessionId" = sid AND p."UserId" = caller AND p."State" = 'Joined') THEN
                    RETURN '{}';
                END IF;
                PERFORM public.app_session_add_all_heroes(cid, sid, caller);
                PERFORM public.app_session_put_state(cid, sid, caller, 'Joined');
                changed := public.app_session_leave_others(cid, caller);
                RETURN array_append(changed, cid);
            END
            $fn$;
            """);

        // The DM takes a person out or puts them in. Putting in someone who is in already changes nothing.
        migrationBuilder.Sql("""
            CREATE FUNCTION app_session_set_player(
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
                                WHERE sh."SessionId" = sid AND h."UserId" = uid) THEN
                    PERFORM public.app_session_add_all_heroes(cid, sid, uid);
                END IF;
                changed := array_append(public.app_session_leave_others(cid, uid), cid);
            END
            $fn$;
            """);

        // The DM switches one hero. Putting a hero in puts its owner in too, with that hero only.
        migrationBuilder.Sql("""
            CREATE FUNCTION app_session_set_hero(
                cid bigint, sid bigint, hid bigint, is_in boolean, OUT result text, OUT changed bigint[])
            LANGUAGE plpgsql SECURITY DEFINER SET search_path = public, pg_temp AS $fn$
            DECLARE
                owner_id bigint;
                touched boolean;
                n integer;
            BEGIN
                changed := '{}';
                SELECT h."UserId" INTO owner_id FROM public."Heroes" h WHERE h."Id" = hid AND h."CampaignId" = cid;
                IF public.app_user_id() IS NULL OR is_in IS NULL OR owner_id IS NULL OR public.app_campaign_archived(cid)
                   OR COALESCE(public.app_campaign_role(cid), '') NOT IN ('Owner','CoDm')
                   OR NOT public.app_session_plays(cid, owner_id) THEN
                    result := 'NotAllowed'; RETURN;
                END IF;
                PERFORM pg_advisory_xact_lock(7006, owner_id::integer);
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
                     WHERE sh."SessionId" = sid AND sh."HeroId" = h."Id" AND h."UserId" = owner_id AND h."Id" <> hid;
                    changed := public.app_session_leave_others(cid, owner_id);
                END IF;
                INSERT INTO public."CampaignSessionHeroes" ("SessionId", "HeroId", "CampaignId", "AddedAt")
                VALUES (sid, hid, cid, now()) ON CONFLICT DO NOTHING;
                GET DIAGNOSTICS n = ROW_COUNT;
                IF touched OR n > 0 THEN changed := array_append(changed, cid); END IF;
            END
            $fn$;
            """);

        foreach (var fn in Internal)
            migrationBuilder.Sql($"REVOKE ALL ON FUNCTION {fn} FROM PUBLIC, dnd_app;");
        foreach (var fn in Granted)
        {
            migrationBuilder.Sql($"REVOKE ALL ON FUNCTION {fn} FROM PUBLIC;");
            migrationBuilder.Sql($"GRANT EXECUTE ON FUNCTION {fn} TO dnd_app;");
        }

        // A hero that moves or changes hands, and a member who goes or becomes a Viewer, leave the open session,
        // whichever path did it. SECURITY DEFINER so the delete passes row-level security for whoever did.
        migrationBuilder.Sql("""
            CREATE FUNCTION app_session_hero_gone() RETURNS trigger LANGUAGE plpgsql SECURITY DEFINER
            SET search_path = public, pg_temp AS $fn$
            BEGIN
                IF OLD."CampaignId" IS DISTINCT FROM NEW."CampaignId" OR OLD."UserId" IS DISTINCT FROM NEW."UserId" THEN
                    DELETE FROM public."CampaignSessionHeroes" sh USING public."CampaignSessions" s
                     WHERE sh."HeroId" = NEW."Id" AND s."Id" = sh."SessionId" AND s."EndedAt" IS NULL;
                END IF;
                RETURN NULL;
            END
            $fn$;
            """);
        migrationBuilder.Sql("""
            CREATE FUNCTION app_session_member_gone() RETURNS trigger LANGUAGE plpgsql SECURITY DEFINER
            SET search_path = public, pg_temp AS $fn$
            BEGIN
                IF TG_OP = 'UPDATE' THEN
                    IF NEW."Role" <> 'Viewer' THEN RETURN NULL; END IF;
                END IF;
                DELETE FROM public."CampaignSessionHeroes" sh USING public."CampaignSessions" s, public."Heroes" h
                 WHERE sh."CampaignId" = OLD."CampaignId" AND s."Id" = sh."SessionId" AND s."EndedAt" IS NULL
                   AND h."Id" = sh."HeroId" AND h."UserId" = OLD."UserId";
                DELETE FROM public."CampaignSessionPlayers" p USING public."CampaignSessions" s
                 WHERE p."CampaignId" = OLD."CampaignId" AND p."UserId" = OLD."UserId"
                   AND s."Id" = p."SessionId" AND s."EndedAt" IS NULL;
                RETURN NULL;
            END
            $fn$;
            """);
        migrationBuilder.Sql("REVOKE ALL ON FUNCTION app_session_hero_gone() FROM PUBLIC;");
        migrationBuilder.Sql("REVOKE ALL ON FUNCTION app_session_member_gone() FROM PUBLIC;");
        migrationBuilder.Sql("""
            CREATE TRIGGER "Heroes_leave_session" AFTER UPDATE OF "CampaignId", "UserId" ON "Heroes"
            FOR EACH ROW EXECUTE FUNCTION app_session_hero_gone();
            """);
        migrationBuilder.Sql("""
            CREATE TRIGGER "CampaignMembers_leave_session" AFTER DELETE OR UPDATE OF "Role" ON "CampaignMembers"
            FOR EACH ROW EXECUTE FUNCTION app_session_member_gone();
            """);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.Sql("""DROP TRIGGER "CampaignMembers_leave_session" ON "CampaignMembers";""");
        migrationBuilder.Sql("""DROP TRIGGER "Heroes_leave_session" ON "Heroes";""");
        migrationBuilder.Sql("DROP FUNCTION app_session_member_gone();");
        migrationBuilder.Sql("DROP FUNCTION app_session_hero_gone();");

        // The policies go with their tables, before the function they use.
        migrationBuilder.DropTable(
            name: "CampaignSessionHeroes");

        migrationBuilder.DropTable(
            name: "CampaignSessionPlayers");

        foreach (var fn in Granted.Reverse().Concat(Internal))
            migrationBuilder.Sql($"DROP FUNCTION {fn};");
    }
}