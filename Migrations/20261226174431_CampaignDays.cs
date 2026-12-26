using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace DndMcpAICsharpFun.Migrations;

/// <summary>
/// The campaign's day, the days of a session, the day of a Bastion's last turn, a hero's boons, the books' Bastion
/// bonuses, and <c>app_campaign_move_day</c>, the only way the day moves.
/// </summary>
public partial class _20261226174431_CampaignDays : Migration
{
    private const string MoveDay = "app_campaign_move_day(bigint, integer, integer)";

    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        // Never queue behind a running query for long: every later query of the table would wait behind this one.
        migrationBuilder.Sql("SET LOCAL lock_timeout = '3s';");

        migrationBuilder.AddColumn<string>(
            name: "Boons",
            table: "HeroStates",
            type: "jsonb",
            nullable: false,
            defaultValueSql: "'[]'::jsonb");

        migrationBuilder.AddColumn<int>(
            name: "FirstDay",
            table: "CampaignSessions",
            type: "integer",
            nullable: true);

        migrationBuilder.AddColumn<int>(
            name: "LastDay",
            table: "CampaignSessions",
            type: "integer",
            nullable: true);

        migrationBuilder.AddColumn<int>(
            name: "Day",
            table: "Campaigns",
            type: "integer",
            nullable: false,
            defaultValue: 1);

        migrationBuilder.AddColumn<int>(
            name: "LastTurnDay",
            table: "Bastions",
            type: "integer",
            nullable: false,
            defaultValue: 1);

        migrationBuilder.CreateTable(
            name: "BastionBonuses",
            columns: table => new
            {
                Id = table.Column<long>(type: "bigint", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                SourceBook = table.Column<string>(type: "text", nullable: false),
                Key = table.Column<string>(type: "text", nullable: false),
                Facility = table.Column<string>(type: "text", nullable: false),
                Name = table.Column<string>(type: "text", nullable: false),
                When = table.Column<string>(type: "text", nullable: false),
                Option = table.Column<string>(type: "text", nullable: true),
                Days = table.Column<int>(type: "integer", nullable: true),
                Uses = table.Column<int>(type: "integer", nullable: true),
                EffectJson = table.Column<string>(type: "text", nullable: false),
                Text = table.Column<string>(type: "text", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_BastionBonuses", x => x.Id);
            });

        migrationBuilder.AddCheckConstraint(
            name: "CK_Campaigns_Day",
            table: "Campaigns",
            sql: "\"Day\" >= 1");

        migrationBuilder.CreateIndex(
            name: "IX_BastionBonuses_SourceBook_Key",
            table: "BastionBonuses",
            columns: new[] { "SourceBook", "Key" },
            unique: true);

        // Checks the caller, an archived campaign and the day the page showed, so two presses never count twice. The
        // log entry is written here, so a move and its entry are one.
        migrationBuilder.Sql("""
            CREATE FUNCTION app_campaign_move_day(cid bigint, seen integer, days integer) RETURNS text
            LANGUAGE plpgsql SECURITY DEFINER SET search_path = public, pg_temp AS $fn$
            DECLARE
                today integer;
                moved bigint;
            BEGIN
                IF public.app_user_id() IS NULL OR seen IS NULL OR days IS NULL
                   OR NOT COALESCE(public.app_campaign_role(cid), '') IN ('Owner','CoDm')
                   OR public.app_campaign_archived(cid) THEN
                    RETURN 'NotAllowed';
                END IF;
                SELECT c."Day" INTO today FROM public."Campaigns" c WHERE c."Id" = cid FOR NO KEY UPDATE;
                IF NOT FOUND THEN RETURN 'NotAllowed'; END IF;
                -- Again: the role may have gone while this waited for the row.
                IF NOT COALESCE(public.app_campaign_role(cid), '') IN ('Owner','CoDm')
                   OR public.app_campaign_archived(cid) THEN
                    RETURN 'NotAllowed';
                END IF;
                IF today <> seen THEN RETURN 'Stale'; END IF;
                IF days = 0 THEN RETURN 'Unchanged'; END IF;
                moved := today::bigint + days;
                IF moved < 1 OR moved > 1000000 THEN RETURN 'OutOfRange'; END IF;
                UPDATE public."Campaigns" SET "Day" = moved WHERE "Id" = cid;
                INSERT INTO public."CampaignLogEntries"
                       ("CampaignId", "UserId", "Kind", "Label", "Hidden", "CreatedAt", "PayloadJson")
                VALUES (cid, public.app_user_id(), 'Day', NULL, false, clock_timestamp(),
                        json_build_object('From', today, 'To', moved)::text);
                RETURN 'Moved';
            END
            $fn$;
            """);
        migrationBuilder.Sql($"REVOKE ALL ON FUNCTION {MoveDay} FROM PUBLIC;");
        migrationBuilder.Sql($"GRANT EXECUTE ON FUNCTION {MoveDay} TO dnd_app;");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.Sql($"DROP FUNCTION {MoveDay};");
        // The older app does not know this kind. System mode: the log is under forced row-level security.
        migrationBuilder.Sql("SELECT set_config('app.mode', 'system', true);");
        migrationBuilder.Sql("""DELETE FROM "CampaignLogEntries" WHERE "Kind" = 'Day';""");
        migrationBuilder.Sql("SELECT set_config('app.mode', '', true);");

        migrationBuilder.DropTable(
            name: "BastionBonuses");

        migrationBuilder.DropCheckConstraint(
            name: "CK_Campaigns_Day",
            table: "Campaigns");

        migrationBuilder.DropColumn(
            name: "Boons",
            table: "HeroStates");

        migrationBuilder.DropColumn(
            name: "FirstDay",
            table: "CampaignSessions");

        migrationBuilder.DropColumn(
            name: "LastDay",
            table: "CampaignSessions");

        migrationBuilder.DropColumn(
            name: "Day",
            table: "Campaigns");

        migrationBuilder.DropColumn(
            name: "LastTurnDay",
            table: "Bastions");
    }
}