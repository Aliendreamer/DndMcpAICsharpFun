using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace DndMcpAICsharpFun.Migrations;

/// <summary>
/// The map library: <c>Maps</c> holds each user's own maps, <c>CampaignMaps</c> becomes the link of one to a campaign.
/// A map is read and written by its owner; others read it only through a link they may read. A campaign's Owner and
/// Co-DMs link their own maps, hidden links reach nobody else, and a member who goes takes their maps along.
/// </summary>
public partial class _20261222232254_MapLibrary : Migration
{
    private const string Sys = "app_is_system() OR app_is_definer()";

    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        // A stored map's pictures lie under its campaign's id and would be lost. The table goes anyway, so its forced
        // row-level security is lifted first: the look must see every row whoever runs the migration.
        migrationBuilder.Sql("""ALTER TABLE "CampaignMaps" NO FORCE ROW LEVEL SECURITY;""");
        migrationBuilder.Sql("""
            DO $$
            BEGIN
                IF EXISTS (SELECT 1 FROM "CampaignMaps") THEN
                    RAISE EXCEPTION 'CampaignMaps holds maps: delete them in the app before this migration, which cannot move them.';
                END IF;
            END
            $$;
            """);
        migrationBuilder.DropTable(
            name: "CampaignMaps");

        migrationBuilder.CreateTable(
            name: "Maps",
            columns: table => new
            {
                Id = table.Column<long>(type: "bigint", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                UserId = table.Column<long>(type: "bigint", nullable: false),
                Name = table.Column<string>(type: "character varying(120)", maxLength: 120, nullable: false),
                ImageKey = table.Column<Guid>(type: "uuid", nullable: false),
                Bytes = table.Column<long>(type: "bigint", nullable: false),
                Width = table.Column<int>(type: "integer", nullable: false),
                Height = table.Column<int>(type: "integer", nullable: false),
                Source = table.Column<string>(type: "character varying(16)", maxLength: 16, nullable: false),
                CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Maps", x => x.Id);
                table.CheckConstraint("CK_Maps_Name", "char_length(\"Name\") BETWEEN 1 AND 120");
                table.ForeignKey(
                    name: "FK_Maps_Users_UserId",
                    column: x => x.UserId,
                    principalTable: "Users",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateIndex(
            name: "IX_Maps_ImageKey",
            table: "Maps",
            column: "ImageKey",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_Maps_UserId_Id",
            table: "Maps",
            columns: new[] { "UserId", "Id" });

        migrationBuilder.CreateTable(
            name: "CampaignMaps",
            columns: table => new
            {
                Id = table.Column<long>(type: "bigint", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                CampaignId = table.Column<long>(type: "bigint", nullable: false),
                MapId = table.Column<long>(type: "bigint", nullable: false),
                ShownToPlayers = table.Column<bool>(type: "boolean", nullable: false),
                OnTable = table.Column<bool>(type: "boolean", nullable: false),
                AddedByUserId = table.Column<long>(type: "bigint", nullable: true),
                AddedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_CampaignMaps", x => x.Id);
                table.CheckConstraint("CK_CampaignMaps_OnTableShown", "NOT \"OnTable\" OR \"ShownToPlayers\"");
                table.ForeignKey(
                    name: "FK_CampaignMaps_Campaigns_CampaignId",
                    column: x => x.CampaignId,
                    principalTable: "Campaigns",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_CampaignMaps_Maps_MapId",
                    column: x => x.MapId,
                    principalTable: "Maps",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_CampaignMaps_Users_AddedByUserId",
                    column: x => x.AddedByUserId,
                    principalTable: "Users",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.SetNull);
            });

        migrationBuilder.CreateIndex(
            name: "IX_CampaignMaps_AddedByUserId",
            table: "CampaignMaps",
            column: "AddedByUserId");

        migrationBuilder.CreateIndex(
            name: "IX_CampaignMaps_CampaignId_Id",
            table: "CampaignMaps",
            columns: new[] { "CampaignId", "Id" });

        migrationBuilder.CreateIndex(
            name: "IX_CampaignMaps_CampaignId_MapId",
            table: "CampaignMaps",
            columns: new[] { "CampaignId", "MapId" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_CampaignMaps_MapId",
            table: "CampaignMaps",
            column: "MapId");

        migrationBuilder.CreateIndex(
            name: "IX_CampaignMaps_OnTable",
            table: "CampaignMaps",
            column: "CampaignId",
            unique: true,
            filter: "\"OnTable\"");

        CreateFunctions(migrationBuilder);
        SecureTables(migrationBuilder);

        // Leaving, being removed and becoming a Viewer also take the member's own maps out of the campaign.
        migrationBuilder.Sql("""
            CREATE OR REPLACE FUNCTION app_release_member_core(cid bigint, uid bigint) RETURNS void LANGUAGE plpgsql SECURITY DEFINER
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

                DELETE FROM public."CampaignMaps" l
                 USING public."Maps" m
                 WHERE l."MapId" = m."Id" AND l."CampaignId" = cid AND m."UserId" = uid;
            END
            $fn$;
            """);
    }

    // Definer functions, so that the two tables' policies do not call each other.
    private static void CreateFunctions(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.Sql("""
            CREATE FUNCTION app_owns_map(mid bigint) RETURNS boolean LANGUAGE sql STABLE SECURITY DEFINER
            SET search_path = public, pg_temp AS $fn$
                SELECT EXISTS (SELECT 1 FROM public."Maps" m WHERE m."Id" = mid AND m."UserId" = app_user_id())
            $fn$;
            """);
        // Whether a link the caller may read names the map: the same rule as CampaignMaps_select, which row-level
        // security does not apply inside a definer function.
        migrationBuilder.Sql("""
            CREATE FUNCTION app_can_read_map(mid bigint) RETURNS boolean LANGUAGE sql STABLE SECURITY DEFINER
            SET search_path = public, pg_temp AS $fn$
                SELECT EXISTS (
                    SELECT 1 FROM public."CampaignMaps" l
                     WHERE l."MapId" = mid
                       AND (COALESCE(app_campaign_role(l."CampaignId") IN ('Owner','CoDm'), false)
                            OR (l."ShownToPlayers" AND (app_is_admin() OR app_campaign_role(l."CampaignId") IS NOT NULL))))
            $fn$;
            """);
        // Which campaigns use the caller's own maps, also those whose link the caller can no longer read.
        migrationBuilder.Sql("""
            CREATE FUNCTION app_my_map_usage() RETURNS TABLE (map_id bigint, campaign_id bigint, campaign_name text)
            LANGUAGE sql STABLE SECURITY DEFINER SET search_path = public, pg_temp AS $fn$
                SELECT m."Id", c."Id", c."Name"::text
                  FROM public."Maps" m
                  JOIN public."CampaignMaps" l ON l."MapId" = m."Id"
                  JOIN public."Campaigns" c ON c."Id" = l."CampaignId"
                 WHERE m."UserId" = app_user_id()
            $fn$;
            """);

        foreach (var sig in new[] { "app_owns_map(bigint)", "app_can_read_map(bigint)", "app_my_map_usage()" })
        {
            migrationBuilder.Sql($"REVOKE ALL ON FUNCTION {sig} FROM PUBLIC;");
            migrationBuilder.Sql($"GRANT EXECUTE ON FUNCTION {sig} TO dnd_app;");
        }
    }

    private static void SecureTables(MigrationBuilder migrationBuilder)
    {
        // The app may change a map's name and a link's two switches, never whose it is or what it points at.
        foreach (var (table, columns) in new[]
                 {
                     ("Maps", "\"Name\", \"UpdatedAt\""),
                     ("CampaignMaps", "\"ShownToPlayers\", \"OnTable\", \"UpdatedAt\""),
                 })
        {
            migrationBuilder.Sql($"""REVOKE ALL ON TABLE "{table}" FROM PUBLIC, dnd_app;""");
            migrationBuilder.Sql($"""GRANT SELECT, INSERT, DELETE ON TABLE "{table}" TO dnd_app;""");
            migrationBuilder.Sql($"""GRANT UPDATE ({columns}) ON TABLE "{table}" TO dnd_app;""");
            migrationBuilder.Sql($"""GRANT USAGE, SELECT ON SEQUENCE "{table}_Id_seq" TO dnd_app;""");
            migrationBuilder.Sql($"""ALTER TABLE "{table}" ENABLE ROW LEVEL SECURITY;""");
            migrationBuilder.Sql($"""ALTER TABLE "{table}" FORCE ROW LEVEL SECURITY;""");
        }

        const string own = $"{Sys} OR \"UserId\" = app_user_id()";
        migrationBuilder.Sql($"""
            CREATE POLICY "Maps_select" ON "Maps" FOR SELECT
            USING ({own} OR app_can_read_map("Id"));
            """);
        migrationBuilder.Sql($"""CREATE POLICY "Maps_insert" ON "Maps" FOR INSERT WITH CHECK ({own});""");
        migrationBuilder.Sql($"""CREATE POLICY "Maps_update" ON "Maps" FOR UPDATE USING ({own}) WITH CHECK ({own});""");
        migrationBuilder.Sql($"""CREATE POLICY "Maps_delete" ON "Maps" FOR DELETE USING ({own});""");

        const string dm = "app_campaign_role(\"CampaignId\") IN ('Owner','CoDm')";
        const string dmLive = $"NOT app_campaign_archived(\"CampaignId\") AND {dm}";
        migrationBuilder.Sql($"""
            CREATE POLICY "CampaignMaps_select" ON "CampaignMaps" FOR SELECT
            USING ({Sys} OR {dm}
                OR ("ShownToPlayers" AND (app_is_admin() OR app_campaign_role("CampaignId") IS NOT NULL)));
            """);
        migrationBuilder.Sql($"""
            CREATE POLICY "CampaignMaps_insert" ON "CampaignMaps" FOR INSERT
            WITH CHECK ({Sys} OR ({dmLive} AND "AddedByUserId" = app_user_id() AND app_owns_map("MapId")));
            """);
        migrationBuilder.Sql($"""
            CREATE POLICY "CampaignMaps_update" ON "CampaignMaps" FOR UPDATE
            USING ({Sys} OR ({dmLive})) WITH CHECK ({Sys} OR ({dmLive}));
            """);
        migrationBuilder.Sql($"""
            CREATE POLICY "CampaignMaps_delete" ON "CampaignMaps" FOR DELETE
            USING ({Sys} OR ({dmLive}));
            """);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.Sql("""
            CREATE OR REPLACE FUNCTION app_release_member_core(cid bigint, uid bigint) RETURNS void LANGUAGE plpgsql SECURITY DEFINER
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
        // Dropping the tables drops their policies, which hold the functions.
        migrationBuilder.DropTable(
            name: "CampaignMaps");
        migrationBuilder.DropTable(
            name: "Maps");
        migrationBuilder.Sql("DROP FUNCTION app_my_map_usage();");
        migrationBuilder.Sql("DROP FUNCTION app_can_read_map(bigint);");
        migrationBuilder.Sql("DROP FUNCTION app_owns_map(bigint);");

        // The table as the CampaignMaps migration made it.
        migrationBuilder.CreateTable(
            name: "CampaignMaps",
            columns: table => new
            {
                Id = table.Column<long>(type: "bigint", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                CampaignId = table.Column<long>(type: "bigint", nullable: false),
                Name = table.Column<string>(type: "character varying(120)", maxLength: 120, nullable: false),
                ImageKey = table.Column<Guid>(type: "uuid", nullable: false),
                Bytes = table.Column<long>(type: "bigint", nullable: false),
                Width = table.Column<int>(type: "integer", nullable: false),
                Height = table.Column<int>(type: "integer", nullable: false),
                Source = table.Column<string>(type: "character varying(16)", maxLength: 16, nullable: false),
                ShownToPlayers = table.Column<bool>(type: "boolean", nullable: false),
                OnTable = table.Column<bool>(type: "boolean", nullable: false),
                CreatedByUserId = table.Column<long>(type: "bigint", nullable: true),
                CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_CampaignMaps", x => x.Id);
                table.CheckConstraint("CK_CampaignMaps_Name", "char_length(\"Name\") BETWEEN 1 AND 120");
                table.CheckConstraint("CK_CampaignMaps_OnTableShown", "NOT \"OnTable\" OR \"ShownToPlayers\"");
                table.ForeignKey(
                    name: "FK_CampaignMaps_Campaigns_CampaignId",
                    column: x => x.CampaignId,
                    principalTable: "Campaigns",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_CampaignMaps_Users_CreatedByUserId",
                    column: x => x.CreatedByUserId,
                    principalTable: "Users",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.SetNull);
            });

        migrationBuilder.CreateIndex(
            name: "IX_CampaignMaps_CampaignId_Id",
            table: "CampaignMaps",
            columns: new[] { "CampaignId", "Id" });

        migrationBuilder.CreateIndex(
            name: "IX_CampaignMaps_CreatedByUserId",
            table: "CampaignMaps",
            column: "CreatedByUserId");

        migrationBuilder.CreateIndex(
            name: "IX_CampaignMaps_ImageKey",
            table: "CampaignMaps",
            column: "ImageKey",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_CampaignMaps_OnTable",
            table: "CampaignMaps",
            column: "CampaignId",
            unique: true,
            filter: "\"OnTable\"");

        migrationBuilder.Sql("""REVOKE ALL ON TABLE "CampaignMaps" FROM PUBLIC, dnd_app;""");
        migrationBuilder.Sql("""GRANT SELECT, INSERT, UPDATE, DELETE ON TABLE "CampaignMaps" TO dnd_app;""");
        migrationBuilder.Sql("""GRANT USAGE, SELECT ON SEQUENCE "CampaignMaps_Id_seq" TO dnd_app;""");
        migrationBuilder.Sql("""ALTER TABLE "CampaignMaps" ENABLE ROW LEVEL SECURITY;""");
        migrationBuilder.Sql("""ALTER TABLE "CampaignMaps" FORCE ROW LEVEL SECURITY;""");
        const string dm = "app_campaign_role(\"CampaignId\") IN ('Owner','CoDm')";
        const string dmLive = $"NOT app_campaign_archived(\"CampaignId\") AND {dm}";
        migrationBuilder.Sql($"""
            CREATE POLICY "CampaignMaps_select" ON "CampaignMaps" FOR SELECT
            USING ({Sys} OR {dm}
                OR ("ShownToPlayers" AND (app_is_admin() OR app_campaign_role("CampaignId") IS NOT NULL)));
            """);
        migrationBuilder.Sql($"""
            CREATE POLICY "CampaignMaps_insert" ON "CampaignMaps" FOR INSERT
            WITH CHECK ({Sys} OR ({dmLive} AND "CreatedByUserId" = app_user_id()));
            """);
        migrationBuilder.Sql($"""
            CREATE POLICY "CampaignMaps_update" ON "CampaignMaps" FOR UPDATE
            USING ({Sys} OR ({dmLive})) WITH CHECK ({Sys} OR ({dmLive}));
            """);
        migrationBuilder.Sql($"""
            CREATE POLICY "CampaignMaps_delete" ON "CampaignMaps" FOR DELETE
            USING ({Sys} OR ({dmLive}));
            """);
    
    }
}
