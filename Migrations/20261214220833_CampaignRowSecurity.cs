using System.Text;

using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DndMcpAICsharpFun.Migrations;

/// <summary>
/// Row-level security for campaign and user-private tables. Every policy is <c>app_is_system() OR app_is_definer() OR (...)</c>:
/// system mode is the only deliberate bypass, and <c>app_is_definer()</c> (current role is the Campaigns table owner, reached through a definer function) lets the SECURITY DEFINER helpers (which run as
/// the table owner, who FORCE ROW LEVEL SECURITY still binds) read the tables they look roles up in.
/// A data-changing migration written after this one must set <c>app.mode = 'system'</c> first.
/// </summary>
public partial class _20261214220833_CampaignRowSecurity : Migration
{
    private const string Sys = "app_is_system() OR app_is_definer()";
    private const string Me = "app_user_id()";

    private static readonly string[] Functions =
    [
        "app_user_id()", "app_is_system()", "app_is_admin()", "app_is_definer()",
        "app_campaign_role(bigint)", "app_campaign_archived(bigint)", "app_campaign_owner(bigint)",
        "app_hero_writable(bigint, bigint)", "app_can_write_hero(bigint)",
        "app_bastion_writable(bigint, bigint)", "app_bastion_assignable(bigint, bigint)", "app_can_write_bastion(bigint)",
        "app_can_write_combat(bigint)", "app_build_follower_count(integer)",
    ];

    private static readonly string[] Tables =
    [
        "Campaigns", "CampaignMembers", "Heroes", "HeroSnapshots", "Bastions", "BastionHeroes", "BastionTurns",
        "Notes", "CampaignLogEntries", "Combats", "Combatants", "ChatTurns", "ChatNotes", "McpApiKeys",
        "BookReadingPositions",
    ];

    private static string Role(string cid) => $"app_campaign_role({cid})";
    private static string InRoles(string cid, string roles) => $"app_campaign_role({cid}) IN ({roles})";
    private static string Dm(string cid) => InRoles(cid, "'Owner','CoDm'");
    private static string Live(string cid) => $"NOT app_campaign_archived({cid})";

    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        foreach (var sql in HelperFunctions())
            migrationBuilder.Sql(sql);

        // Defence in depth against temp-table shadowing (the helpers already qualify every table). Skipped quietly when
        // the migrating login does not own the database.
        migrationBuilder.Sql("""
            DO $$
            BEGIN
                EXECUTE format('REVOKE TEMPORARY ON DATABASE %I FROM PUBLIC, dnd_app', current_database());
            EXCEPTION WHEN insufficient_privilege THEN
                RAISE NOTICE 'Could not revoke TEMPORARY on the database; the helpers stay safe through schema-qualified names';
            END
            $$;
            """);

        foreach (var table in Tables)
        {
            migrationBuilder.Sql($"ALTER TABLE \"{table}\" ENABLE ROW LEVEL SECURITY;");
            migrationBuilder.Sql($"ALTER TABLE \"{table}\" FORCE ROW LEVEL SECURITY;");
        }

