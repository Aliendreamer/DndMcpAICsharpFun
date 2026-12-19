using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DndMcpAICsharpFun.Migrations;

/// <summary>
/// Dismissing the view notice covers only what the user saw: <c>app_dismiss_view_notices(shown)</c> marks finished views
/// that started on or before the date the notice showed, so a view that finished later stays pending. Replaces the
/// no-argument function from <c>ViewAsSessions</c>, with the same grants.
/// </summary>
public partial class _20261219131656_ViewNoticeShownDate : Migration
{
    /// <summary>The longest a view lasts; must equal <c>ViewAsLimits.Limit</c> in C#.</summary>
    private const string ViewLimit = "interval '30 minutes'";

    private const string Finished = $"(v.\"EndedAt\" IS NOT NULL OR v.\"StartedAt\" + {ViewLimit} <= now())";

    private const string OldSignature = "app_dismiss_view_notices()";
    private const string NewSignature = "app_dismiss_view_notices(timestamp with time zone)";

    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.Sql($"DROP FUNCTION {OldSignature};");
        migrationBuilder.Sql($$"""
            CREATE FUNCTION app_dismiss_view_notices(shown timestamp with time zone) RETURNS void LANGUAGE sql SECURITY DEFINER
            SET search_path = public, pg_temp AS $fn$
                UPDATE public."ViewAsSessions" v SET "NoticeDismissedAt" = now()
                 WHERE v."TargetUserId" = public.app_user_id() AND v."NoticeDismissedAt" IS NULL AND {{Finished}}
                   AND v."StartedAt" <= shown
            $fn$;
            """);
        Grant(migrationBuilder, NewSignature);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.Sql($"DROP FUNCTION {NewSignature};");
        migrationBuilder.Sql($$"""
            CREATE FUNCTION app_dismiss_view_notices() RETURNS void LANGUAGE sql SECURITY DEFINER
            SET search_path = public, pg_temp AS $fn$
                UPDATE public."ViewAsSessions" v SET "NoticeDismissedAt" = now()
                 WHERE v."TargetUserId" = public.app_user_id() AND v."NoticeDismissedAt" IS NULL AND {{Finished}}
            $fn$;
            """);
        Grant(migrationBuilder, OldSignature);
    }

    private static void Grant(MigrationBuilder migrationBuilder, string fn)
    {
        migrationBuilder.Sql($"REVOKE ALL ON FUNCTION {fn} FROM PUBLIC;");
        migrationBuilder.Sql($"GRANT EXECUTE ON FUNCTION {fn} TO dnd_app;");
    }
}
