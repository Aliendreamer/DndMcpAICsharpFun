using System.Text.Json;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Domain.Entities;
using DndMcpAICsharpFun.Features.Entities;
using DndMcpAICsharpFun.Features.Equipment;
using DndMcpAICsharpFun.Features.Ingestion.Tracking;
using DndMcpAICsharpFun.Infrastructure.Persistence;

using Microsoft.EntityFrameworkCore;

namespace DndMcpAICsharpFun.Features.Resolution;

/// <summary>
/// Projects <see cref="CanonicalJsonFile"/> tables and choice-sets into the
/// <see cref="StructuredTable"/> / <see cref="StructuredTableRow"/> / <see cref="ChoiceSetRow"/>
/// Postgres entities, <c>featureUses</c> into <see cref="FeatureUseRow"/> and the weights of the book's items into
/// <see cref="ItemWeightRow"/>, <c>itemCharges</c> into <see cref="ItemChargeRow"/>, and the starting packages with the
/// magic item guide, and <c>bastionBonuses</c> into <see cref="BastionBonusRow"/>.  Each call is idempotent: rows are deleted and re-inserted so a second
/// call with the same file produces the same DB state. Tables/choice-sets dropped from the file
/// (relative to a prior projection) are removed from the DB as well, so orphans do not accumulate.
/// </summary>
public sealed class StructuredFactProjector(
    IDbContextFactory<AppDbContext> dbf,
    IEnumerable<IBookListInvalidator>? invalidators = null)
{
    public async Task<(int Tables, int Rows, int ChoiceSets, int FeatureUses, int ItemWeights, int StartingEquipment, int ItemCharges, int BastionBonuses)> ProjectAsync(
        CanonicalJsonFile file,
        CancellationToken ct)
    {
        await using var db = await dbf.CreateDbContextAsync(ct);

        var currentTableIds = new HashSet<string>();
        var newTables = new List<(CanonicalTable Source, StructuredTable Entity)>();

        // Phase 1: upsert every table. New tables are added (Ids assigned by the single save below);
        // existing tables are updated in place. No per-table save (NET-07).
        foreach (var table in file.Tables)
        {
            currentTableIds.Add(table.Id);
            var existing = await db.StructuredTables
                .FirstOrDefaultAsync(t => t.CanonicalId == table.Id, ct);

            if (existing is null)
            {
                var newTable = new StructuredTable
                {
                    CanonicalId = table.Id,
                    Name = table.Name,
                    ColumnsJson = JsonSerializer.Serialize(table.Columns),
                    SourceBook = file.Book.SourceBook,
                };
                db.StructuredTables.Add(newTable);
                newTables.Add((table, newTable));
            }
            else
            {
                existing.Name = table.Name;
                existing.ColumnsJson = JsonSerializer.Serialize(table.Columns);
                existing.SourceBook = file.Book.SourceBook;
            }
        }

        // COR-21: drop tables for this book that are no longer in the file (rows first, then tables).
        // The multiclass slot tables are seeded (not part of any canonical file) under the PHB source keys;
        // they must never be treated as orphans.
        var seededIds = MulticlassSlotTableSeeder.SeededTableIds.ToArray();
        var orphanTableIds = await db.StructuredTables
            .Where(t => t.SourceBook == file.Book.SourceBook && !currentTableIds.Contains(t.CanonicalId)
                && !seededIds.Contains(t.CanonicalId))
            .Select(t => t.Id)
            .ToListAsync(ct);
        if (orphanTableIds.Count > 0)
        {
            await db.StructuredTableRows
                .Where(r => orphanTableIds.Contains(r.TableId))
                .ExecuteDeleteAsync(ct);
            await db.StructuredTables
                .Where(t => orphanTableIds.Contains(t.Id))
                .ExecuteDeleteAsync(ct);
        }

        // NET-07: one save assigns all new-table Ids and persists the existing-table updates.
        await db.SaveChangesAsync(ct);

        // Resolve canonical-id -> table PK (new entities now have Ids populated).
        var tableIdByCanonical = new Dictionary<string, long>();
        foreach (var (source, entity) in newTables)
            tableIdByCanonical[source.Id] = entity.Id;

        var rowCount = 0;
        foreach (var table in file.Tables)
        {
            var tableId = tableIdByCanonical.TryGetValue(table.Id, out var id)
                ? id
                : await db.StructuredTables
                    .Where(t => t.CanonicalId == table.Id)
                    .Select(t => t.Id)
                    .FirstAsync(ct);

            // Delete existing rows then re-insert (idempotent).
            await db.StructuredTableRows
                .Where(r => r.TableId == tableId)
                .ExecuteDeleteAsync(ct);

            for (var i = 0; i < table.Rows.Count; i++)
            {
                db.StructuredTableRows.Add(new StructuredTableRow
                {
                    TableId = tableId,
                    RowIndex = i,
                    CellsJson = JsonSerializer.Serialize(table.Rows[i].Cells),
                });
                rowCount++;
            }
        }

        // NET-07: one save for every row across every table.
        await db.SaveChangesAsync(ct);
        var tableCount = file.Tables.Count;

        // Choice-sets: upsert all, no per-item save (NET-07).
        var currentChoiceSetIds = new HashSet<string>();
        foreach (var cs in file.ChoiceSets)
        {
            currentChoiceSetIds.Add(cs.Id);
            var existing = await db.ChoiceSetRows
                .FirstOrDefaultAsync(c => c.CanonicalId == cs.Id, ct);
            if (existing is null)
            {
                db.ChoiceSetRows.Add(new ChoiceSetRow
                {
                    CanonicalId = cs.Id,
                    Name = cs.Name,
                    OptionsJson = JsonSerializer.Serialize(cs.Options),
                });
            }
            else
            {
                existing.Name = cs.Name;
                existing.OptionsJson = JsonSerializer.Serialize(cs.Options);
            }
        }

        // COR-21: drop choice-sets for this book no longer in the file. ChoiceSetRow has no SourceBook
        // column, so scope by the canonical-id slug prefix (e.g. "phb14.") shared by all of a book's ids.
        var slug = file.Tables.Select(t => t.Id)
            .Concat(file.ChoiceSets.Select(c => c.Id))
            .Select(entityId => entityId.Split('.', 2)[0])
            .FirstOrDefault();
        if (slug is not null)
        {
            var prefix = slug + ".";
            await db.ChoiceSetRows
                .Where(c => c.CanonicalId.StartsWith(prefix) && !currentChoiceSetIds.Contains(c.CanonicalId))
                .ExecuteDeleteAsync(ct);
        }

        // NET-07: one save for all choice-set inserts/updates.
        await db.SaveChangesAsync(ct);

        var useCount = await ProjectFeatureUsesAsync(db, file, ct);
        var weightCount = await ProjectItemWeightsAsync(db, file, ct);
        await ProjectStartingEquipmentAsync(db, file, ct);
        await ProjectTreasureTablesAsync(db, file, ct);
        var chargeCount = await ProjectItemChargesAsync(db, file, ct);
        var bonusCount = await ProjectBastionBonusesAsync(db, file, ct);

        foreach (var invalidator in invalidators ?? []) invalidator.Invalidate();
        return (tableCount, rowCount, file.ChoiceSets.Count, useCount, weightCount, file.StartingEquipment.Count, chargeCount,
            bonusCount);
    }

    /// <summary>One row per listed bonus of a facility of the book, in one save. The row's text is the book's own
    /// sentences.</summary>
    private static async Task<int> ProjectBastionBonusesAsync(AppDbContext db, CanonicalJsonFile file, CancellationToken ct)
    {
        var book = file.Book.SourceBook;
        var existing = (await db.BastionBonuses.Where(b => b.SourceBook == book).ToListAsync(ct))
            .ToDictionary(b => b.Key, StringComparer.Ordinal);
        var entities = file.Entities.ToDictionary(e => e.Id, StringComparer.Ordinal);
        var count = 0;
        foreach (var bonus in file.BastionBonuses)
        {
            var entity = entities[bonus.EntityId];
            if (entity.Disposition == EntityDisposition.Declined) continue;
            if (!existing.Remove(bonus.Key, out var row))
            {
                row = new BastionBonusRow { SourceBook = book, Key = bonus.Key };
                db.BastionBonuses.Add(row);
            }
            row.Facility = entity.Name.Trim();
            row.Name = bonus.Name;
            row.When = bonus.When.ToString();
            row.Option = bonus.Option;
            row.Days = bonus.Days;
            row.Uses = bonus.Uses;
            row.EffectJson = JsonSerializer.Serialize(bonus);
            row.Text = string.Join(' ', bonus.Sentences);
            count++;
        }
        db.BastionBonuses.RemoveRange(existing.Values);
        await db.SaveChangesAsync(ct);
        return count;
    }

    /// <summary>The packages and the magic item guide of the book. Its rows are replaced in one save, so a reader never
    /// sees half of them.</summary>
    private static async Task ProjectStartingEquipmentAsync(AppDbContext db, CanonicalJsonFile file, CancellationToken ct)
    {
        var book = file.Book.SourceBook;
        var existing = (await db.StartingEquipment.Where(p => p.SourceBook == book).ToListAsync(ct))
            .ToDictionary(p => (p.EntityType, p.Name));
        var entities = file.Entities.ToDictionary(e => e.Id, StringComparer.Ordinal);
        foreach (var package in file.StartingEquipment)
        {
            var entity = entities[package.EntityId];
            var name = entity.Name.Trim();
            if (!existing.Remove((entity.Type, name), out var row))
            {
                row = new StartingEquipmentRow { SourceBook = book, EntityType = entity.Type, Name = name };
                db.StartingEquipment.Add(row);
            }
            row.Edition = file.Book.Edition;
            row.PackageJson = JsonSerializer.Serialize(package);
        }
        db.StartingEquipment.RemoveRange(existing.Values);

        db.MagicItemGuide.RemoveRange(await db.MagicItemGuide.Where(g => g.SourceBook == book).ToListAsync(ct));
        db.MagicItemGuide.AddRange(file.MagicItemGuide.Select(g => new MagicItemGuideRow
        {
            Edition = file.Book.Edition,
            SourceBook = book,
            FromLevel = g.FromLevel,
            ToLevel = g.ToLevel,
            Campaign = g.Campaign,
            Common = g.Common,
            Uncommon = g.Uncommon,
            Rare = g.Rare,
            VeryRare = g.VeryRare,
        }));
        await db.SaveChangesAsync(ct);
    }

    /// <summary>One row per treasure table of the book, in one save.</summary>
    private static async Task ProjectTreasureTablesAsync(AppDbContext db, CanonicalJsonFile file, CancellationToken ct)
    {
        var book = file.Book.SourceBook;
        var existing = (await db.TreasureTables.Where(t => t.SourceBook == book).ToListAsync(ct))
            .ToDictionary(t => t.Key, StringComparer.Ordinal);
        foreach (var table in file.TreasureTables)
        {
            if (!existing.Remove(table.Key, out var row))
            {
                row = new TreasureTableDbRow { SourceBook = book, Key = table.Key };
                db.TreasureTables.Add(row);
            }
            row.Edition = file.Book.Edition;
            row.TableJson = JsonSerializer.Serialize(table);
        }
        db.TreasureTables.RemoveRange(existing.Values);
        await db.SaveChangesAsync(ct);
    }

    /// <summary>One row per item name of the book: the best weight any of its entries or the list knows, else null.
    /// One save, like the uses.</summary>
    /// <summary>One row per charged item of the book, in one save.</summary>
    private static async Task<int> ProjectItemChargesAsync(AppDbContext db, CanonicalJsonFile file, CancellationToken ct)
    {
        var book = file.Book.SourceBook;
        var existing = (await db.ItemCharges.Where(c => c.SourceBook == book).ToListAsync(ct))
            .ToDictionary(c => c.Name, StringComparer.Ordinal);
        var entities = file.Entities.ToDictionary(e => e.Id, StringComparer.Ordinal);
        var count = 0;
        foreach (var charge in file.ItemCharges)
        {
            var entity = entities[charge.EntityId];
            if (entity.Disposition == EntityDisposition.Declined) continue;
            var name = entity.Name.Trim();
            if (!existing.Remove(name, out var row))
            {
                row = new ItemChargeRow { SourceBook = book, Name = name };
                db.ItemCharges.Add(row);
            }
            row.Edition = file.Book.Edition;
            row.RuleJson = JsonSerializer.Serialize(charge);
            row.NeedsAttunement = EquipmentCatalog.NeedsAttunement(entity.Fields);
            count++;
        }
        db.ItemCharges.RemoveRange(existing.Values);
        await db.SaveChangesAsync(ct);
        return count;
    }

    private static async Task<int> ProjectItemWeightsAsync(AppDbContext db, CanonicalJsonFile file, CancellationToken ct)
    {
        var listed = file.ItemWeights.ToDictionary(w => w.EntityId, StringComparer.Ordinal);
        var existing = (await db.ItemWeights.Where(w => w.SourceBook == file.Book.SourceBook).ToListAsync(ct))
            .ToDictionary(w => w.Name, StringComparer.Ordinal);
        var names = file.Entities
            .Where(e => e.Type is EntityType.Item or EntityType.Weapon or EntityType.Armor or EntityType.MagicItem
                && e.Disposition != EntityDisposition.Declined)
            .GroupBy(e => e.Name.Trim(), StringComparer.OrdinalIgnoreCase)
            .ToList();

        foreach (var name in names)
        {
            var best = name.Select(e => WeightOf(e, listed)).Where(w => w is not null)
                .OrderBy(w => w!.Value.Origin).FirstOrDefault();
            if (!existing.Remove(name.Key, out var row))
            {
                row = new ItemWeightRow { Name = name.Key, SourceBook = file.Book.SourceBook };
                db.ItemWeights.Add(row);
            }
            row.Edition = file.Book.Edition;
            row.Pounds = best?.Pounds;
            row.Origin = best?.Origin;
        }

        db.ItemWeights.RemoveRange(existing.Values);
        await db.SaveChangesAsync(ct);
        return names.Count;
    }

    private static (decimal Pounds, ItemWeightOrigin Origin)? WeightOf(
        EntityEnvelope entity, Dictionary<string, CanonicalItemWeight> listed)
    {
        if (entity.Fields.ValueKind == JsonValueKind.Object && entity.Fields.TryGetProperty("weight", out var own)
            && own.ValueKind == JsonValueKind.Number && own.TryGetDecimal(out var pounds) && pounds >= 0)
            return (pounds, ItemWeightOrigin.Entry);
        return listed.TryGetValue(entity.Id, out var entry) ? (entry.Pounds, entry.Origin) : null;
    }

    /// <summary>A use as the app reads it, its <c>Column</c> turned into numbers by level; null when the file has no
    /// table for it yet (project-tables not run): the entry waits, a number is never guessed.</summary>
    internal static FeatureUse? Resolve(CanonicalJsonFile file, EntityEnvelope entity, CanonicalFeatureUse source)
    {
        var use = source;
        if (source.Count?.Column is { } column)
        {
            if (FeatureUseColumns.ClassTable(file, entity) is not { } table
                || !FeatureUseColumns.TryByLevel(table, column, out var byLevel))
                return null;
            use = source with { Count = source.Count with { Column = null, ByLevel = byLevel } };
        }

        return new FeatureUse(use, entity.Type, entity.Name, FeatureUseColumns.ClassName(entity));
    }

    // One save, so a reader never sees the book's list half replaced.
    private static async Task<int> ProjectFeatureUsesAsync(AppDbContext db, CanonicalJsonFile file, CancellationToken ct)
    {
        var existing = await db.FeatureUses.Where(u => u.SourceBook == file.Book.SourceBook).ToListAsync(ct);
        var entities = file.Entities.ToDictionary(e => e.Id, StringComparer.Ordinal);
        var kept = new HashSet<FeatureUseRow>();
        foreach (var source in file.FeatureUses)
        {
            if (Resolve(file, entities[source.EntityId], source) is not { } resolved) continue;
            var use = resolved.Use;

            var row = existing.FirstOrDefault(u => u.Edition == file.Book.Edition && u.Key == use.Key);
            if (row is null)
            {
                row = new FeatureUseRow { Key = use.Key, Edition = file.Book.Edition };
                db.FeatureUses.Add(row);
            }
            row.EntityType = resolved.EntityType.ToString();
            row.EntityName = resolved.EntityName;
            row.SourceBook = file.Book.SourceBook;
            row.UseJson = JsonSerializer.Serialize(resolved, FeatureUseSource.Json);
            kept.Add(row);
        }

        db.FeatureUses.RemoveRange(existing.Where(u => !kept.Contains(u)));
        await db.SaveChangesAsync(ct);
        return kept.Count;
    }
}