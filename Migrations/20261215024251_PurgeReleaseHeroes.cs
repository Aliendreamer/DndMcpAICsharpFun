using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DndMcpAICsharpFun.Migrations;

/// <summary>
/// <c>app_purge_release_heroes(uid)</c>: the user purge (system mode only) takes every campaign hero of the purged user
/// out of fights and other members' Bastions through <c>app_release_hero</c> (which advances a fight's turn), so the
/// ordinary hero delete that follows leaves nothing dangling in campaigns that outlive the user.
/// </summary>
public partial class _20261215024251_PurgeReleaseHeroes : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.Sql("""
            CREATE FUNCTION app_purge_release_heroes(uid bigint) RETURNS void LANGUAGE plpgsql SECURITY DEFINER
            SET search_path = public, pg_temp AS $fn$
            DECLARE
                hid bigint;
            BEGIN
                IF NOT public.app_is_system() THEN
                    RAISE EXCEPTION 'system mode required' USING ERRCODE = '42501';
                END IF;
                FOR hid IN
                    SELECT h."Id" FROM public."Heroes" h WHERE h."UserId" = uid AND h."CampaignId" IS NOT NULL
                LOOP
                    PERFORM public.app_release_hero(hid);
                END LOOP;
            END
            $fn$;
            """);
        migrationBuilder.Sql("REVOKE ALL ON FUNCTION app_purge_release_heroes(bigint) FROM PUBLIC;");
        migrationBuilder.Sql("GRANT EXECUTE ON FUNCTION app_purge_release_heroes(bigint) TO dnd_app;");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.Sql("DROP FUNCTION app_purge_release_heroes(bigint);");
    }
}