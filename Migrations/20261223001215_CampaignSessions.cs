using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace DndMcpAICsharpFun.Migrations;

/// <summary>
/// Campaign sessions: history entries, notes and log entries get an optional session, filled with the open one by a
/// trigger; encounters are linked through their own table. Sessions are read by everyone who can see the campaign and
/// written by its Owner and Co-DMs; the encounter links are theirs alone. Existing rows keep no session.
/// </summary>
public partial class _20261223001215_CampaignSessions : Migration
{
    private const string Sys = "app_is_system() OR app_is_definer()";

    private static readonly string[] Linked = ["CampaignHistoryEntries", "Notes", "CampaignLogEntries"];

    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<long>(
            name: "SessionId",
            table: "Notes",
            type: "bigint",
            nullable: true);

        migrationBuilder.AddColumn<long>(
            name: "SessionId",
            table: "CampaignLogEntries",
            type: "bigint",
            nullable: true);

        migrationBuilder.AddColumn<long>(
            name: "SessionId",
            table: "CampaignHistoryEntries",
            type: "bigint",
            nullable: true);

        migrationBuilder.CreateTable(
            name: "CampaignSessionEncounters",
            columns: table => new
            {
                SessionId = table.Column<long>(type: "bigint", nullable: false),
                CampaignEncounterId = table.Column<long>(type: "bigint", nullable: false),
                CampaignId = table.Column<long>(type: "bigint", nullable: false),
                AddedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_CampaignSessionEncounters", x => new { x.SessionId, x.CampaignEncounterId });
            });

