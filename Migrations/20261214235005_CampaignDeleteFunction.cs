using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DndMcpAICsharpFun.Migrations;

/// <summary>
/// <c>app_delete_campaign(cid)</c>: the Owner (or system mode) deletes a campaign. Other members' heroes go back to them
/// as practice heroes, their Bastions are unassigned, and what the Owner owns in it is deleted. A SECURITY DEFINER
/// function (a member's rows are not the Owner's to touch under the row policies), so it checks the caller itself.
/// </summary>
public partial class _20261214235005_CampaignDeleteFunction : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.Sql("""
            CREATE FUNCTION app_delete_campaign(cid bigint) RETURNS boolean LANGUAGE plpgsql SECURITY DEFINER
            SET search_path = public, pg_temp AS $fn$
            DECLARE
                owner_id bigint;
                edition integer;
                archived boolean;
            BEGIN
                SELECT c."UserId", c."Edition", c."ArchivedAt" IS NOT NULL INTO owner_id, edition, archived
                  FROM public."Campaigns" c WHERE c."Id" = cid;
                IF NOT FOUND THEN RETURN false; END IF;

                -- Only system mode, or the Owner of a live campaign.
                IF NOT public.app_is_system() THEN
                    IF public.app_user_id() IS NULL OR public.app_user_id() <> owner_id OR archived THEN
                        RETURN false;
                    END IF;
                END IF;

                -- Other members' heroes: out of combat and out of other Bastions, then back to practice.
                DELETE FROM public."Combatants" x
                 WHERE x."HeroId" IN (SELECT h."Id" FROM public."Heroes" h WHERE h."CampaignId" = cid AND h."UserId" <> owner_id);
                -- (links from Bastions the hero's own player does not own)
                DELETE FROM public."BastionHeroes" l
                 USING public."Heroes" h, public."Bastions" b
                 WHERE l."HeroId" = h."Id" AND l."BastionId" = b."Id"
                   AND h."CampaignId" = cid AND h."UserId" <> owner_id AND b."UserId" <> h."UserId";
                UPDATE public."Heroes" h SET "CampaignId" = NULL, "PracticeEdition" = edition
                 WHERE h."CampaignId" = cid AND h."UserId" <> owner_id;

                -- Every Bastion in the campaign is unassigned, not deleted.
                UPDATE public."Bastions" b SET "CampaignId" = NULL WHERE b."CampaignId" = cid;

                -- What the Owner keeps in it goes with the campaign.
                DELETE FROM public."BastionHeroes" l
                 WHERE l."HeroId" IN (SELECT h."Id" FROM public."Heroes" h WHERE h."CampaignId" = cid);
                DELETE FROM public."HeroSnapshots" s
                 WHERE s."HeroId" IN (SELECT h."Id" FROM public."Heroes" h WHERE h."CampaignId" = cid);
                DELETE FROM public."Heroes" h WHERE h."CampaignId" = cid;
                DELETE FROM public."Notes" n WHERE n."CampaignId" = cid;
                DELETE FROM public."CampaignLogEntries" x WHERE x."CampaignId" = cid;
                DELETE FROM public."ChatTurns" t WHERE t."CampaignId" = cid;
                DELETE FROM public."Combatants" x
                 WHERE x."CombatId" IN (SELECT c."Id" FROM public."Combats" c WHERE c."CampaignId" = cid);
                DELETE FROM public."Combats" c WHERE c."CampaignId" = cid;
                DELETE FROM public."CampaignMembers" m WHERE m."CampaignId" = cid;
                DELETE FROM public."Campaigns" c WHERE c."Id" = cid;
                RETURN true;
            END
            $fn$;
            """);
        migrationBuilder.Sql("REVOKE ALL ON FUNCTION app_delete_campaign(bigint) FROM PUBLIC;");
        migrationBuilder.Sql("GRANT EXECUTE ON FUNCTION app_delete_campaign(bigint) TO dnd_app;");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.Sql("DROP FUNCTION app_delete_campaign(bigint);");
    }
}