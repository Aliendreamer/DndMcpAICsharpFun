using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace DndMcpAICsharpFun.Migrations;

/// <inheritdoc />
public partial class _20261225110751_StartingEquipment : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "MagicItemGuide",
            columns: table => new
            {
                Id = table.Column<long>(type: "bigint", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                Edition = table.Column<string>(type: "text", nullable: false),
                SourceBook = table.Column<string>(type: "text", nullable: false),
                FromLevel = table.Column<int>(type: "integer", nullable: false),
                ToLevel = table.Column<int>(type: "integer", nullable: false),
                Campaign = table.Column<string>(type: "text", nullable: true),
                Common = table.Column<int>(type: "integer", nullable: false),
                Uncommon = table.Column<int>(type: "integer", nullable: false),
                Rare = table.Column<int>(type: "integer", nullable: false),
                VeryRare = table.Column<int>(type: "integer", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_MagicItemGuide", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "StartingEquipment",
            columns: table => new
            {
                Id = table.Column<long>(type: "bigint", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                Edition = table.Column<string>(type: "text", nullable: false),
                SourceBook = table.Column<string>(type: "text", nullable: false),
                EntityType = table.Column<string>(type: "text", nullable: false),
                Name = table.Column<string>(type: "text", nullable: false),
                PackageJson = table.Column<string>(type: "text", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_StartingEquipment", x => x.Id);
            });

        migrationBuilder.CreateIndex(
            name: "IX_MagicItemGuide_Edition_FromLevel",
            table: "MagicItemGuide",
            columns: new[] { "Edition", "FromLevel" });

        migrationBuilder.CreateIndex(
            name: "IX_StartingEquipment_SourceBook_EntityType_Name",
            table: "StartingEquipment",
            columns: new[] { "SourceBook", "EntityType", "Name" },
            unique: true);

        // The DM may not write a player's sheet: this adds one line to its equipment and nothing else.
        migrationBuilder.Sql("""
            CREATE FUNCTION app_hero_give(hid bigint, seen bigint, item text) RETURNS text LANGUAGE plpgsql SECURITY DEFINER
            SET search_path = public, pg_temp AS $fn$
            DECLARE
                cid bigint;
                newest record;
                sheet jsonb;
                stamp timestamptz;
            BEGIN
                SELECT h."CampaignId" INTO cid FROM public."Heroes" h WHERE h."Id" = hid;
                IF public.app_user_id() IS NULL OR cid IS NULL OR public.app_campaign_archived(cid)
                   OR NOT COALESCE(public.app_campaign_role(cid), '') IN ('Owner','CoDm')
                   OR COALESCE(btrim(item), '') = '' OR length(item) > 200 THEN
                    RETURN 'NotAllowed';
                END IF;
                -- The lock a new fight and a change of the hero's place take too.
                PERFORM pg_advisory_xact_lock(7007, cid::integer);
                IF NOT EXISTS (SELECT 1 FROM public."Heroes" h
                                WHERE h."Id" = hid AND h."CampaignId" = cid AND h."Standing" = 'Active') THEN
                    RETURN 'NotAllowed';
                END IF;
                IF public.app_hero_in_fight(hid) THEN RETURN 'InFight'; END IF;
                -- Every save of a sheet holds this row first.
                PERFORM 1 FROM public."HeroStates" WHERE "HeroId" = hid FOR UPDATE;

                SELECT s."Id", s."Level", s."CreatedAt", s."CharacterJson" INTO newest
                  FROM public."HeroSnapshots" s WHERE s."HeroId" = hid ORDER BY s."CreatedAt" DESC LIMIT 1;
                IF NOT FOUND OR newest."Id" IS DISTINCT FROM seen THEN RETURN 'Changed'; END IF;
                IF NOT newest."CharacterJson" IS JSON OBJECT THEN RETURN 'Unreadable'; END IF;
                sheet := newest."CharacterJson"::jsonb;
                sheet := jsonb_set(sheet, '{Equipment}',
                    CASE WHEN jsonb_typeof(sheet -> 'Equipment') = 'array' THEN sheet -> 'Equipment' ELSE '[]'::jsonb END
                    || jsonb_build_array(btrim(item)));

                stamp := GREATEST(clock_timestamp(), newest."CreatedAt" + interval '1 millisecond');
                INSERT INTO public."HeroSnapshots"
                       ("HeroId", "SessionNumber", "SessionLabel", "Level", "CreatedAt", "CharacterJson")
                VALUES (hid, 0, 'Magic item: ' || btrim(item), newest."Level", stamp, sheet::text);
                UPDATE public."HeroStates" SET "UpdatedAt" = stamp WHERE "HeroId" = hid;
                RETURN 'Given';
            END
            $fn$;
            """);
        migrationBuilder.Sql("REVOKE ALL ON FUNCTION app_hero_give(bigint, bigint, text) FROM PUBLIC;");
        migrationBuilder.Sql("GRANT EXECUTE ON FUNCTION app_hero_give(bigint, bigint, text) TO dnd_app;");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.Sql("DROP FUNCTION app_hero_give(bigint, bigint, text);");

        migrationBuilder.DropTable(
            name: "MagicItemGuide");

        migrationBuilder.DropTable(
            name: "StartingEquipment");
    }
}
