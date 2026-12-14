using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DndMcpAICsharpFun.Migrations;

/// <summary>
/// Review fixes to <c>CampaignRowSecurity</c>: a Viewer cannot write Bastion turns or remove a Bastion that sits in a
/// campaign, and <c>Heroes.UserId</c> / <c>Bastions.UserId</c> change only in system mode (a Co-DM could otherwise take
/// a party hero by setting UserId to themselves).
/// </summary>
public partial class _20261214232109_CampaignRowSecurityFixes : Migration
{
    private const string Sys = "app_is_system() OR app_is_definer()";

    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        // Own-row branch now needs a playing role; Owner/Co-DM may still update any Bastion in a live campaign.
        migrationBuilder.Sql("""
            CREATE OR REPLACE FUNCTION app_bastion_writable(b_user bigint, cid bigint) RETURNS boolean LANGUAGE sql STABLE SECURITY DEFINER
            SET search_path = public, pg_temp AS $fn$
                SELECT COALESCE(CASE WHEN cid IS NULL THEN b_user = app_user_id()
                    ELSE NOT app_campaign_archived(cid) AND (
                        (b_user = app_user_id() AND app_campaign_role(cid) IN ('Owner','CoDm','Player'))
                        OR app_campaign_role(cid) IN ('Owner','CoDm')) END, false)
            $fn$;
            """);

        // A practice Bastion (no campaign) stays removable by its owner; one in a campaign needs a playing role.
        migrationBuilder.Sql("DROP POLICY \"Bastions_delete\" ON \"Bastions\";");
        migrationBuilder.Sql($"""
            CREATE POLICY "Bastions_delete" ON "Bastions" FOR DELETE USING ({Sys} OR ("UserId" = app_user_id() AND
                ("CampaignId" IS NULL OR (NOT app_campaign_archived("CampaignId")
                    AND app_campaign_role("CampaignId") IN ('Owner','CoDm','Player')))));
            """);

        migrationBuilder.Sql("""
            CREATE FUNCTION app_forbid_user_reassign() RETURNS trigger LANGUAGE plpgsql
            SET search_path = public, pg_temp AS $fn$
            BEGIN
                IF NEW."UserId" IS DISTINCT FROM OLD."UserId" AND NOT public.app_is_system() THEN
                    RAISE EXCEPTION 'UserId can only be changed in system mode' USING ERRCODE = '42501';
                END IF;
                RETURN NEW;
            END
            $fn$;
            """);
        migrationBuilder.Sql("REVOKE ALL ON FUNCTION app_forbid_user_reassign() FROM PUBLIC;");
        foreach (var table in new[] { "Heroes", "Bastions" })
            migrationBuilder.Sql($"""
                CREATE TRIGGER "{table}_forbid_user_reassign" BEFORE UPDATE OF "UserId" ON "{table}"
                FOR EACH ROW EXECUTE FUNCTION app_forbid_user_reassign();
                """);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        foreach (var table in new[] { "Heroes", "Bastions" })
            migrationBuilder.Sql($"DROP TRIGGER \"{table}_forbid_user_reassign\" ON \"{table}\";");
        migrationBuilder.Sql("DROP FUNCTION app_forbid_user_reassign();");

        migrationBuilder.Sql("DROP POLICY \"Bastions_delete\" ON \"Bastions\";");
        migrationBuilder.Sql($"""
            CREATE POLICY "Bastions_delete" ON "Bastions" FOR DELETE USING ({Sys} OR ("UserId" = app_user_id() AND
                ("CampaignId" IS NULL OR NOT app_campaign_archived("CampaignId"))));
            """);

        migrationBuilder.Sql("""
            CREATE OR REPLACE FUNCTION app_bastion_writable(b_user bigint, cid bigint) RETURNS boolean LANGUAGE sql STABLE SECURITY DEFINER
            SET search_path = public, pg_temp AS $fn$
                SELECT COALESCE(CASE WHEN cid IS NULL THEN b_user = app_user_id()
                    ELSE NOT app_campaign_archived(cid)
                        AND (b_user = app_user_id() OR app_campaign_role(cid) IN ('Owner','CoDm')) END, false)
            $fn$;
            """);
    }
}