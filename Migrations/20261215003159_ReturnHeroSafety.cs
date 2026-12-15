using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DndMcpAICsharpFun.Migrations;

/// <summary>
/// Two review fixes to the return-hero functions: <c>app_return_hero</c> compares the caller's role NULL-safely (a caller
/// with no membership at all used to slip past the role check), and <c>app_release_hero</c> clears a fight's turn pointer
/// when it deletes the combatant the pointer names (the next advance then starts from the top of the order).
/// </summary>
public partial class _20261215003159_ReturnHeroSafety : Migration
{
    private const string ClearPointer = """
        UPDATE public."Combats" c SET "CurrentTurnCombatantId" = NULL
         WHERE c."CurrentTurnCombatantId" IN (SELECT x."Id" FROM public."Combatants" x WHERE x."HeroId" = hid);
        """;

    private static string ReleaseHero(bool clearPointer) => $$"""
        CREATE OR REPLACE FUNCTION app_release_hero(hid bigint) RETURNS void LANGUAGE plpgsql SECURITY DEFINER
        SET search_path = public, pg_temp AS $fn$
        BEGIN
            {{(clearPointer ? ClearPointer : "")}}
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
        """;

    private static string ReturnHero(string roleTest) => $$"""
        CREATE OR REPLACE FUNCTION app_return_hero(hid bigint) RETURNS boolean LANGUAGE plpgsql SECURITY DEFINER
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
                   OR {{roleTest}} THEN
                    RETURN false;
                END IF;
            END IF;

            PERFORM public.app_release_hero(hid);
            RETURN true;
        END
        $fn$;
        """;

    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.Sql(ReleaseHero(clearPointer: true));
        migrationBuilder.Sql(ReturnHero("COALESCE(public.app_campaign_role(cid), '') NOT IN ('Owner','CoDm','Player')"));
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.Sql(ReleaseHero(clearPointer: false));
        migrationBuilder.Sql(ReturnHero("public.app_campaign_role(cid) NOT IN ('Owner','CoDm','Player')"));
    }
}
