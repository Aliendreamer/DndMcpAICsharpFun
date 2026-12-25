using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DndMcpAICsharpFun.Migrations;

/// <inheritdoc />
public partial class _20261225172323_EncounterRewards : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.Sql("SET LOCAL lock_timeout = '3s';");

        migrationBuilder.AddColumn<string>(
            name: "Reward",
            table: "SavedEncounters",
            type: "jsonb",
            nullable: true);

        migrationBuilder.AddColumn<string>(
            name: "Reward",
            table: "CampaignEncounters",
            type: "jsonb",
            nullable: true);

        migrationBuilder.AddColumn<DateTime>(
            name: "RewardGivenAt",
            table: "CampaignEncounters",
            type: "timestamp with time zone",
            nullable: true);

        // A campaign's copy is closed to updates (CampaignEncounters_update is system only): its reward changes and is
        // marked given by these two, which check the caller. The row lock orders them with each other and with a new fight
        // of the encounter, whose foreign key locks the row too.
        foreach (var (name, parameters, types, refusal, change) in Functions)
        {
            migrationBuilder.Sql($"""
                CREATE FUNCTION {name}({parameters}) RETURNS text LANGUAGE plpgsql SECURITY DEFINER
                SET search_path = public, pg_temp AS $fn$
                DECLARE
                    cid bigint;
                    given timestamptz;
                BEGIN
                    SELECT "CampaignId" INTO cid FROM public."CampaignEncounters" WHERE "Id" = eid;
                    IF public.app_user_id() IS NULL OR cid IS NULL OR public.app_campaign_archived(cid)
                       OR NOT COALESCE(public.app_campaign_role(cid), '') IN ('Owner','CoDm') THEN
                        RETURN 'NotAllowed';
                    END IF;
                    SELECT "RewardGivenAt" INTO given FROM public."CampaignEncounters" WHERE "Id" = eid FOR UPDATE;
                    IF NOT FOUND THEN RETURN 'NotAllowed'; END IF;
                    IF given IS NOT NULL THEN RETURN 'Given'; END IF;
                    IF EXISTS (SELECT 1 FROM public."Combats"
                                WHERE "CampaignId" = cid AND "CampaignEncounterId" = eid AND "Status" = 'Active') THEN
                        RETURN 'InFight';
                    END IF;
                    {refusal}
                    UPDATE public."CampaignEncounters" SET {change} WHERE "Id" = eid;
                    RETURN 'Done';
                END
                $fn$;
                """);
            migrationBuilder.Sql($"REVOKE ALL ON FUNCTION {name}({types}) FROM PUBLIC;");
            migrationBuilder.Sql($"GRANT EXECUTE ON FUNCTION {name}({types}) TO dnd_app;");
        }
    }

    private static readonly (string Name, string Parameters, string Types, string Refusal, string Change)[] Functions =
    [
        ("app_encounter_reward_set", "eid bigint, reward jsonb", "bigint, jsonb",
            "IF jsonb_typeof(reward) IS DISTINCT FROM 'object' THEN RETURN 'NotAllowed'; END IF;",
            "\"Reward\" = reward"),
        ("app_encounter_reward_take", "eid bigint", "bigint",
            """
            IF NOT EXISTS (SELECT 1 FROM public."Combats"
                            WHERE "CampaignId" = cid AND "CampaignEncounterId" = eid AND "Status" = 'Ended') THEN
                RETURN 'NotFought';
            END IF;
            """,
            "\"RewardGivenAt\" = clock_timestamp()"),
    ];

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        foreach (var function in Functions)
            migrationBuilder.Sql($"DROP FUNCTION {function.Name}({function.Types});");

        migrationBuilder.DropColumn(
            name: "Reward",
            table: "SavedEncounters");

        migrationBuilder.DropColumn(
            name: "Reward",
            table: "CampaignEncounters");

        migrationBuilder.DropColumn(
            name: "RewardGivenAt",
            table: "CampaignEncounters");
    }
}
