using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DndMcpAICsharpFun.Migrations;

/// <summary>
/// Membership changes run in SECURITY DEFINER functions that check the caller themselves: invite, respond to an invite,
/// leave or remove, change a role, and the invitee's own pending-invite list. The runtime role can no longer insert,
/// update or delete other <c>CampaignMembers</c> rows directly (only the creator's own Owner row on campaign create),
/// so nobody promotes themselves and no removal skips the return of the member's heroes and Bastions.
/// <c>app_release_member_core</c> is internal (no grant to the runtime role).
/// </summary>
public partial class _20261215011616_MemberFunctions : Migration
{
    private const string Sys = "app_is_system() OR app_is_definer()";

    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        // The member's heroes go back to practice (out of fights, links from other members' Bastions removed); their own
        // Bastions are unassigned after dropping links to heroes that are not theirs. Live campaigns only.
        migrationBuilder.Sql("""
            CREATE FUNCTION app_release_member_core(cid bigint, uid bigint) RETURNS void LANGUAGE plpgsql SECURITY DEFINER
            SET search_path = public, pg_temp AS $fn$
            DECLARE
                member_hero bigint;
            BEGIN
                FOR member_hero IN
                    SELECT h."Id" FROM public."Heroes" h WHERE h."CampaignId" = cid AND h."UserId" = uid
                LOOP
                    PERFORM public.app_release_hero(member_hero);
                END LOOP;

                DELETE FROM public."BastionHeroes" l
                 USING public."Bastions" b, public."Heroes" h
                 WHERE l."BastionId" = b."Id" AND l."HeroId" = h."Id"
                   AND b."CampaignId" = cid AND b."UserId" = uid AND h."UserId" <> uid;
                UPDATE public."Bastions" b SET "CampaignId" = NULL WHERE b."CampaignId" = cid AND b."UserId" = uid;
            END
            $fn$;
            """);
        migrationBuilder.Sql("REVOKE ALL ON FUNCTION app_release_member_core(bigint, bigint) FROM PUBLIC;");

        // Invite by exact email. Returns Invited, RoleUpdated, NoSuchAccount or NotAllowed.
        migrationBuilder.Sql("""
            CREATE FUNCTION app_invite_member(cid bigint, mail text, new_role text) RETURNS text LANGUAGE plpgsql SECURITY DEFINER
            SET search_path = public, pg_temp AS $fn$
            DECLARE
                caller bigint := public.app_user_id();
                matches integer;
                target bigint;
                existing_status text;
            BEGIN
                IF caller IS NULL OR COALESCE(public.app_campaign_role(cid), '') <> 'Owner'
                   OR public.app_campaign_archived(cid)
                   OR new_role IS NULL OR new_role NOT IN ('CoDm', 'Player', 'Viewer') THEN
                    RETURN 'NotAllowed';
                END IF;

                -- Every miss (none, several, disabled, deleted, service account, the owner themselves) reads the same.
                SELECT count(*), min(u."Id") INTO matches, target FROM public."Users" u
                 WHERE u."Status" = 'Active' AND u."KeycloakSubject" IS NOT NULL AND u."Id" <> caller
                   AND mail IS NOT NULL AND lower(btrim(u."Email")) = lower(btrim(mail)) AND btrim(mail) <> '';
                IF matches <> 1 THEN RETURN 'NoSuchAccount'; END IF;

                SELECT m."Status" INTO existing_status FROM public."CampaignMembers" m
                 WHERE m."CampaignId" = cid AND m."UserId" = target;
                IF NOT FOUND THEN
                    INSERT INTO public."CampaignMembers" ("CampaignId", "UserId", "Role", "Status", "InvitedAt")
                    VALUES (cid, target, new_role, 'Invited', now());
                    RETURN 'Invited';
                END IF;

                IF existing_status = 'Accepted' AND new_role = 'Viewer' THEN
                    PERFORM public.app_release_member_core(cid, target);
                END IF;
                UPDATE public."CampaignMembers" m SET "Role" = new_role
                 WHERE m."CampaignId" = cid AND m."UserId" = target;
                RETURN 'RoleUpdated';
            END
            $fn$;
            """);

