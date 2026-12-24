using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DndMcpAICsharpFun.Migrations;

/// <summary>
/// A fighter has temporary hit points, and <c>app_save_fight_hp</c> writes them onto the hero's state with the approved HP.
/// The third argument makes it another function, so the old one is dropped; refusals and who may call it are the same. No
/// new policy: whoever may change a fighter's row may change this.
/// </summary>
public partial class _20261224115512_FightTempHp : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<int>(
            name: "TempHp",
            table: "Combatants",
            type: "integer",
            nullable: false,
            defaultValue: 0);

        migrationBuilder.Sql("DROP FUNCTION app_save_fight_hp(bigint, integer);");
        migrationBuilder.Sql("""
            CREATE FUNCTION app_save_fight_hp(combatant bigint, hp integer, temp integer) RETURNS boolean LANGUAGE plpgsql SECURITY DEFINER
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

                UPDATE public."HeroStates"
                   SET "CurrentHp" = GREATEST(hp, 0), "TempHp" = GREATEST(temp, 0), "UpdatedAt" = clock_timestamp()
                 WHERE "HeroId" = hid;
                RETURN FOUND;
            END
            $fn$;
            """);
        migrationBuilder.Sql("REVOKE ALL ON FUNCTION app_save_fight_hp(bigint, integer, integer) FROM PUBLIC;");
        migrationBuilder.Sql("GRANT EXECUTE ON FUNCTION app_save_fight_hp(bigint, integer, integer) TO dnd_app;");
    }

    /// <summary>The function of <c>FightHpToHeroState</c>, unchanged.</summary>
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.Sql("DROP FUNCTION app_save_fight_hp(bigint, integer, integer);");
        migrationBuilder.Sql("""
            CREATE FUNCTION app_save_fight_hp(combatant bigint, hp integer) RETURNS boolean LANGUAGE plpgsql SECURITY DEFINER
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
        migrationBuilder.Sql("REVOKE ALL ON FUNCTION app_save_fight_hp(bigint, integer) FROM PUBLIC;");
        migrationBuilder.Sql("GRANT EXECUTE ON FUNCTION app_save_fight_hp(bigint, integer) TO dnd_app;");

        migrationBuilder.DropColumn(
            name: "TempHp",
            table: "Combatants");
    }
}
