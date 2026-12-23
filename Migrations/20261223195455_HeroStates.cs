using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DndMcpAICsharpFun.Migrations;

/// <summary>Each hero's current state (hit points, used slots and Hit Dice, exhaustion), with row-level security (see
/// <c>app_hero_state_writable</c>).</summary>
public partial class _20261223195455_HeroStates : Migration
{
    private const string Sys = "app_is_system() OR app_is_definer()";

    /// <summary>The current hit points a sheet was saved with, at least 0; 0 when the text holds none.</summary>
    private static string SheetHp(string json) => $"""
        COALESCE(CASE WHEN {json} IS JSON OBJECT THEN
            CASE WHEN jsonb_typeof({json}::jsonb -> 'CurrentHitPoints') = 'number'
                 THEN LEAST(GREATEST(({json}::jsonb ->> 'CurrentHitPoints')::numeric, 0), 2147483647)::integer END END, 0)
        """;

    /// <summary>A row for a hero that has spent nothing.</summary>
    private static string InsertState(string heroId, string hp, string from) => $"""
        INSERT INTO public."HeroStates" ("HeroId", "CurrentHp", "TempHp", "UsedSlots", "UsedPactSlots", "SpentHitDice",
                                         "Exhaustion", "UpdatedAt")
        SELECT {heroId}, {hp}, 0, array_fill(0, ARRAY[9]), 0, jsonb_build_object(), 0, now() {from}
        """;

    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "HeroStates",
            columns: table => new
            {
                HeroId = table.Column<long>(type: "bigint", nullable: false),
                CurrentHp = table.Column<int>(type: "integer", nullable: false),
                TempHp = table.Column<int>(type: "integer", nullable: false),
                UsedSlots = table.Column<int[]>(type: "integer[]", nullable: false),
                UsedPactSlots = table.Column<int>(type: "integer", nullable: false),
                SpentHitDice = table.Column<string>(type: "jsonb", nullable: false),
                Exhaustion = table.Column<int>(type: "integer", nullable: false),
                UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_HeroStates", x => x.HeroId);
                table.CheckConstraint("CK_HeroStates_Exhaustion", "\"Exhaustion\" BETWEEN 0 AND 6");
                table.CheckConstraint("CK_HeroStates_NotNegative", "\"CurrentHp\" >= 0 AND \"TempHp\" >= 0 AND \"UsedPactSlots\" >= 0");
                table.CheckConstraint("CK_HeroStates_UsedSlots", "cardinality(\"UsedSlots\") = 9 AND array_position(\"UsedSlots\", NULL) IS NULL AND 0 <= ALL (\"UsedSlots\")");
                table.ForeignKey(
                    name: "FK_HeroStates_Heroes_HeroId",
                    column: x => x.HeroId,
                    principalTable: "Heroes",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        // The heroes there are already: their newest version's hit points and nothing spent. System mode, so that the
        // read passes the forced row-level security of an owner that is no superuser.
        migrationBuilder.Sql("SELECT set_config('app.mode', 'system', true);");
        migrationBuilder.Sql(InsertState(
            "h.\"Id\"",
            $"""
             COALESCE((SELECT {SheetHp("s.\"CharacterJson\"")} FROM public."HeroSnapshots" s WHERE s."HeroId" = h."Id"
                        ORDER BY s."CreatedAt" DESC, s."Id" DESC LIMIT 1), 0)
             """,
            "FROM public.\"Heroes\" h") + ";");
        migrationBuilder.Sql("SELECT set_config('app.mode', '', true);");

        // Heroes from now on: the row comes with the first version. SECURITY DEFINER, so whoever saved it may. No foreign key
        // ties a version to its hero, so one without a hero is left alone.
        migrationBuilder.Sql($"""
            CREATE FUNCTION app_hero_state_create() RETURNS trigger LANGUAGE plpgsql SECURITY DEFINER
            SET search_path = public, pg_temp AS $fn$
            BEGIN
                {InsertState("h.\"Id\"", SheetHp("NEW.\"CharacterJson\""), "FROM public.\"Heroes\" h WHERE h.\"Id\" = NEW.\"HeroId\"")}
                ON CONFLICT ("HeroId") DO NOTHING;
                RETURN NULL;
            END
            $fn$;
            """);
        migrationBuilder.Sql("REVOKE ALL ON FUNCTION app_hero_state_create() FROM PUBLIC;");
        migrationBuilder.Sql("""
            CREATE TRIGGER "HeroSnapshots_create_hero_state" AFTER INSERT ON "HeroSnapshots"
            FOR EACH ROW EXECUTE FUNCTION app_hero_state_create();
            """);

        migrationBuilder.Sql("""REVOKE ALL ON TABLE "HeroStates" FROM PUBLIC, dnd_app;""");
        migrationBuilder.Sql("""GRANT SELECT, INSERT, UPDATE, DELETE ON TABLE "HeroStates" TO dnd_app;""");
        migrationBuilder.Sql("""ALTER TABLE "HeroStates" ENABLE ROW LEVEL SECURITY;""");
        migrationBuilder.Sql("""ALTER TABLE "HeroStates" FORCE ROW LEVEL SECURITY;""");

        // The hero's owner, and the Owner and Co-DMs of its campaign; nobody while the campaign is archived.
        migrationBuilder.Sql("""
            CREATE FUNCTION app_hero_state_writable(hid bigint) RETURNS boolean LANGUAGE sql STABLE SECURITY DEFINER
            SET search_path = public, pg_temp AS $fn$
                SELECT COALESCE((SELECT (h."CampaignId" IS NULL OR NOT app_campaign_archived(h."CampaignId"))
                                        AND (h."UserId" = app_user_id()
                                             OR COALESCE(app_campaign_role(h."CampaignId") IN ('Owner','CoDm'), false))
                                   FROM public."Heroes" h WHERE h."Id" = hid), false)
            $fn$;
            """);

        // Whether the hero stands in a running fight. Players have no rights on the fight tables, hence SECURITY DEFINER;
        // the visibility test repeats the Heroes select policy, so it says nothing about a hidden hero.
        migrationBuilder.Sql("""
            CREATE FUNCTION app_hero_in_fight(hid bigint) RETURNS boolean LANGUAGE sql STABLE SECURITY DEFINER
            SET search_path = public, pg_temp AS $fn$
                SELECT EXISTS (
                    SELECT 1 FROM public."Heroes" h
                      JOIN public."Combatants" x ON x."HeroId" = h."Id"
                      JOIN public."Combats" c ON c."Id" = x."CombatId"
                     WHERE h."Id" = hid AND c."Status" = 'Active'
                       AND (app_is_system() OR h."UserId" = app_user_id()
                            OR (h."CampaignId" IS NOT NULL
                                AND (app_campaign_role(h."CampaignId") IS NOT NULL OR app_is_admin()))))
            $fn$;
            """);

        foreach (var fn in new[] { "app_hero_state_writable(bigint)", "app_hero_in_fight(bigint)" })
        {
            migrationBuilder.Sql($"REVOKE ALL ON FUNCTION {fn} FROM PUBLIC;");
            migrationBuilder.Sql($"GRANT EXECUTE ON FUNCTION {fn} TO dnd_app;");
        }

        // Read: whoever can read the hero.
        migrationBuilder.Sql($"""
            CREATE POLICY "HeroStates_select" ON "HeroStates" FOR SELECT USING (
                {Sys} OR EXISTS (SELECT 1 FROM "Heroes" h WHERE h."Id" = "HeroId"));
            """);
        migrationBuilder.Sql($"""
            CREATE POLICY "HeroStates_insert" ON "HeroStates" FOR INSERT
            WITH CHECK ({Sys} OR app_hero_state_writable("HeroId"));
            """);
        migrationBuilder.Sql($"""
            CREATE POLICY "HeroStates_update" ON "HeroStates" FOR UPDATE
            USING ({Sys} OR app_hero_state_writable("HeroId")) WITH CHECK ({Sys} OR app_hero_state_writable("HeroId"));
            """);
        migrationBuilder.Sql($"""
            CREATE POLICY "HeroStates_delete" ON "HeroStates" FOR DELETE
            USING ({Sys} OR app_hero_state_writable("HeroId"));
            """);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.Sql("""DROP TRIGGER IF EXISTS "HeroSnapshots_create_hero_state" ON "HeroSnapshots";""");
        migrationBuilder.Sql("DROP FUNCTION IF EXISTS app_hero_state_create();");

        migrationBuilder.DropTable(
            name: "HeroStates");

        migrationBuilder.Sql("DROP FUNCTION IF EXISTS app_hero_state_writable(bigint);");
        migrationBuilder.Sql("DROP FUNCTION IF EXISTS app_hero_in_fight(bigint);");
    }
}