        // The invitee answers their own invite: accept (live campaigns only) or decline (row removed).
        migrationBuilder.Sql("""
            CREATE FUNCTION app_respond_invite(cid bigint, accept boolean) RETURNS boolean LANGUAGE plpgsql SECURITY DEFINER
            SET search_path = public, pg_temp AS $fn$
            DECLARE
                caller bigint := public.app_user_id();
            BEGIN
                IF caller IS NULL THEN RETURN false; END IF;
                IF NOT EXISTS (SELECT 1 FROM public."CampaignMembers" m
                                WHERE m."CampaignId" = cid AND m."UserId" = caller AND m."Status" = 'Invited') THEN
                    RETURN false;
                END IF;

                IF accept THEN
                    IF public.app_campaign_archived(cid) THEN RETURN false; END IF;
                    UPDATE public."CampaignMembers" m SET "Status" = 'Accepted', "RespondedAt" = now()
                     WHERE m."CampaignId" = cid AND m."UserId" = caller AND m."Status" = 'Invited';
                ELSE
                    DELETE FROM public."CampaignMembers" m
                     WHERE m."CampaignId" = cid AND m."UserId" = caller AND m."Status" = 'Invited';
                END IF;
                RETURN true;
            END
            $fn$;
            """);

        // Leave (the caller is the member; accepted rows only) or remove (the Owner of a live campaign; also revokes an
        // invite). A live campaign returns the member's things first; an archived one keeps the frozen hero inside.
        migrationBuilder.Sql("""
            CREATE FUNCTION app_release_member(cid bigint, uid bigint) RETURNS boolean LANGUAGE plpgsql SECURITY DEFINER
            SET search_path = public, pg_temp AS $fn$
            DECLARE
                caller bigint := public.app_user_id();
                target_role text;
                target_status text;
                archived boolean := public.app_campaign_archived(cid);
            BEGIN
                IF caller IS NULL THEN RETURN false; END IF;
                SELECT m."Role", m."Status" INTO target_role, target_status FROM public."CampaignMembers" m
                 WHERE m."CampaignId" = cid AND m."UserId" = uid;
                IF NOT FOUND OR target_role = 'Owner' THEN RETURN false; END IF;

                IF caller = uid THEN
                    IF target_status <> 'Accepted' THEN RETURN false; END IF;
                ELSIF COALESCE(public.app_campaign_role(cid), '') <> 'Owner' OR archived THEN
                    RETURN false;
                END IF;

                IF NOT archived AND target_status = 'Accepted' THEN
                    PERFORM public.app_release_member_core(cid, uid);
                END IF;
                DELETE FROM public."CampaignMembers" m WHERE m."CampaignId" = cid AND m."UserId" = uid;
                RETURN true;
            END
            $fn$;
            """);

        // Owner only, live campaign, accepted non-Owner member, never a second Owner. Viewer returns their things first.
        migrationBuilder.Sql("""
            CREATE FUNCTION app_change_member_role(cid bigint, uid bigint, new_role text) RETURNS boolean LANGUAGE plpgsql SECURITY DEFINER
            SET search_path = public, pg_temp AS $fn$
            DECLARE
                caller bigint := public.app_user_id();
            BEGIN
                IF caller IS NULL OR caller = uid OR COALESCE(public.app_campaign_role(cid), '') <> 'Owner'
                   OR public.app_campaign_archived(cid)
                   OR new_role IS NULL OR new_role NOT IN ('CoDm', 'Player', 'Viewer') THEN
                    RETURN false;
                END IF;
                IF NOT EXISTS (SELECT 1 FROM public."CampaignMembers" m
                                WHERE m."CampaignId" = cid AND m."UserId" = uid
                                  AND m."Status" = 'Accepted' AND m."Role" <> 'Owner') THEN
                    RETURN false;
                END IF;

                IF new_role = 'Viewer' THEN
                    PERFORM public.app_release_member_core(cid, uid);
                END IF;
                UPDATE public."CampaignMembers" m SET "Role" = new_role WHERE m."CampaignId" = cid AND m."UserId" = uid;
                RETURN true;
            END
            $fn$;
            """);

