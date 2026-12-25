using AwesomeAssertions;

using DndMcpAICsharpFun.Domain.Entities;
using DndMcpAICsharpFun.Features.Entities;
using DndMcpAICsharpFun.Features.Ingestion.EntityExtraction;

using Xunit;

namespace DndMcpAICsharpFun.Tests.Entities;

public class CanonicalJsonLoaderKnowledgeTests
{
    private static string MinimalJson(
        string tablesJson = "[]",
        string choiceSetsJson = "[]",
        string entitiesJson = "[]") =>
        $$"""
        {
          "schemaVersion": "1",
          "book": {
            "sourceBook": "Test Knowledge Book",
            "edition": "5e",
            "fileHash": "abc123",
            "displayName": "Test Knowledge Book"
          },
          "entities": {{entitiesJson}},
          "tables": {{tablesJson}},
          "choiceSets": {{choiceSetsJson}}
        }
        """;

    // ──────────────────────────────────────────────────────────────────
    // Test A: happy path — one table, one choiceSet whose option references it
    // ──────────────────────────────────────────────────────────────────
    [Fact]
    public async Task Load_carries_tables_and_choicesets()
    {
        var tablesJson = """
        [
          {
            "id": "tb.table.hit-dice",
            "name": "Hit Dice Table",
            "columns": ["Level", "Hit Dice"],
            "rows": [
              {
                "cells": [
                  { "value": "1", "provenance": { "blockId": "blk-001", "sourceBook": "Test Knowledge Book", "page": 10 } },
                  { "value": "1d10", "provenance": null }
                ]
              }
            ]
          }
        ]
        """;

        var choiceSetsJson = """
        [
          {
            "id": "tb.choiceset.equipment",
            "name": "Starting Equipment",
            "options": [
              {
                "key": "a",
                "tableId": "tb.table.hit-dice",
                "rowIndex": 0,
                "provenance": null
              }
            ]
          }
        ]
        """;

        var json = MinimalJson(tablesJson, choiceSetsJson);
        var tmp = Path.GetTempFileName();
        await File.WriteAllTextAsync(tmp, json, TestContext.Current.CancellationToken);
        try
        {
            var loader = new CanonicalJsonLoader();
            var file = await loader.LoadAsync(tmp, CancellationToken.None);

            file.Tables.Should().HaveCount(1);
            file.Tables[0].Id.Should().Be("tb.table.hit-dice");
            file.Tables[0].Name.Should().Be("Hit Dice Table");
            file.Tables[0].Columns.Should().HaveCount(2);
            file.Tables[0].Rows.Should().HaveCount(1);
            file.Tables[0].Rows[0].Cells.Should().HaveCount(2);
            file.Tables[0].Rows[0].Cells[0].Value.Should().Be("1");
            file.Tables[0].Rows[0].Cells[0].Provenance.Should().NotBeNull();
            file.Tables[0].Rows[0].Cells[0].Provenance!.BlockId.Should().Be("blk-001");

            file.ChoiceSets.Should().HaveCount(1);
            file.ChoiceSets[0].Id.Should().Be("tb.choiceset.equipment");
            file.ChoiceSets[0].Options.Should().HaveCount(1);
            file.ChoiceSets[0].Options[0].TableId.Should().Be("tb.table.hit-dice");
        }
        finally
        {
            File.Delete(tmp);
        }
    }

    // Bug of 2026-12-25: filling fields wrote the file again and dropped the mark of the tables typed by hand.
    [Fact]
    public async Task A_table_typed_by_hand_keeps_its_mark_when_the_file_is_written_again()
    {
        var ct = TestContext.Current.CancellationToken;
        var tmp = Path.GetTempFileName();
        await File.WriteAllTextAsync(tmp, MinimalJson("""
            [
              { "id": "tb.table.typed", "name": "Typed", "columns": ["Col"], "rows": [], "_handAdded": true },
              { "id": "tb.table.read", "name": "Read", "columns": ["Col"], "rows": [] }
            ]
            """), ct);
        try
        {
            await new CanonicalJsonWriter().WriteAsync(tmp, await new CanonicalJsonLoader().LoadAsync(tmp, ct), ct);

            using var written = System.Text.Json.JsonDocument.Parse(await File.ReadAllTextAsync(tmp, ct));
            var tables = written.RootElement.GetProperty("tables");
            tables[0].GetProperty("_handAdded").GetBoolean().Should().BeTrue();
            tables[1].TryGetProperty("_handAdded", out _).Should().BeFalse();
        }
        finally
        {
            File.Delete(tmp);
        }
    }

    // ──────────────────────────────────────────────────────────────────
    // Test B: duplicate table ids → throws CanonicalJsonSchemaException
    // ──────────────────────────────────────────────────────────────────
    [Fact]
    public async Task Load_rejects_duplicate_table_ids()
    {
        var tablesJson = """
        [
          { "id": "tb.table.dup", "name": "Table A", "columns": ["Col"], "rows": [] },
          { "id": "tb.table.dup", "name": "Table B", "columns": ["Col"], "rows": [] }
        ]
        """;

        var json = MinimalJson(tablesJson);
        var tmp = Path.GetTempFileName();
        await File.WriteAllTextAsync(tmp, json, TestContext.Current.CancellationToken);
        try
        {
            var loader = new CanonicalJsonLoader();
            var act = async () => await loader.LoadAsync(tmp, CancellationToken.None);
            await act.Should().ThrowAsync<CanonicalJsonSchemaException>()
                     .WithMessage("*duplicate*");
        }
        finally
        {
            File.Delete(tmp);
        }
    }

    // ──────────────────────────────────────────────────────────────────
    // Extra: ChoiceOption.TableId that does not resolve → throws
    // ──────────────────────────────────────────────────────────────────
    [Fact]
    public async Task Load_rejects_choiceoption_with_unresolvable_tableId()
    {
        var choiceSetsJson = """
        [
          {
            "id": "tb.choiceset.broken",
            "name": "Broken Set",
            "options": [
              { "key": "a", "tableId": "tb.table.nonexistent", "rowIndex": 0, "provenance": null }
            ]
          }
        ]
        """;

        var json = MinimalJson("[]", choiceSetsJson);
        var tmp = Path.GetTempFileName();
        await File.WriteAllTextAsync(tmp, json, TestContext.Current.CancellationToken);
        try
        {
            var loader = new CanonicalJsonLoader();
            var act = async () => await loader.LoadAsync(tmp, CancellationToken.None);
            await act.Should().ThrowAsync<CanonicalJsonSchemaException>();
        }
        finally
        {
            File.Delete(tmp);
        }
    }
}