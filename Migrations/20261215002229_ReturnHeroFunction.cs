using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DndMcpAICsharpFun.Migrations;

/// <summary>
/// <c>app_return_hero(hid)</c>: a player takes their hero out of a live campaign. The hero leaves every fight and every
/// Bastion link it has to a Bastion its player does not own, then goes back to practice in the campaign's edition. The
/// shared cleanup is <c>app_release_hero</c> (internal, no grant to the runtime role), which <c>app_delete_campaign</c>
/// now reuses for each member hero.
/// </summary>
public partial class _20261215002229_ReturnHeroFunction : Migration
{
    private const string DeleteFunctionBefore = """
        CREATE OR REPLACE FUNCTION app_delete_campaign(cid bigint) RETURNS boolean LANGUAGE plpgsql SECURITY DEFINER
        SET search_path = public, pg_temp AS $fn$
        DECLARE
            owner_id bigint;
            edition integer;
            archived boolean;
        BEGIN
            SELECT c."UserId", c."Edition", c."ArchivedAt" IS NOT NULL INTO owner_id, edition, archived
              FROM public."Campaigns" c WHERE c."Id" = cid;
            IF NOT FOUND THEN RETURN false; END IF;

            IF NOT public.app_is_system() THEN
                IF public.app_user_id() IS NULL OR public.app_user_id() <> owner_id OR archived THEN
                    RETURN false;
                END IF;
            END IF;

            DELETE FROM public."Combatants" x
             WHERE x."HeroId" IN (SELECT h."Id" FROM public."Heroes" h WHERE h."CampaignId" = cid AND h."UserId" <> owner_id);
            DELETE FROM public."BastionHeroes" l
             USING public."Heroes" h, public."Bastions" b
             WHERE l."HeroId" = h."Id" AND l."BastionId" = b."Id"
               AND h."CampaignId" = cid AND h."UserId" <> owner_id AND b."UserId" <> h."UserId";
            UPDATE public."Heroes" h SET "CampaignId" = NULL, "PracticeEdition" = edition
             WHERE h."CampaignId" = cid AND h."UserId" <> owner_id;

            UPDATE public."Bastions" b SET "CampaignId" = NULL WHERE b."CampaignId" = cid;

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
        """;

    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        // Internal cleanup, no checks: reachable only from the checked definer functions below.
        migrationBuilder.Sql("""
            CREATE FUNCTION app_release_hero(hid bigint) RETURNS void LANGUAGE plpgsql SECURITY DEFINER
            SET search_path = public, pg_temp AS $fn$
            BEGIN
                DELETE FROM public."Combatants" x WHERE x."HeroId" = hid;
                DELETE FROM public."BastionHeroes" l
                 USING public."Heroes" h, public."Bastions" b
                 WHERE h."Id" = hid AND l."HeroId" = hid AND l."BastionId" = b."Id" AND b."UserId" <> h."UserId";
                UPDATE public."Heroes" h
                   SET "CampaignId" = NULL,
                       "PracticeEdition" = (SELECT c."Edition" FROM public."Campaigns" c WHERE c."Id" = h."CampaignId")
                 WHERE h."Id" = hid AND h."CampaignId" IS NOT NULL;
            END
            $fn$;
            """);
        migrationBuilder.Sql("REVOKE ALL ON FUNCTION app_release_hero(bigint) FROM PUBLIC;");

        migrationBuilder.Sql("""
            CREATE FUNCTION app_return_hero(hid bigint) RETURNS boolean LANGUAGE plpgsql SECURITY DEFINER
            SET search_path = public, pg_temp AS $fn$
            DECLARE
                hero_user bigint;
                cid bigint;
                archived boolean;
            BEGIN
                SELECT h."UserId", h."CampaignId" INTO hero_user, cid FROM public."Heroes" h WHERE h."Id" = hid;
                IF NOT FOUND OR cid IS NULL THEN RETURN false; END IF;
                SELECT c."ArchivedAt" IS NOT NULL INTO archived FROM public."Campaigns" c WHERE c."Id" = cid;
                IF archived THEN RETURN false; END IF;

                -- The hero's player (who must still play in the campaign), or system mode.
                IF NOT public.app_is_system() THEN
                    IF public.app_user_id() IS NULL OR public.app_user_id() <> hero_user
                       OR public.app_campaign_role(cid) NOT IN ('Owner','CoDm','Player') THEN
                        RETURN false;
                    END IF;
                END IF;

                PERFORM public.app_release_hero(hid);
                RETURN true;
            END
            $fn$;
            """);
        migrationBuilder.Sql("REVOKE ALL ON FUNCTION app_return_hero(bigint) FROM PUBLIC;");
        migrationBuilder.Sql("GRANT EXECUTE ON FUNCTION app_return_hero(bigint) TO dnd_app;");

        migrationBuilder.Sql("""
            CREATE OR REPLACE FUNCTION app_delete_campaign(cid bigint) RETURNS boolean LANGUAGE plpgsql SECURITY DEFINER
            SET search_path = public, pg_temp AS $fn$
            DECLARE
                owner_id bigint;
                archived boolean;
                member_hero bigint;
            BEGIN
                SELECT c."UserId", c."ArchivedAt" IS NOT NULL INTO owner_id, archived
                  FROM public."Campaigns" c WHERE c."Id" = cid;
                IF NOT FOUND THEN RETURN false; END IF;

                -- Only system mode, or the Owner of a live campaign.
                IF NOT public.app_is_system() THEN
                    IF public.app_user_id() IS NULL OR public.app_user_id() <> owner_id OR archived THEN
                        RETURN false;
                    END IF;
                END IF;

                -- Other members' heroes: out of fights and foreign Bastions, back to practice.
                FOR member_hero IN
                    SELECT h."Id" FROM public."Heroes" h WHERE h."CampaignId" = cid AND h."UserId" <> owner_id
                LOOP
                    PERFORM public.app_release_hero(member_hero);
                END LOOP;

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
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.Sql(DeleteFunctionBefore);
        migrationBuilder.Sql("DROP FUNCTION app_return_hero(bigint);");
        migrationBuilder.Sql("DROP FUNCTION app_release_hero(bigint);");
    }
}