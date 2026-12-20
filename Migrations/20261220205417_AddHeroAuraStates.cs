using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DndMcpAICsharpFun.Migrations;

/// <summary>Each hero's aura state on the Game table, with row-level security (see <c>app_aura_writable</c>).</summary>
public partial class _20261220205417_AddHeroAuraStates : Migration
{
    private const string Sys = "app_is_system() OR app_is_definer()";

    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "HeroAuraStates",
            columns: table => new
            {
                HeroId = table.Column<long>(type: "bigint", nullable: false),
                CampaignId = table.Column<long>(type: "bigint", nullable: false),
                InAura = table.Column<bool>(type: "boolean", nullable: false),
                AuraOn = table.Column<bool>(type: "boolean", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_HeroAuraStates", x => x.HeroId);
                table.ForeignKey(
                    name: "FK_HeroAuraStates_Campaigns_CampaignId",
                    column: x => x.CampaignId,
                    principalTable: "Campaigns",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_HeroAuraStates_Heroes_HeroId",
                    column: x => x.HeroId,
                    principalTable: "Heroes",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateIndex(
            name: "IX_HeroAuraStates_CampaignId",
            table: "HeroAuraStates",
            column: "CampaignId");

        // Row-level security, in the style of CampaignRowSecurity: system mode (and the SECURITY DEFINER helpers) bypass;
        // everyone else reads what their campaign role lets them and writes through app_aura_writable.
        migrationBuilder.Sql("""REVOKE ALL ON TABLE "HeroAuraStates" FROM PUBLIC, dnd_app;""");
        migrationBuilder.Sql("""GRANT SELECT, INSERT, UPDATE, DELETE ON TABLE "HeroAuraStates" TO dnd_app;""");
        migrationBuilder.Sql("""ALTER TABLE "HeroAuraStates" ENABLE ROW LEVEL SECURITY;""");
        migrationBuilder.Sql("""ALTER TABLE "HeroAuraStates" FORCE ROW LEVEL SECURITY;""");

        // The hero's current campaign (null for a practice hero, a missing hero, or when the caller neither owns the hero nor
        // has a role in its campaign: it must not leak a campaign id), so a row left behind by a hero that
        // moved can still be read, replaced or removed by someone who may change the hero where it is now.
        migrationBuilder.Sql("""
            CREATE FUNCTION app_aura_hero_campaign(hid bigint) RETURNS bigint LANGUAGE sql STABLE SECURITY DEFINER
            SET search_path = public, pg_temp AS $fn$
                SELECT h."CampaignId" FROM public."Heroes" h
                 WHERE h."Id" = hid AND (h."UserId" = app_user_id() OR app_campaign_role(h."CampaignId") IS NOT NULL)
            $fn$;
            """);

        // Owner and Co-DM change any hero of a live campaign; a Player only a hero they own. The hero must be in the campaign.
        migrationBuilder.Sql("""
            CREATE FUNCTION app_aura_writable(hid bigint, cid bigint) RETURNS boolean LANGUAGE sql STABLE SECURITY DEFINER
            SET search_path = public, pg_temp AS $fn$
                SELECT COALESCE(
                    cid IS NOT NULL
                    AND NOT app_campaign_archived(cid)
                    AND EXISTS (SELECT 1 FROM public."Heroes" h WHERE h."Id" = hid AND h."CampaignId" = cid)
                    AND (app_campaign_role(cid) IN ('Owner','CoDm')
                        OR (app_campaign_role(cid) = 'Player'
                            AND EXISTS (SELECT 1 FROM public."Heroes" h
                                         WHERE h."Id" = hid AND h."CampaignId" = cid AND h."UserId" = app_user_id()))),
                    false)
            $fn$;
            """);

        foreach (var fn in new[] { "app_aura_hero_campaign(bigint)", "app_aura_writable(bigint, bigint)" })
        {
            migrationBuilder.Sql($"REVOKE ALL ON FUNCTION {fn} FROM PUBLIC;");
            migrationBuilder.Sql($"GRANT EXECUTE ON FUNCTION {fn} TO dnd_app;");
        }

        // A hero that changes campaign starts afresh there: its old row is removed whichever path moved it (the checked
        // SECURITY DEFINER functions or a plain update), so moving back never brings an old state back. SECURITY DEFINER so
        // the delete passes row-level security for whoever moved the hero.
        migrationBuilder.Sql("""
            CREATE FUNCTION app_aura_clear_on_move() RETURNS trigger LANGUAGE plpgsql SECURITY DEFINER
            SET search_path = public, pg_temp AS $fn$
            BEGIN
                IF OLD."CampaignId" IS DISTINCT FROM NEW."CampaignId" THEN
                    DELETE FROM public."HeroAuraStates" WHERE "HeroId" = NEW."Id";
                END IF;
                RETURN NULL;
            END
            $fn$;
            """);
        migrationBuilder.Sql("REVOKE ALL ON FUNCTION app_aura_clear_on_move() FROM PUBLIC;");
        migrationBuilder.Sql("""
            CREATE TRIGGER "Heroes_clear_aura_on_move" AFTER UPDATE OF "CampaignId" ON "Heroes"
            FOR EACH ROW EXECUTE FUNCTION app_aura_clear_on_move();
            """);

        const string manage = """
            app_aura_writable("HeroId", "CampaignId") OR app_aura_writable("HeroId", app_aura_hero_campaign("HeroId"))
            """;
        migrationBuilder.Sql($"""
            CREATE POLICY "HeroAuraStates_select" ON "HeroAuraStates" FOR SELECT USING (
                {Sys} OR app_campaign_role("CampaignId") IS NOT NULL
                OR app_aura_writable("HeroId", app_aura_hero_campaign("HeroId")));
            """);
        migrationBuilder.Sql($"""
            CREATE POLICY "HeroAuraStates_insert" ON "HeroAuraStates" FOR INSERT
            WITH CHECK ({Sys} OR app_aura_writable("HeroId", "CampaignId"));
            """);
        migrationBuilder.Sql($"""
            CREATE POLICY "HeroAuraStates_update" ON "HeroAuraStates" FOR UPDATE
            USING ({Sys} OR {manage}) WITH CHECK ({Sys} OR app_aura_writable("HeroId", "CampaignId"));
            """);
        migrationBuilder.Sql($"""
            CREATE POLICY "HeroAuraStates_delete" ON "HeroAuraStates" FOR DELETE USING ({Sys} OR {manage});
            """);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.Sql("""DROP TRIGGER IF EXISTS "Heroes_clear_aura_on_move" ON "Heroes";""");
        migrationBuilder.Sql("DROP FUNCTION IF EXISTS app_aura_clear_on_move();");

        migrationBuilder.DropTable(
            name: "HeroAuraStates");

        migrationBuilder.Sql("DROP FUNCTION IF EXISTS app_aura_writable(bigint, bigint);");
        migrationBuilder.Sql("DROP FUNCTION IF EXISTS app_aura_hero_campaign(bigint);");
    }
}
