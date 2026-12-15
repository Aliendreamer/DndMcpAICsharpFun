using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DndMcpAICsharpFun.Migrations;

/// <summary>
/// <c>app_release_hero</c> moves a fight's turn pointer to the next combatant in initiative order (wrapping to the top)
/// when it deletes the combatant whose turn it is, the same way <c>CombatRepository.RemoveCombatantAsync</c> does, so
/// nobody skips a turn. Signature, SECURITY DEFINER, search_path and grants are unchanged.
/// </summary>
public partial class _20261215004919_ReleaseHeroAdvancesTurn : Migration
{
    private const string Tail = """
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

    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        // Same order as CombatantOrder.Sort: roll set first, roll, modifier, players first, AddedOrder, Id.
        migrationBuilder.Sql("""
            CREATE OR REPLACE FUNCTION app_release_hero(hid bigint) RETURNS void LANGUAGE plpgsql SECURITY DEFINER
            SET search_path = public, pg_temp AS $fn$
            DECLARE
                fight record;
                next_id bigint;
            BEGIN
                FOR fight IN
                    SELECT c."Id" AS combat_id, c."CurrentTurnCombatantId" AS cur_id
                      FROM public."Combats" c
                      JOIN public."Combatants" x ON x."Id" = c."CurrentTurnCombatantId"
                     WHERE x."HeroId" = hid
                LOOP
                    WITH ranked AS (
                        SELECT y."Id", y."HeroId", row_number() OVER (
                            ORDER BY (y."InitiativeRoll" IS NOT NULL) DESC, COALESCE(y."InitiativeRoll", 0) DESC,
                                     y."InitiativeModifier" DESC, y."IsPlayer" DESC, y."AddedOrder", y."Id") AS rn
                          FROM public."Combatants" y WHERE y."CombatId" = fight.combat_id)
                    SELECT COALESCE(
                        (SELECT r."Id" FROM ranked r
                          WHERE r.rn > (SELECT q.rn FROM ranked q WHERE q."Id" = fight.cur_id)
                            AND r."HeroId" IS DISTINCT FROM hid ORDER BY r.rn LIMIT 1),
                        (SELECT r."Id" FROM ranked r WHERE r."HeroId" IS DISTINCT FROM hid ORDER BY r.rn LIMIT 1))
                      INTO next_id;
                    UPDATE public."Combats" c SET "CurrentTurnCombatantId" = next_id WHERE c."Id" = fight.combat_id;
                END LOOP;
            """ + "\n" + Tail);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.Sql("""
            CREATE OR REPLACE FUNCTION app_release_hero(hid bigint) RETURNS void LANGUAGE plpgsql SECURITY DEFINER
            SET search_path = public, pg_temp AS $fn$
            BEGIN
                UPDATE public."Combats" c SET "CurrentTurnCombatantId" = NULL
                 WHERE c."CurrentTurnCombatantId" IN (SELECT x."Id" FROM public."Combatants" x WHERE x."HeroId" = hid);
            """ + "\n" + Tail);
    }
}