        // The invitee sees the campaign, owner and role of their invites here (the Campaigns row is hidden before accepting).
        migrationBuilder.Sql("""
            CREATE FUNCTION app_pending_invites() RETURNS TABLE (
                campaign_id bigint, campaign_name text, owner_username text, role text, is_public boolean, invited_at timestamptz)
            LANGUAGE sql STABLE SECURITY DEFINER SET search_path = public, pg_temp AS $fn$
                SELECT c."Id", c."Name"::text, o."Username"::text, m."Role"::text, c."IsPublic", m."InvitedAt"
                  FROM public."CampaignMembers" m
                  JOIN public."Campaigns" c ON c."Id" = m."CampaignId"
                  JOIN public."Users" o ON o."Id" = c."UserId"
                 WHERE m."UserId" = public.app_user_id() AND m."Status" = 'Invited' AND c."ArchivedAt" IS NULL
                 ORDER BY m."InvitedAt" DESC, c."Id"
            $fn$;
            """);

        foreach (var sig in new[]
        {
            "app_invite_member(bigint, text, text)", "app_respond_invite(bigint, boolean)",
            "app_release_member(bigint, bigint)", "app_change_member_role(bigint, bigint, text)",
            "app_pending_invites()",
        })
        {
            migrationBuilder.Sql($"REVOKE ALL ON FUNCTION {sig} FROM PUBLIC;");
            migrationBuilder.Sql($"GRANT EXECUTE ON FUNCTION {sig} TO dnd_app;");
        }

        // Only the definer functions (and system mode) change other members' rows; the creator still inserts the Owner row.
        migrationBuilder.Sql("DROP POLICY \"CampaignMembers_insert\" ON \"CampaignMembers\";");
        migrationBuilder.Sql("DROP POLICY \"CampaignMembers_update\" ON \"CampaignMembers\";");
        migrationBuilder.Sql("DROP POLICY \"CampaignMembers_delete\" ON \"CampaignMembers\";");
        migrationBuilder.Sql($"""
            CREATE POLICY "CampaignMembers_insert" ON "CampaignMembers" FOR INSERT WITH CHECK ({Sys}
                OR ("Role" = 'Owner' AND "UserId" = app_user_id() AND app_campaign_owner("CampaignId") = app_user_id()));
            """);
        migrationBuilder.Sql($"""CREATE POLICY "CampaignMembers_update" ON "CampaignMembers" FOR UPDATE USING ({Sys}) WITH CHECK ({Sys});""");
        migrationBuilder.Sql($"""CREATE POLICY "CampaignMembers_delete" ON "CampaignMembers" FOR DELETE USING ({Sys});""");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.Sql("DROP POLICY \"CampaignMembers_insert\" ON \"CampaignMembers\";");
        migrationBuilder.Sql("DROP POLICY \"CampaignMembers_update\" ON \"CampaignMembers\";");
        migrationBuilder.Sql("DROP POLICY \"CampaignMembers_delete\" ON \"CampaignMembers\";");
        migrationBuilder.Sql($"""
            CREATE POLICY "CampaignMembers_insert" ON "CampaignMembers" FOR INSERT WITH CHECK ({Sys}
                OR (app_campaign_role("CampaignId") = 'Owner' AND NOT app_campaign_archived("CampaignId"))
                OR ("Role" = 'Owner' AND "UserId" = app_user_id() AND app_campaign_owner("CampaignId") = app_user_id()));
            """);
        migrationBuilder.Sql($"""
            CREATE POLICY "CampaignMembers_update" ON "CampaignMembers" FOR UPDATE
                USING ({Sys} OR (app_campaign_role("CampaignId") = 'Owner' AND NOT app_campaign_archived("CampaignId")))
                WITH CHECK ({Sys} OR (app_campaign_role("CampaignId") = 'Owner' AND NOT app_campaign_archived("CampaignId")));
            """);
        migrationBuilder.Sql($"""
            CREATE POLICY "CampaignMembers_delete" ON "CampaignMembers" FOR DELETE USING ({Sys}
                OR (app_campaign_role("CampaignId") = 'Owner' AND NOT app_campaign_archived("CampaignId") AND "Role" <> 'Owner')
                OR ("UserId" = app_user_id() AND "Role" <> 'Owner'));
            """);

        migrationBuilder.Sql("DROP FUNCTION app_pending_invites();");
        migrationBuilder.Sql("DROP FUNCTION app_change_member_role(bigint, bigint, text);");
        migrationBuilder.Sql("DROP FUNCTION app_release_member(bigint, bigint);");
        migrationBuilder.Sql("DROP FUNCTION app_respond_invite(bigint, boolean);");
        migrationBuilder.Sql("DROP FUNCTION app_invite_member(bigint, text, text);");
        migrationBuilder.Sql("DROP FUNCTION app_release_member_core(bigint, bigint);");
    }
}