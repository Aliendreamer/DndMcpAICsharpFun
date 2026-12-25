using System;

using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DndMcpAICsharpFun.Migrations;

/// <summary>
/// What a pasted story stores: the mark on the session it made, the hashes of the saved texts (read and added by the
/// Owner and Co-DMs, never changed), and who was there for a past session, written by one <c>SECURITY DEFINER</c>
/// function which checks the caller, the campaign and every id itself.
/// </summary>
public partial class _20261225211517_SessionFromStory : Migration
{
    private const string Sys = "app_is_system() OR app_is_definer()";

    private const string Record = "app_session_record(bigint, bigint, bigint[])";

    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<bool>(
            name: "FromStory",
            table: "CampaignSessions",
            type: "boolean",
            nullable: false,
            defaultValue: false);

        migrationBuilder.CreateTable(
            name: "CampaignStoryPastes",
            columns: table => new
            {
                CampaignId = table.Column<long>(type: "bigint", nullable: false),
                Hash = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                PastedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_CampaignStoryPastes", x => new { x.CampaignId, x.Hash });
                table.ForeignKey(
                    name: "FK_CampaignStoryPastes_Campaigns_CampaignId",
                    column: x => x.CampaignId,
                    principalTable: "Campaigns",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        const string dm = "app_campaign_role(\"CampaignId\") IN ('Owner','CoDm')";
        migrationBuilder.Sql("""REVOKE ALL ON TABLE "CampaignStoryPastes" FROM PUBLIC, dnd_app;""");
        migrationBuilder.Sql("""GRANT SELECT, INSERT ON TABLE "CampaignStoryPastes" TO dnd_app;""");
        migrationBuilder.Sql("""ALTER TABLE "CampaignStoryPastes" ENABLE ROW LEVEL SECURITY;""");
        migrationBuilder.Sql("""ALTER TABLE "CampaignStoryPastes" FORCE ROW LEVEL SECURITY;""");
        migrationBuilder.Sql($"""
            CREATE POLICY "CampaignStoryPastes_select" ON "CampaignStoryPastes" FOR SELECT
            USING ({Sys} OR {dm});
            """);
        migrationBuilder.Sql($"""
            CREATE POLICY "CampaignStoryPastes_insert" ON "CampaignStoryPastes" FOR INSERT
            WITH CHECK ({Sys} OR (NOT app_campaign_archived("CampaignId") AND {dm}));
            """);

        // Who was there for a session that has ended. All or nothing: one id that does not fit writes no row. A hero of
        // any standing counts, its owner has to play in the campaign.
        migrationBuilder.Sql("""
            CREATE FUNCTION app_session_record(cid bigint, sid bigint, heroes bigint[]) RETURNS boolean
            LANGUAGE plpgsql SECURITY DEFINER SET search_path = public, pg_temp AS $fn$
            DECLARE
                picked bigint[] := COALESCE(heroes, '{}'::bigint[]);
            BEGIN
                IF public.app_user_id() IS NULL OR public.app_campaign_archived(cid)
                   OR COALESCE(public.app_campaign_role(cid), '') NOT IN ('Owner','CoDm')
                   OR NOT EXISTS (SELECT 1 FROM public."CampaignSessions" s
                                   WHERE s."Id" = sid AND s."CampaignId" = cid AND s."EndedAt" IS NOT NULL)
                   OR EXISTS (SELECT 1 FROM unnest(picked) x(id) WHERE NOT EXISTS (
                                  SELECT 1 FROM public."Heroes" h
                                   WHERE h."Id" = x.id AND h."CampaignId" = cid
                                     AND public.app_session_plays(cid, h."UserId"))) THEN
                    RETURN false;
                END IF;

                INSERT INTO public."CampaignSessionPlayers" ("SessionId", "UserId", "CampaignId", "State", "UpdatedAt")
                SELECT DISTINCT sid, h."UserId", cid, 'Joined', now() FROM public."Heroes" h
                 WHERE h."Id" = ANY(picked) AND h."CampaignId" = cid
                ON CONFLICT DO NOTHING;
                INSERT INTO public."CampaignSessionHeroes" ("SessionId", "HeroId", "CampaignId", "AddedAt")
                SELECT sid, h."Id", cid, now() FROM public."Heroes" h
                 WHERE h."Id" = ANY(picked) AND h."CampaignId" = cid
                ON CONFLICT DO NOTHING;
                RETURN true;
            END
            $fn$;
            """);
        migrationBuilder.Sql($"REVOKE ALL ON FUNCTION {Record} FROM PUBLIC;");
        migrationBuilder.Sql($"GRANT EXECUTE ON FUNCTION {Record} TO dnd_app;");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.Sql($"DROP FUNCTION {Record};");

        // The policies go with their table.
        migrationBuilder.DropTable(
            name: "CampaignStoryPastes");

        migrationBuilder.DropColumn(
            name: "FromStory",
            table: "CampaignSessions");
    }
}