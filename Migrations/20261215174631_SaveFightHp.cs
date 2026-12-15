using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DndMcpAICsharpFun.Migrations;

/// <summary>
/// <c>app_save_fight_hp(combatant, hp)</c>: when a fight ends, the campaign's Owner or Co-DM writes the approved HP onto a
/// hero in it, another player's too. It only works while the fight is active, and the new snapshot is a copy of the
/// hero's latest one with the current hit points changed: the rest of the sheet stays the player's own.
/// </summary>
public partial class _20261215174631_SaveFightHp : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.Sql("""
            CREATE FUNCTION app_save_fight_hp(combatant bigint, hp integer) RETURNS boolean LANGUAGE plpgsql SECURITY DEFINER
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
        migrationBuilder.Sql("REVOKE ALL ON FUNCTION app_save_fight_hp(bigint, integer) FROM PUBLIC;");
        migrationBuilder.Sql("GRANT EXECUTE ON FUNCTION app_save_fight_hp(bigint, integer) TO dnd_app;");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.Sql("DROP FUNCTION app_save_fight_hp(bigint, integer);");
    }
}
