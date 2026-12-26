using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DndMcpAICsharpFun.Migrations;

/// <summary>
/// What a fight's rounds hold. No new grants or policies: <c>dnd_app</c> has its rights on the whole table, and only the
/// Owner, Co-DMs and admins read a row of <c>Combats</c>.
/// </summary>
public partial class _20261226060610_FightRounds : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<bool>(
            name: "FromStory",
            table: "Combats",
            type: "boolean",
            nullable: false,
            defaultValue: false);

        migrationBuilder.AddColumn<string>(
            name: "LinesJson",
            table: "Combats",
            type: "text",
            nullable: true);

        // A pasted fight tells of another evening: it is no sign that the open session goes on.
        ReplaceSessionActivity(migrationBuilder, """ AND NOT c."FromStory" """);
    }

    /// <summary>
    /// The function of <c>CampaignSessions</c>, with <paramref name="fights"/> added to the fights it counts. Replacing
    /// keeps its owner and grants (the app may not call it).
    /// </summary>
    private static void ReplaceSessionActivity(MigrationBuilder migrationBuilder, string fights) =>
        migrationBuilder.Sql($"""
            CREATE OR REPLACE FUNCTION app_session_activity(cid bigint, sid bigint) RETURNS timestamptz LANGUAGE sql STABLE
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
                      WHERE c."CampaignId" = cid{fights}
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

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        ReplaceSessionActivity(migrationBuilder, "");

        migrationBuilder.DropColumn(
            name: "FromStory",
            table: "Combats");

        migrationBuilder.DropColumn(
            name: "LinesJson",
            table: "Combats");
    }
}