        // Campaigns: the owner sees the row its own INSERT ... RETURNING creates, before the Owner member row exists.
        Policies(migrationBuilder, "Campaigns",
            select: $"{Sys} OR \"UserId\" = {Me} OR {Role("\"Id\"")} IS NOT NULL OR app_is_admin()",
            insert: $"{Sys} OR \"UserId\" = {Me}",
            update: $"{Sys} OR (\"UserId\" = {Me} AND \"ArchivedAt\" IS NULL)",
            // Archiving (and unarchiving) is system mode only: the row an owner leaves behind must still be live.
            updateCheck: $"{Sys} OR (\"UserId\" = {Me} AND \"ArchivedAt\" IS NULL)",
            delete: $"{Sys} OR (\"UserId\" = {Me} AND \"ArchivedAt\" IS NULL)");

        var cm = "\"CampaignId\"";
        Policies(migrationBuilder, "CampaignMembers",
            select: $"{Sys} OR \"UserId\" = {Me} OR {Dm(cm)} OR app_is_admin()",
            insert: $"{Sys} OR ({Role(cm)} = 'Owner' AND {Live(cm)}) " +
                    $"OR (\"Role\" = 'Owner' AND \"UserId\" = {Me} AND app_campaign_owner({cm}) = {Me})",
            update: $"{Sys} OR ({Role(cm)} = 'Owner' AND {Live(cm)})",
            updateCheck: $"{Sys} OR ({Role(cm)} = 'Owner' AND {Live(cm)})",
            delete: $"{Sys} OR ({Role(cm)} = 'Owner' AND {Live(cm)} AND \"Role\" <> 'Owner') " +
                    $"OR (\"UserId\" = {Me} AND \"Role\" <> 'Owner')");

        var hero = "app_hero_writable(\"UserId\", \"CampaignId\")";
        Policies(migrationBuilder, "Heroes",
            select: $"{Sys} OR \"UserId\" = {Me} OR (\"CampaignId\" IS NOT NULL AND ({Role("\"CampaignId\"")} IS NOT NULL OR app_is_admin()))",
            insert: $"{Sys} OR {hero}",
            update: $"{Sys} OR {hero}",
            updateCheck: $"{Sys} OR {hero}",
            delete: $"{Sys} OR {hero}");

        var snapshotWrite = $"{Sys} OR app_can_write_hero(\"HeroId\")";
        Policies(migrationBuilder, "HeroSnapshots",
            select: $"{Sys} OR EXISTS (SELECT 1 FROM \"Heroes\" h WHERE h.\"Id\" = \"HeroId\")",
            insert: snapshotWrite, update: snapshotWrite, updateCheck: snapshotWrite, delete: snapshotWrite);

        Policies(migrationBuilder, "Bastions",
            select: $"{Sys} OR \"UserId\" = {Me} OR (\"CampaignId\" IS NOT NULL AND ({Role("\"CampaignId\"")} IS NOT NULL OR app_is_admin()))",
            insert: $"{Sys} OR (\"UserId\" = {Me} AND (\"CampaignId\" IS NULL OR " +
                    $"({Live("\"CampaignId\"")} AND {InRoles("\"CampaignId\"", "'Owner','CoDm','Player'")})))",
            update: $"{Sys} OR app_bastion_writable(\"UserId\", \"CampaignId\")",
            updateCheck: $"{Sys} OR app_bastion_assignable(\"UserId\", \"CampaignId\")",
            delete: $"{Sys} OR (\"UserId\" = {Me} AND (\"CampaignId\" IS NULL OR {Live("\"CampaignId\"")}))");

        var bastionWrite = $"{Sys} OR app_can_write_bastion(\"BastionId\")";
        foreach (var child in new[] { "BastionHeroes", "BastionTurns" })
            Policies(migrationBuilder, child,
                select: $"{Sys} OR EXISTS (SELECT 1 FROM \"Bastions\" b WHERE b.\"Id\" = \"BastionId\")",
                insert: bastionWrite, update: bastionWrite, updateCheck: bastionWrite, delete: bastionWrite);

        // Notes: an author reads their own; DMs notes go to Owner/Co-DM; Everyone notes to every role (public watchers too).
        var noteWrite = $"{Sys} OR (\"UserId\" = {Me} AND {InRoles(cm, "'Owner','CoDm','Player'")} AND {Live(cm)})";
        Policies(migrationBuilder, "Notes",
            select: $"{Sys} OR (app_is_admin() AND \"Visibility\" <> 'Private') OR (\"UserId\" = {Me} AND {Role(cm)} IS NOT NULL) " +
                    $"OR (\"Visibility\" = 'Dms' AND {Dm(cm)}) OR (\"Visibility\" = 'Everyone' AND {Role(cm)} IS NOT NULL)",
            insert: noteWrite, update: noteWrite, updateCheck: noteWrite, delete: noteWrite);

        var logWrite = $"{Sys} OR ({Live(cm)} AND {Dm(cm)})";
        Policies(migrationBuilder, "CampaignLogEntries",
            select: $"{Sys} OR app_is_admin() OR {Dm(cm)} OR ({Role(cm)} IS NOT NULL AND NOT \"Hidden\")",
            insert: $"{Sys} OR ({Live(cm)} AND \"UserId\" = {Me} AND ({Dm(cm)} OR ({Role(cm)} = 'Player' " +
                    "AND \"Kind\" = 'Roll' AND NOT \"Hidden\")))",
            update: logWrite, updateCheck: logWrite, delete: logWrite);

        var combatWrite = $"{Sys} OR ({Dm(cm)} AND {Live(cm)})";
        Policies(migrationBuilder, "Combats",
            select: $"{Sys} OR app_is_admin() OR {Dm(cm)}",
            insert: combatWrite, update: combatWrite, updateCheck: combatWrite, delete: combatWrite);

        var combatantWrite = $"{Sys} OR app_can_write_combat(\"CombatId\")";
        Policies(migrationBuilder, "Combatants",
            select: $"{Sys} OR EXISTS (SELECT 1 FROM \"Combats\" c WHERE c.\"Id\" = \"CombatId\")",
            insert: combatantWrite, update: combatantWrite, updateCheck: combatantWrite, delete: combatantWrite);

        foreach (var table in new[] { "ChatTurns", "ChatNotes", "McpApiKeys", "BookReadingPositions" })
        {
            var mine = $"{Sys} OR \"UserId\" = {Me}";
            migrationBuilder.Sql(
                $"CREATE POLICY \"{table}_owner\" ON \"{table}\" FOR ALL USING ({mine}) WITH CHECK ({mine});");
        }
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.Sql("""
            DO $$
            BEGIN
                EXECUTE format('GRANT TEMPORARY ON DATABASE %I TO PUBLIC', current_database());
            EXCEPTION WHEN insufficient_privilege THEN
                RAISE NOTICE 'Could not restore TEMPORARY on the database';
            END
            $$;
            """);

        foreach (var table in Tables)
        {
            migrationBuilder.Sql($"ALTER TABLE \"{table}\" NO FORCE ROW LEVEL SECURITY;");
            migrationBuilder.Sql($"ALTER TABLE \"{table}\" DISABLE ROW LEVEL SECURITY;");
        }

        // CASCADE drops every policy that calls a helper.
        foreach (var function in Functions)
            migrationBuilder.Sql($"DROP FUNCTION IF EXISTS {function} CASCADE;");
    }

    private static void Policies(
        MigrationBuilder mb, string table, string select, string insert, string update, string updateCheck, string delete)
    {
        mb.Sql($"CREATE POLICY \"{table}_select\" ON \"{table}\" FOR SELECT USING ({select});");
        mb.Sql($"CREATE POLICY \"{table}_insert\" ON \"{table}\" FOR INSERT WITH CHECK ({insert});");
        mb.Sql($"CREATE POLICY \"{table}_update\" ON \"{table}\" FOR UPDATE USING ({update}) WITH CHECK ({updateCheck});");
        mb.Sql($"CREATE POLICY \"{table}_delete\" ON \"{table}\" FOR DELETE USING ({delete});");
    }

    private static IEnumerable<string> HelperFunctions()
    {
        // (signature, return type, body, security definer?)
        (string Sig, string Returns, string Body, bool Definer)[] defs =
        [
            ("app_user_id()", "bigint", "SELECT NULLIF(current_setting('app.user_id', true), '')::bigint", true),
            ("app_is_system()", "boolean", "SELECT COALESCE(current_setting('app.mode', true) = 'system', false)", true),
            ("app_is_admin()", "boolean", "SELECT COALESCE(current_setting('app.is_admin', true) = 'true', false)", true),
            // Invoker rights on purpose: inside a SECURITY DEFINER helper current_user is the owner, not the session login.
            // True only inside a SECURITY DEFINER function owned by the table owner: the current role IS the owner of
            // public."Campaigns" while the session login is someone else. A SET ROLE to any other role grants nothing.
            ("app_is_definer()", "boolean", """
                SELECT current_user <> session_user
                   AND (SELECT c.relowner FROM pg_catalog.pg_class c WHERE c.oid = 'public."Campaigns"'::pg_catalog.regclass)
                     = (SELECT r.oid FROM pg_catalog.pg_roles r WHERE r.rolname = current_user)
                """, false),
            ("app_campaign_role(cid bigint)", "text", """
                SELECT COALESCE(
                    (SELECT m."Role" FROM public."CampaignMembers" m
                      WHERE m."CampaignId" = cid AND m."UserId" = app_user_id() AND m."Status" = 'Accepted'),
                    (SELECT 'Viewer' FROM public."Campaigns" c
                      WHERE c."Id" = cid AND c."IsPublic" AND app_user_id() IS NOT NULL))
                """, true),
            ("app_campaign_archived(cid bigint)", "boolean",
                "SELECT COALESCE((SELECT c.\"ArchivedAt\" IS NOT NULL FROM public.\"Campaigns\" c WHERE c.\"Id\" = cid), false)", true),
            ("app_campaign_owner(cid bigint)", "bigint", "SELECT c.\"UserId\" FROM public.\"Campaigns\" c WHERE c.\"Id\" = cid", true),
            // A hero is writable by its owner (as Owner/Co-DM/Player) or, for the Owner's heroes, by a Co-DM; practice heroes by their owner.
            ("app_hero_writable(hero_user bigint, cid bigint)", "boolean", """
                SELECT COALESCE(CASE WHEN cid IS NULL THEN hero_user = app_user_id()
                    ELSE NOT app_campaign_archived(cid) AND (
                        (hero_user = app_user_id() AND app_campaign_role(cid) IN ('Owner','CoDm','Player'))
                        OR (app_campaign_role(cid) = 'CoDm' AND hero_user = app_campaign_owner(cid))) END, false)
                """, true),
            ("app_can_write_hero(hid bigint)", "boolean",
                "SELECT COALESCE((SELECT app_hero_writable(h.\"UserId\", h.\"CampaignId\") FROM public.\"Heroes\" h WHERE h.\"Id\" = hid), false)", true),
            // A Bastion row is updatable by its owner, or by Owner/Co-DM while the campaign is live (turns).
            ("app_bastion_writable(b_user bigint, cid bigint)", "boolean", """
                SELECT COALESCE(CASE WHEN cid IS NULL THEN b_user = app_user_id()
                    ELSE NOT app_campaign_archived(cid)
                        AND (b_user = app_user_id() OR app_campaign_role(cid) IN ('Owner','CoDm')) END, false)
                """, true),
            // The row an UPDATE leaves behind: unassigned, or in a live campaign the caller may put a Bastion in.
            ("app_bastion_assignable(b_user bigint, cid bigint)", "boolean", """
                SELECT COALESCE(CASE WHEN cid IS NULL THEN b_user = app_user_id()
                    ELSE NOT app_campaign_archived(cid) AND (
                        app_campaign_role(cid) IN ('Owner','CoDm')
                        OR (b_user = app_user_id() AND app_campaign_role(cid) = 'Player')) END, false)
                """, true),
            ("app_can_write_bastion(bid bigint)", "boolean",
                "SELECT COALESCE((SELECT app_bastion_writable(b.\"UserId\", b.\"CampaignId\") FROM public.\"Bastions\" b WHERE b.\"Id\" = bid), false)", true),
            // The admin build editor counts every hero that follows a build; a count only, never a row.
            // Anyone but an admin or system mode gets an error (not a silent 0, which would read as "no followers").
            ("app_build_follower_count(build_id integer)", "integer", """
                BEGIN
                    IF NOT (app_is_admin() OR app_is_system()) THEN
                        RAISE EXCEPTION 'app_build_follower_count is for admins' USING ERRCODE = '42501';
                    END IF;
                    RETURN (SELECT count(*)::integer FROM public."Heroes" h WHERE h."BuildId" = build_id);
                END
                """, true),
            ("app_can_write_combat(cbid bigint)", "boolean", """
                SELECT COALESCE((SELECT app_campaign_role(c."CampaignId") IN ('Owner','CoDm') AND NOT app_campaign_archived(c."CampaignId")
                    FROM public."Combats" c WHERE c."Id" = cbid), false)
                """, true),
        ];

        foreach (var (sig, returns, body, definer) in defs)
        {
            var sb = new StringBuilder();
            var language = body.StartsWith("BEGIN", StringComparison.Ordinal) ? "plpgsql" : "sql";
            sb.Append($"CREATE FUNCTION {sig} RETURNS {returns} LANGUAGE {language} STABLE ");
            if (definer) sb.Append("SECURITY DEFINER ");
            // pg_temp last (and every table schema-qualified): a session cannot shadow a table with a temp one.
            sb.Append($"SET search_path = public, pg_temp AS $fn${body}$fn$;");
            yield return sb.ToString();

            var argTypes = ArgTypes(sig);
            yield return $"REVOKE ALL ON FUNCTION {Name(sig)}({argTypes}) FROM PUBLIC;";
            yield return $"GRANT EXECUTE ON FUNCTION {Name(sig)}({argTypes}) TO dnd_app;";
        }
    }

    private static string Name(string sig) => sig[..sig.IndexOf('(')];

    private static string ArgTypes(string sig)
    {
        var inner = sig[(sig.IndexOf('(') + 1)..sig.LastIndexOf(')')];
        return string.Join(", ", inner.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .Select(p => p.Split(' ')[^1]));
    }
}