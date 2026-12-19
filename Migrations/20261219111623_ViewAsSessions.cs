using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace DndMcpAICsharpFun.Migrations;

/// <summary>
/// Records of look-only views (an admin viewing the app as another user). Only admins read them; only an admin inserts a
/// row for themself; only system mode updates one (the view-end code). The viewed user learns of a view only through
/// <c>app_view_notice()</c> (the start date of the latest finished, undismissed view, never who) and clears it with
/// <c>app_dismiss_view_notices()</c>. A view past <see cref="ViewLimit"/> without an end counts as finished.
/// </summary>
public partial class _20261219111623_ViewAsSessions : Migration
{
    /// <summary>The longest a view lasts; must equal <c>ViewAsLimits.Limit</c> in C#.</summary>
    private const string ViewLimit = "interval '30 minutes'";

    private const string Sys = "app_is_system() OR app_is_definer()";

    private const string Finished = $"(v.\"EndedAt\" IS NOT NULL OR v.\"StartedAt\" + {ViewLimit} <= now())";

    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "ViewAsSessions",
            columns: table => new
            {
                Id = table.Column<long>(type: "bigint", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                AdminUserId = table.Column<long>(type: "bigint", nullable: false),
                TargetUserId = table.Column<long>(type: "bigint", nullable: false),
                StartedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                EndedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                EndReason = table.Column<string>(type: "character varying(16)", maxLength: 16, nullable: true),
                NoticeDismissedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_ViewAsSessions", x => x.Id);
                table.ForeignKey(
                    name: "FK_ViewAsSessions_Users_AdminUserId",
                    column: x => x.AdminUserId,
                    principalTable: "Users",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_ViewAsSessions_Users_TargetUserId",
                    column: x => x.TargetUserId,
                    principalTable: "Users",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateIndex(
            name: "IX_ViewAsSessions_AdminUserId",
            table: "ViewAsSessions",
            column: "AdminUserId");

        migrationBuilder.CreateIndex(
            name: "IX_ViewAsSessions_StartedAt",
            table: "ViewAsSessions",
            column: "StartedAt");

        migrationBuilder.CreateIndex(
            name: "IX_ViewAsSessions_TargetUserId_StartedAt",
            table: "ViewAsSessions",
            columns: new[] { "TargetUserId", "StartedAt" });

        // The runtime login may read, insert and update rows (the policies decide which); it can never delete one.
        migrationBuilder.Sql("""REVOKE ALL ON TABLE "ViewAsSessions" FROM PUBLIC, dnd_app;""");
        migrationBuilder.Sql("""GRANT SELECT, INSERT, UPDATE ON TABLE "ViewAsSessions" TO dnd_app;""");
        migrationBuilder.Sql("""ALTER TABLE "ViewAsSessions" ENABLE ROW LEVEL SECURITY;""");
        migrationBuilder.Sql("""ALTER TABLE "ViewAsSessions" FORCE ROW LEVEL SECURITY;""");
        migrationBuilder.Sql($"""CREATE POLICY "ViewAsSessions_select" ON "ViewAsSessions" FOR SELECT USING ({Sys} OR app_is_admin());""");
        migrationBuilder.Sql($"""
            CREATE POLICY "ViewAsSessions_insert" ON "ViewAsSessions" FOR INSERT
            WITH CHECK ({Sys} OR (app_is_admin() AND "AdminUserId" = app_user_id()));
            """);
        migrationBuilder.Sql($"""CREATE POLICY "ViewAsSessions_update" ON "ViewAsSessions" FOR UPDATE USING ({Sys}) WITH CHECK ({Sys});""");

        migrationBuilder.Sql($$"""
            CREATE FUNCTION app_view_notice() RETURNS timestamp with time zone LANGUAGE sql STABLE SECURITY DEFINER
            SET search_path = public, pg_temp AS $fn$
                SELECT max(v."StartedAt") FROM public."ViewAsSessions" v
                 WHERE v."TargetUserId" = public.app_user_id() AND v."NoticeDismissedAt" IS NULL AND {{Finished}}
            $fn$;
            """);
        migrationBuilder.Sql($$"""
            CREATE FUNCTION app_dismiss_view_notices() RETURNS void LANGUAGE sql SECURITY DEFINER
            SET search_path = public, pg_temp AS $fn$
                UPDATE public."ViewAsSessions" v SET "NoticeDismissedAt" = now()
                 WHERE v."TargetUserId" = public.app_user_id() AND v."NoticeDismissedAt" IS NULL AND {{Finished}}
            $fn$;
            """);
        foreach (var fn in new[] { "app_view_notice()", "app_dismiss_view_notices()" })
        {
            migrationBuilder.Sql($"REVOKE ALL ON FUNCTION {fn} FROM PUBLIC;");
            migrationBuilder.Sql($"GRANT EXECUTE ON FUNCTION {fn} TO dnd_app;");
        }
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.Sql("DROP FUNCTION app_dismiss_view_notices();");
        migrationBuilder.Sql("DROP FUNCTION app_view_notice();");
        migrationBuilder.DropTable(
            name: "ViewAsSessions");
    }
}