        migrationBuilder.CreateTable(
            name: "CampaignSessions",
            columns: table => new
            {
                Id = table.Column<long>(type: "bigint", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                CampaignId = table.Column<long>(type: "bigint", nullable: false),
                Title = table.Column<string>(type: "character varying(120)", maxLength: 120, nullable: false),
                StartedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                EndedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                CreatedByUserId = table.Column<long>(type: "bigint", nullable: true),
                CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_CampaignSessions", x => x.Id);
                table.CheckConstraint("CK_CampaignSessions_Title", "char_length(\"Title\") <= 120");
                table.ForeignKey(
                    name: "FK_CampaignSessions_Campaigns_CampaignId",
                    column: x => x.CampaignId,
                    principalTable: "Campaigns",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_CampaignSessions_Users_CreatedByUserId",
                    column: x => x.CreatedByUserId,
                    principalTable: "Users",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.SetNull);
            });

        migrationBuilder.CreateIndex(
            name: "IX_Notes_CampaignId_SessionId",
            table: "Notes",
            columns: new[] { "CampaignId", "SessionId" });

        migrationBuilder.CreateIndex(
            name: "IX_CampaignLogEntries_CampaignId_SessionId",
            table: "CampaignLogEntries",
            columns: new[] { "CampaignId", "SessionId" });

        migrationBuilder.CreateIndex(
            name: "IX_CampaignHistoryEntries_CampaignId_SessionId",
            table: "CampaignHistoryEntries",
            columns: new[] { "CampaignId", "SessionId" });

        migrationBuilder.CreateIndex(
            name: "IX_CampaignEncounters_CampaignId_Id",
            table: "CampaignEncounters",
            columns: new[] { "CampaignId", "Id" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_CampaignSessionEncounters_CampaignId_CampaignEncounterId",
            table: "CampaignSessionEncounters",
            columns: new[] { "CampaignId", "CampaignEncounterId" });

        migrationBuilder.CreateIndex(
            name: "IX_CampaignSessionEncounters_CampaignId_SessionId",
            table: "CampaignSessionEncounters",
            columns: new[] { "CampaignId", "SessionId" });

        migrationBuilder.CreateIndex(
            name: "IX_CampaignSessions_CampaignId_Id",
            table: "CampaignSessions",
            columns: new[] { "CampaignId", "Id" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_CampaignSessions_CampaignId_StartedAt_Id",
            table: "CampaignSessions",
            columns: new[] { "CampaignId", "StartedAt", "Id" },
            descending: new[] { false, true, true });

        migrationBuilder.CreateIndex(
            name: "IX_CampaignSessions_CreatedByUserId",
            table: "CampaignSessions",
            column: "CreatedByUserId");

        migrationBuilder.CreateIndex(
            name: "IX_CampaignSessions_Open",
            table: "CampaignSessions",
            column: "CampaignId",
            unique: true,
            filter: "\"EndedAt\" IS NULL");

        // Foreign keys over campaign and row, so nothing points at another campaign's session or encounter. A deleted
        // session clears only SessionId (the column list; EF cannot write it).
        foreach (var table in Linked)
            migrationBuilder.Sql($"""
                ALTER TABLE "{table}" ADD CONSTRAINT "FK_{table}_CampaignSessions"
                FOREIGN KEY ("CampaignId", "SessionId") REFERENCES "CampaignSessions" ("CampaignId", "Id")
                ON DELETE SET NULL ("SessionId");
                """);
        migrationBuilder.Sql("""
            ALTER TABLE "CampaignSessionEncounters" ADD CONSTRAINT "FK_CampaignSessionEncounters_CampaignSessions"
            FOREIGN KEY ("CampaignId", "SessionId") REFERENCES "CampaignSessions" ("CampaignId", "Id") ON DELETE CASCADE;
            """);
        migrationBuilder.Sql("""
            ALTER TABLE "CampaignSessionEncounters" ADD CONSTRAINT "FK_CampaignSessionEncounters_CampaignEncounters"
            FOREIGN KEY ("CampaignId", "CampaignEncounterId") REFERENCES "CampaignEncounters" ("CampaignId", "Id")
            ON DELETE CASCADE;
            """);

        const string dm = "app_campaign_role(\"CampaignId\") IN ('Owner','CoDm')";
        const string dmLive = $"NOT app_campaign_archived(\"CampaignId\") AND {dm}";

        migrationBuilder.Sql("""REVOKE ALL ON TABLE "CampaignSessions" FROM PUBLIC, dnd_app;""");
        migrationBuilder.Sql("""GRANT SELECT, INSERT, UPDATE, DELETE ON TABLE "CampaignSessions" TO dnd_app;""");
        migrationBuilder.Sql("""GRANT USAGE, SELECT ON SEQUENCE "CampaignSessions_Id_seq" TO dnd_app;""");
        migrationBuilder.Sql("""ALTER TABLE "CampaignSessions" ENABLE ROW LEVEL SECURITY;""");
        migrationBuilder.Sql("""ALTER TABLE "CampaignSessions" FORCE ROW LEVEL SECURITY;""");
        migrationBuilder.Sql($"""
            CREATE POLICY "CampaignSessions_select" ON "CampaignSessions" FOR SELECT
            USING ({Sys} OR app_is_admin() OR app_campaign_role("CampaignId") IS NOT NULL);
            """);
        migrationBuilder.Sql($"""
            CREATE POLICY "CampaignSessions_insert" ON "CampaignSessions" FOR INSERT
            WITH CHECK ({Sys} OR ({dmLive} AND "CreatedByUserId" = app_user_id()));
            """);
        migrationBuilder.Sql($"""
            CREATE POLICY "CampaignSessions_update" ON "CampaignSessions" FOR UPDATE
            USING ({Sys} OR ({dmLive})) WITH CHECK ({Sys} OR ({dmLive}));
            """);
        migrationBuilder.Sql($"""
            CREATE POLICY "CampaignSessions_delete" ON "CampaignSessions" FOR DELETE
            USING ({Sys} OR ({dmLive}));
            """);

        // A link is added or removed, never changed.
        migrationBuilder.Sql("""REVOKE ALL ON TABLE "CampaignSessionEncounters" FROM PUBLIC, dnd_app;""");
        migrationBuilder.Sql("""GRANT SELECT, INSERT, DELETE ON TABLE "CampaignSessionEncounters" TO dnd_app;""");
        migrationBuilder.Sql("""ALTER TABLE "CampaignSessionEncounters" ENABLE ROW LEVEL SECURITY;""");
        migrationBuilder.Sql("""ALTER TABLE "CampaignSessionEncounters" FORCE ROW LEVEL SECURITY;""");
        migrationBuilder.Sql($"""
            CREATE POLICY "CampaignSessionEncounters_select" ON "CampaignSessionEncounters" FOR SELECT
            USING ({Sys} OR {dm});
            """);
        migrationBuilder.Sql($"""
            CREATE POLICY "CampaignSessionEncounters_insert" ON "CampaignSessionEncounters" FOR INSERT
            WITH CHECK ({Sys} OR ({dmLive}));
            """);
        migrationBuilder.Sql($"""
            CREATE POLICY "CampaignSessionEncounters_delete" ON "CampaignSessionEncounters" FOR DELETE
            USING ({Sys} OR ({dmLive}));
            """);

        // The last thing that happened in a session before its first quiet of 12 hours (SessionRepository.QuietTime):
        // what comes after such a quiet, such as a fight begun a week later or an entry linked by hand, does not count.
        // It checks no role and runs as its caller, and only the two functions below may call it.
        migrationBuilder.Sql("""
            CREATE FUNCTION app_session_activity(cid bigint, sid bigint) RETURNS timestamptz LANGUAGE sql STABLE
            SET search_path = public, pg_temp AS $fn$
                WITH s AS (
                    SELECT "StartedAt" AS began FROM public."CampaignSessions" WHERE "Id" = sid AND "CampaignId" = cid
                ), seen(at) AS (
                    SELECT began FROM s
                    UNION ALL SELECT l."CreatedAt" FROM public."CampaignLogEntries" l
                      WHERE l."CampaignId" = cid AND l."SessionId" = sid
                    UNION ALL SELECT h."CreatedAt" FROM public."CampaignHistoryEntries" h
                      WHERE h."CampaignId" = cid AND h."SessionId" = sid
                    UNION ALL SELECT n."CreatedAt" FROM public."Notes" n
                      WHERE n."CampaignId" = cid AND n."SessionId" = sid
                    UNION ALL SELECT t.at FROM public."Combats" c
                      CROSS JOIN LATERAL (VALUES (c."CreatedAt"), (c."EndedAt")) t(at)
                      WHERE c."CampaignId" = cid
                    UNION ALL SELECT e."AddedAt" FROM public."CampaignSessionEncounters" e
                      WHERE e."CampaignId" = cid AND e."SessionId" = sid
                ), steps AS (
                    SELECT seen.at, seen.at - lag(seen.at) OVER (ORDER BY seen.at) AS gap
                      FROM seen, s WHERE seen.at >= s.began
                )
                SELECT max(at) FROM steps
                 WHERE at < COALESCE((SELECT min(at) FROM steps WHERE gap >= interval '12 hours'), 'infinity')
            $fn$;
            """);
        migrationBuilder.Sql("REVOKE ALL ON FUNCTION app_session_activity(bigint, bigint) FROM PUBLIC, dnd_app;");

        // A row added without a session gets the open one, whoever adds it, unless that session was forgotten: quiet
        // for 12 hours at the row's own time. A definer function, so that the look-up works under forced row-level
        // security; the key lock keeps the session from being deleted before the insert.
        migrationBuilder.Sql("""
            CREATE FUNCTION app_fill_session() RETURNS trigger LANGUAGE plpgsql SECURITY DEFINER
            SET search_path = public, pg_temp AS $fn$
            BEGIN
                IF NEW."SessionId" IS NULL THEN
                    SELECT s."Id" INTO NEW."SessionId" FROM public."CampaignSessions" s
                     WHERE s."CampaignId" = NEW."CampaignId" AND s."EndedAt" IS NULL
                       AND NEW."CreatedAt" - public.app_session_activity(s."CampaignId", s."Id") < interval '12 hours'
                       FOR KEY SHARE;
                END IF;
                RETURN NEW;
            END
            $fn$;
            """);
        migrationBuilder.Sql("REVOKE ALL ON FUNCTION app_fill_session() FROM PUBLIC;");
        foreach (var table in Linked)
            migrationBuilder.Sql($"""
                CREATE TRIGGER "TR_{table}_Session" BEFORE INSERT ON "{table}"
                FOR EACH ROW EXECUTE FUNCTION app_fill_session();
                """);

        // The same for the Owner and Co-DMs, who get the time only, never the rows (another user's note counts too).
        // Null for anyone else.
        migrationBuilder.Sql("""
            CREATE FUNCTION app_session_last_activity(cid bigint, sid bigint) RETURNS timestamptz LANGUAGE sql STABLE
            SECURITY DEFINER SET search_path = public, pg_temp AS $fn$
                SELECT public.app_session_activity(cid, sid)
                 WHERE app_is_system() OR app_campaign_role(cid) IN ('Owner','CoDm')
            $fn$;
            """);
        migrationBuilder.Sql("REVOKE ALL ON FUNCTION app_session_last_activity(bigint, bigint) FROM PUBLIC;");
        migrationBuilder.Sql("GRANT EXECUTE ON FUNCTION app_session_last_activity(bigint, bigint) TO dnd_app;");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        foreach (var table in Linked)
        {
            migrationBuilder.Sql($"""DROP TRIGGER "TR_{table}_Session" ON "{table}";""");
            migrationBuilder.Sql($"""ALTER TABLE "{table}" DROP CONSTRAINT "FK_{table}_CampaignSessions";""");
        }

        migrationBuilder.Sql("DROP FUNCTION app_fill_session();");
        migrationBuilder.Sql("DROP FUNCTION app_session_last_activity(bigint, bigint);");
        migrationBuilder.Sql("DROP FUNCTION app_session_activity(bigint, bigint);");

        migrationBuilder.DropTable(
            name: "CampaignSessionEncounters");

        migrationBuilder.DropTable(
            name: "CampaignSessions");

        migrationBuilder.DropIndex(
            name: "IX_Notes_CampaignId_SessionId",
            table: "Notes");

        migrationBuilder.DropIndex(
            name: "IX_CampaignLogEntries_CampaignId_SessionId",
            table: "CampaignLogEntries");

        migrationBuilder.DropIndex(
            name: "IX_CampaignHistoryEntries_CampaignId_SessionId",
            table: "CampaignHistoryEntries");

        migrationBuilder.DropIndex(
            name: "IX_CampaignEncounters_CampaignId_Id",
            table: "CampaignEncounters");

        migrationBuilder.DropColumn(
            name: "SessionId",
            table: "Notes");

        migrationBuilder.DropColumn(
            name: "SessionId",
            table: "CampaignLogEntries");

        migrationBuilder.DropColumn(
            name: "SessionId",
            table: "CampaignHistoryEntries");
    }
}
