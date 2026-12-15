using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DndMcpAICsharpFun.Migrations;

/// <summary>
/// Final review fixes: <c>app_campaign_owner</c> / <c>app_campaign_archived</c> answer NULL to a caller with no role in the
/// campaign (invoker rights, so definer and system mode still see through); a hero cannot leave its campaign except through
/// the definer functions; a Bastion link needs a hero of the Bastion's owner, in the same campaign unless the Bastion is still practice (as
/// <c>LinkHeroAsync</c> requires); and the
/// runtime login cannot write the EF migrations history.
/// </summary>
public partial class _20261215032910_CampaignMembersFinalFixes : Migration
{
    private const string Sys = "app_is_system() OR app_is_definer()";

    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        // Invoker rights on purpose: app_is_definer() must see the caller, not the function owner. The Campaigns SELECT
        // policy already agrees with the role gate, so row security cannot hide a row the gate lets through.
        migrationBuilder.Sql("""
            CREATE OR REPLACE FUNCTION app_campaign_owner(cid bigint) RETURNS bigint LANGUAGE sql STABLE
            SET search_path = public, pg_temp AS $fn$
                SELECT c."UserId" FROM public."Campaigns" c WHERE c."Id" = cid
                   AND (public.app_is_system() OR public.app_is_definer()
                        OR c."UserId" = public.app_user_id() OR public.app_campaign_role(cid) IS NOT NULL)
            $fn$;
            """);
        migrationBuilder.Sql("""
            CREATE OR REPLACE FUNCTION app_campaign_archived(cid bigint) RETURNS boolean LANGUAGE sql STABLE
            SET search_path = public, pg_temp AS $fn$
                SELECT CASE WHEN public.app_is_system() OR public.app_is_definer() OR public.app_campaign_role(cid) IS NOT NULL
                    THEN COALESCE((SELECT c."ArchivedAt" IS NOT NULL FROM public."Campaigns" c WHERE c."Id" = cid), false) END
            $fn$;
            """);

        migrationBuilder.Sql("""
            CREATE FUNCTION app_forbid_hero_leaving_campaign() RETURNS trigger LANGUAGE plpgsql
            SET search_path = public, pg_temp AS $fn$
            BEGIN
                IF OLD."CampaignId" IS NOT NULL AND NEW."CampaignId" IS NULL
                   AND NOT (public.app_is_system() OR public.app_is_definer()) THEN
                    RAISE EXCEPTION 'A hero leaves its campaign only through app_return_hero' USING ERRCODE = '42501';
                END IF;
                RETURN NEW;
            END
            $fn$;
            """);
        migrationBuilder.Sql("REVOKE ALL ON FUNCTION app_forbid_hero_leaving_campaign() FROM PUBLIC;");
        migrationBuilder.Sql("""
            CREATE TRIGGER "Heroes_forbid_leaving_campaign" BEFORE UPDATE OF "CampaignId" ON "Heroes"
            FOR EACH ROW EXECUTE FUNCTION app_forbid_hero_leaving_campaign();
            """);

        migrationBuilder.Sql("DROP POLICY \"BastionHeroes_insert\" ON \"BastionHeroes\";");
        migrationBuilder.Sql($"""
            CREATE POLICY "BastionHeroes_insert" ON "BastionHeroes" FOR INSERT WITH CHECK ({Sys}
                OR (app_can_write_bastion("BastionId") AND EXISTS (
                    SELECT 1 FROM "Bastions" b JOIN "Heroes" h ON h."UserId" = b."UserId"
                        AND (b."CampaignId" IS NULL OR h."CampaignId" = b."CampaignId")
                    WHERE b."Id" = "BastionId" AND h."Id" = "HeroId")));
            """);

        migrationBuilder.Sql("""REVOKE INSERT, UPDATE, DELETE ON "__EFMigrationsHistory" FROM dnd_app;""");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.Sql("""GRANT INSERT, UPDATE, DELETE ON "__EFMigrationsHistory" TO dnd_app;""");

        migrationBuilder.Sql("DROP POLICY \"BastionHeroes_insert\" ON \"BastionHeroes\";");
        migrationBuilder.Sql($"""
            CREATE POLICY "BastionHeroes_insert" ON "BastionHeroes" FOR INSERT WITH CHECK ({Sys} OR app_can_write_bastion("BastionId"));
            """);

        migrationBuilder.Sql("""DROP TRIGGER "Heroes_forbid_leaving_campaign" ON "Heroes";""");
        migrationBuilder.Sql("DROP FUNCTION app_forbid_hero_leaving_campaign();");

        migrationBuilder.Sql("""
            CREATE OR REPLACE FUNCTION app_campaign_archived(cid bigint) RETURNS boolean LANGUAGE sql STABLE SECURITY DEFINER
            SET search_path = public, pg_temp AS $fn$
                SELECT COALESCE((SELECT c."ArchivedAt" IS NOT NULL FROM public."Campaigns" c WHERE c."Id" = cid), false)
            $fn$;
            """);
        migrationBuilder.Sql("""
            CREATE OR REPLACE FUNCTION app_campaign_owner(cid bigint) RETURNS bigint LANGUAGE sql STABLE SECURITY DEFINER
            SET search_path = public, pg_temp AS $fn$
                SELECT c."UserId" FROM public."Campaigns" c WHERE c."Id" = cid
            $fn$;
            """);
    }
}