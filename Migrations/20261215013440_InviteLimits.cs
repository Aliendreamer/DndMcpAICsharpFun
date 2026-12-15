using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DndMcpAICsharpFun.Migrations;

/// <summary>
/// Exact-email invites reveal whether an account exists, so <c>app_invite_member</c> now allows 20 attempts per caller per
/// rolling hour (misses count; past the cap it answers TooManyAttempts before looking anyone up). Attempts live in
/// <c>InviteAttempts</c>, which the runtime role cannot read or write (only the definer function does), and go with the
/// user row. The function also serialises one owner's invites with an advisory lock and inserts with ON CONFLICT, so two
/// simultaneous invites of the same person end as Invited plus RoleUpdated instead of a key violation.
/// </summary>
public partial class _20261215013440_InviteLimits : Migration
{
    private static string InviteFunction(bool limited) => $$"""
        CREATE OR REPLACE FUNCTION app_invite_member(cid bigint, mail text, new_role text) RETURNS text LANGUAGE plpgsql SECURITY DEFINER
        SET search_path = public, pg_temp AS $fn$
        DECLARE
            caller bigint := public.app_user_id();
            attempts integer;
            matches integer;
            target bigint;
            existing_status text;
            inserted integer;
        BEGIN
            IF caller IS NULL OR COALESCE(public.app_campaign_role(cid), '') <> 'Owner'
               OR public.app_campaign_archived(cid)
               OR new_role IS NULL OR new_role NOT IN ('CoDm', 'Player', 'Viewer') THEN
                RETURN 'NotAllowed';
            END IF;

            {{(limited ? """
            -- One owner's invites run one at a time, so the count and the insert below cannot race.
            PERFORM pg_advisory_xact_lock(caller);
            DELETE FROM public."InviteAttempts" a WHERE a."UserId" = caller AND a."AttemptedAt" < now() - interval '1 day';
            SELECT count(*) INTO attempts FROM public."InviteAttempts" a
             WHERE a."UserId" = caller AND a."AttemptedAt" > now() - interval '1 hour';
            IF attempts >= 20 THEN RETURN 'TooManyAttempts'; END IF;
            INSERT INTO public."InviteAttempts" ("UserId", "AttemptedAt") VALUES (caller, now());
            """ : "")}}

            -- Every miss (none, several, disabled, deleted, service account, the owner themselves) reads the same.
            SELECT count(*), min(u."Id") INTO matches, target FROM public."Users" u
             WHERE u."Status" = 'Active' AND u."KeycloakSubject" IS NOT NULL AND u."Id" <> caller
               AND mail IS NOT NULL AND lower(btrim(u."Email")) = lower(btrim(mail)) AND btrim(mail) <> '';
            IF matches <> 1 THEN RETURN 'NoSuchAccount'; END IF;

            INSERT INTO public."CampaignMembers" ("CampaignId", "UserId", "Role", "Status", "InvitedAt")
            VALUES (cid, target, new_role, 'Invited', now())
            ON CONFLICT ("CampaignId", "UserId") DO NOTHING;
            GET DIAGNOSTICS inserted = ROW_COUNT;
            IF inserted = 1 THEN RETURN 'Invited'; END IF;

            SELECT m."Status" INTO existing_status FROM public."CampaignMembers" m
             WHERE m."CampaignId" = cid AND m."UserId" = target;
            IF existing_status = 'Accepted' AND new_role = 'Viewer' THEN
                PERFORM public.app_release_member_core(cid, target);
            END IF;
            UPDATE public."CampaignMembers" m SET "Role" = new_role
             WHERE m."CampaignId" = cid AND m."UserId" = target;
            RETURN 'RoleUpdated';
        END
        $fn$;
        """;

    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.Sql("""
            CREATE TABLE "InviteAttempts" (
                "Id" bigint GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
                "UserId" bigint NOT NULL REFERENCES "Users" ("Id") ON DELETE CASCADE,
                "AttemptedAt" timestamp with time zone NOT NULL DEFAULT now());
            """);
        migrationBuilder.Sql("""CREATE INDEX "IX_InviteAttempts_UserId_AttemptedAt" ON "InviteAttempts" ("UserId", "AttemptedAt");""");
        // Default privileges hand every new table to dnd_app; only the definer function may touch this one.
        migrationBuilder.Sql("""REVOKE ALL ON TABLE "InviteAttempts" FROM PUBLIC, dnd_app;""");
        migrationBuilder.Sql("""ALTER TABLE "InviteAttempts" ENABLE ROW LEVEL SECURITY;""");
        migrationBuilder.Sql("""ALTER TABLE "InviteAttempts" FORCE ROW LEVEL SECURITY;""");
        migrationBuilder.Sql("""CREATE POLICY "InviteAttempts_definer" ON "InviteAttempts" FOR ALL USING (app_is_system() OR app_is_definer()) WITH CHECK (app_is_system() OR app_is_definer());""");
        migrationBuilder.Sql(InviteFunction(limited: true));
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.Sql(InviteFunction(limited: false));
        migrationBuilder.Sql("""DROP TABLE "InviteAttempts";""");
    }
}