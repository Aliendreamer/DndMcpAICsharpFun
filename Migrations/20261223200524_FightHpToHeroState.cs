using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DndMcpAICsharpFun.Migrations;

/// <summary>
/// <c>app_save_fight_hp</c> writes the approved HP onto the hero's state instead of adding a version of its sheet. Name,
/// arguments and refusals are the same, and replacing keeps who may call it.
/// </summary>
public partial class _20261223200524_FightHpToHeroState : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder) => migrationBuilder.Sql("""
        CREATE OR REPLACE FUNCTION app_save_fight_hp(combatant bigint, hp integer) RETURNS boolean LANGUAGE plpgsql SECURITY DEFINER
        SET search_path = public, pg_temp AS $fn$
        DECLARE
            hid bigint;
            cid bigint;
        BEGIN
            SELECT x."HeroId", c."CampaignId" INTO hid, cid
              FROM public."Combatants" x
              JOIN public."Combats" c ON c."Id" = x."CombatId"
              JOIN public."Heroes" h ON h."Id" = x."HeroId" AND h."CampaignId" = c."CampaignId"
              JOIN public."Campaigns" k ON k."Id" = c."CampaignId"
             WHERE x."Id" = combatant AND x."IsPlayer" AND c."Status" = 'Active' AND k."ArchivedAt" IS NULL;
            IF NOT FOUND THEN RETURN false; END IF;

            IF NOT public.app_is_system()
               AND COALESCE(public.app_campaign_role(cid), '') NOT IN ('Owner','CoDm') THEN
                RETURN false;
            END IF;

            UPDATE public."HeroStates" SET "CurrentHp" = GREATEST(hp, 0), "UpdatedAt" = clock_timestamp()
             WHERE "HeroId" = hid;
            RETURN FOUND;
        END
        $fn$;
        """);

    /// <summary>The body of <c>SaveFightHp</c>, unchanged.</summary>
    protected override void Down(MigrationBuilder migrationBuilder) => migrationBuilder.Sql("""
        CREATE OR REPLACE FUNCTION app_save_fight_hp(combatant bigint, hp integer) RETURNS boolean LANGUAGE plpgsql SECURITY DEFINER
        SET search_path = public, pg_temp AS $fn$
        DECLARE
            hid bigint;
            cid bigint;
            fight text;
        BEGIN
            SELECT x."HeroId", c."CampaignId", c."Name" INTO hid, cid, fight
              FROM public."Combatants" x
              JOIN public."Combats" c ON c."Id" = x."CombatId"
              JOIN public."Heroes" h ON h."Id" = x."HeroId" AND h."CampaignId" = c."CampaignId"
              JOIN public."Campaigns" k ON k."Id" = c."CampaignId"
             WHERE x."Id" = combatant AND x."IsPlayer" AND c."Status" = 'Active' AND k."ArchivedAt" IS NULL;
            IF NOT FOUND THEN RETURN false; END IF;

            IF NOT public.app_is_system()
               AND COALESCE(public.app_campaign_role(cid), '') NOT IN ('Owner','CoDm') THEN
                RETURN false;
            END IF;

            INSERT INTO public."HeroSnapshots"
                   ("HeroId", "SessionNumber", "SessionLabel", "Level", "CreatedAt", "CharacterJson")
            SELECT s."HeroId", s."SessionNumber", 'Post-combat: ' || fight, s."Level", clock_timestamp(),
                   jsonb_set(s."CharacterJson"::jsonb, '{CurrentHitPoints}', to_jsonb(hp))::text
              FROM public."HeroSnapshots" s
             WHERE s."HeroId" = hid
             ORDER BY s."CreatedAt" DESC
             LIMIT 1;
            RETURN FOUND;
        END
        $fn$;
        """);
}
