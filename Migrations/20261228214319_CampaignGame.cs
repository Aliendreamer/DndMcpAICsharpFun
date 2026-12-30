using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DndMcpAICsharpFun.Migrations;

/// <inheritdoc />
public partial class _20261228214319_CampaignGame : Migration
{
    private static readonly string[] DndOnly = ["Heroes", "Combats", "CampaignEncounters", "Bastions"];

    // The menu counts each game's invites apart. The columns of a function's answer can't be changed, so it is made again.
    private static void PendingInvites(MigrationBuilder migrationBuilder, bool withGame)
    {
        migrationBuilder.Sql("DROP FUNCTION app_pending_invites();");
        migrationBuilder.Sql($"""
            CREATE FUNCTION app_pending_invites() RETURNS TABLE (
                campaign_id bigint, campaign_name text, owner_username text, role text, is_public boolean,
                invited_at timestamptz{(withGame ? ", game text" : "")})
            LANGUAGE sql STABLE SECURITY DEFINER SET search_path = public, pg_temp AS $fn$
                SELECT c."Id", c."Name"::text, o."Username"::text, m."Role"::text, c."IsPublic",
                       m."InvitedAt"{(withGame ? ", c.\"Game\"::text" : "")}
                  FROM public."CampaignMembers" m
                  JOIN public."Campaigns" c ON c."Id" = m."CampaignId"
                  JOIN public."Users" o ON o."Id" = c."UserId"
                 WHERE m."UserId" = public.app_user_id() AND m."Status" = 'Invited' AND c."ArchivedAt" IS NULL
                 ORDER BY m."InvitedAt" DESC, c."Id"
            $fn$;
            """);
        migrationBuilder.Sql("REVOKE ALL ON FUNCTION app_pending_invites() FROM PUBLIC;");
        migrationBuilder.Sql("GRANT EXECUTE ON FUNCTION app_pending_invites() TO dnd_app;");
    }

    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AlterColumn<int>(
            name: "Edition",
            table: "Campaigns",
            type: "integer",
            nullable: true,
            oldClrType: typeof(int),
            oldType: "integer");

        migrationBuilder.AddColumn<string[]>(
            name: "CosmereBookSlugs",
            table: "Campaigns",
            type: "text[]",
            nullable: false,
            defaultValueSql: "'{}'");

        migrationBuilder.AddColumn<int>(
            name: "Era",
            table: "Campaigns",
            type: "integer",
            nullable: true);

        migrationBuilder.AddColumn<string>(
            name: "Game",
            table: "Campaigns",
            type: "character varying(16)",
            maxLength: 16,
            nullable: false,
            defaultValue: "Dnd");

        migrationBuilder.AddColumn<string>(
            name: "World",
            table: "Campaigns",
            type: "character varying(16)",
            maxLength: 16,
            nullable: true);

        migrationBuilder.AddCheckConstraint(
            name: "CK_Campaigns_Game",
            table: "Campaigns",
            sql: "(\"Game\" = 'Dnd' AND \"Edition\" IS NOT NULL AND \"World\" IS NULL AND \"Era\" IS NULL AND cardinality(\"CosmereBookSlugs\") = 0)\nOR (\"Game\" = 'Cosmere' AND \"Edition\" IS NULL AND \"World\" IS NOT NULL AND \"World\" <> 'Several'\n    AND NOT \"UsesBastions\" AND NOT \"UsesEncumbrance\")");

        // A campaign never becomes one of another game: its heroes, fights and texts would be of the old one.
        migrationBuilder.Sql("""
            CREATE FUNCTION app_campaign_game_stays() RETURNS trigger LANGUAGE plpgsql SET search_path = public, pg_temp AS $fn$
            BEGIN
                RAISE EXCEPTION 'A campaign keeps its game' USING ERRCODE = '42501', CONSTRAINT = 'Campaign_game';
            END
            $fn$;
            """);
        migrationBuilder.Sql("REVOKE ALL ON FUNCTION app_campaign_game_stays() FROM PUBLIC;");
        migrationBuilder.Sql("""
            CREATE TRIGGER "Campaigns_game_stays" BEFORE UPDATE ON "Campaigns" FOR EACH ROW
            WHEN (OLD."Game" IS DISTINCT FROM NEW."Game") EXECUTE FUNCTION app_campaign_game_stays();
            """);

        // What follows D&D's rules stays out of every other game's campaign, whoever writes it. SECURITY DEFINER, so a
        // campaign the writer can't read is judged too.
        migrationBuilder.Sql("""
            CREATE FUNCTION app_dnd_campaign_only() RETURNS trigger LANGUAGE plpgsql SECURITY DEFINER
            SET search_path = public, pg_temp AS $fn$
            BEGIN
                IF EXISTS (SELECT 1 FROM public."Campaigns" c WHERE c."Id" = NEW."CampaignId" AND c."Game" <> 'Dnd') THEN
                    RAISE EXCEPTION 'This belongs to a D&D campaign' USING ERRCODE = '42501', CONSTRAINT = 'Campaign_game';
                END IF;
                RETURN NEW;
            END
            $fn$;
            """);
        migrationBuilder.Sql("REVOKE ALL ON FUNCTION app_dnd_campaign_only() FROM PUBLIC;");
        foreach (var table in DndOnly)
        {
            migrationBuilder.Sql($"""
                CREATE TRIGGER "{table}_dnd_only" BEFORE INSERT OR UPDATE OF "CampaignId" ON "{table}"
                FOR EACH ROW EXECUTE FUNCTION app_dnd_campaign_only();
                """);
        }

        PendingInvites(migrationBuilder, withGame: true);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        PendingInvites(migrationBuilder, withGame: false);
        foreach (var table in DndOnly)
            migrationBuilder.Sql($"""DROP TRIGGER "{table}_dnd_only" ON "{table}";""");
        migrationBuilder.Sql("DROP FUNCTION app_dnd_campaign_only();");
        migrationBuilder.Sql("""DROP TRIGGER "Campaigns_game_stays" ON "Campaigns";""");
        migrationBuilder.Sql("DROP FUNCTION app_campaign_game_stays();");
        // The columns below are D&D's again, and a campaign of another game can't be one.
        migrationBuilder.Sql("""DELETE FROM "Campaigns" WHERE "Game" <> 'Dnd';""");

        migrationBuilder.DropCheckConstraint(
            name: "CK_Campaigns_Game",
            table: "Campaigns");

        migrationBuilder.DropColumn(
            name: "CosmereBookSlugs",
            table: "Campaigns");

        migrationBuilder.DropColumn(
            name: "Era",
            table: "Campaigns");

        migrationBuilder.DropColumn(
            name: "Game",
            table: "Campaigns");

        migrationBuilder.DropColumn(
            name: "World",
            table: "Campaigns");

        migrationBuilder.AlterColumn<int>(
            name: "Edition",
            table: "Campaigns",
            type: "integer",
            nullable: false,
            defaultValue: 0,
            oldClrType: typeof(int),
            oldType: "integer",
            oldNullable: true);
    }
}
