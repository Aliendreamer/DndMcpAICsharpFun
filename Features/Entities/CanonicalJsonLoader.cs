using System.Collections.Concurrent;
using System.Globalization;
using System.Text.Json;

using DndMcpAICsharpFun.Domain.Entities;
using DndMcpAICsharpFun.Features.Dice;
using DndMcpAICsharpFun.Features.LevelUp;

namespace DndMcpAICsharpFun.Features.Entities;

public sealed class CanonicalJsonSchemaException(string message) : Exception(message);

public sealed class CanonicalJsonLoader
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web)
    {
        Converters = { new System.Text.Json.Serialization.JsonStringEnumConverter() },
    };

    // Canonical JSON files run 2-3.5 MB and are re-parsed on every admin-path call; writers use an
    // atomic tmp+rename so the file's mtime changes on every real write, making it a safe cache-validity
    // key (audit P3). Keyed by Path.GetFullPath(path) (see NormalizePathKey) — NOT the raw path
    // string — so a LoadAsync and a later WriteAsync/Invalidate for the same file always agree on
    // the cache key even if the two callers spelled the path differently (e.g. one with a "./"
    // relative segment). A raw-string key previously let such spelling differences make
    // Invalidate silently miss the entry it needed to evict.
    //
    // On a WSL2 bind mount, File.GetLastWriteTimeUtc can return a STALE mtime immediately after a
    // real write, so a rapid load-modify-write sequence on the same path could serve a stale cached
    // instance on the next load and silently clobber the previous write's changes. Two independent
    // defenses close this: (1) the cache key also requires the file LENGTH to match — an append/edit
    // almost always changes length even when the reported mtime doesn't; (2) CanonicalJsonWriter.
    // WriteAsync calls Invalidate(path) after every successful write, unconditionally evicting the
    // entry regardless of what the FS reports for mtime/length. The cache is `static` (shared across
    // all CanonicalJsonLoader instances in the process), so Invalidate is a static method usable by
    // any caller without needing the same loader instance injected.
    private static readonly ConcurrentDictionary<string, (DateTime MtimeUtc, long Length, CanonicalJsonFile File)> Cache = new();

    /// <summary>
    /// Evicts the cache entry for <paramref name="path"/>, if any, forcing the next
    /// <see cref="LoadAsync"/> call for that path to re-read from disk. Call this after writing to
    /// <paramref name="path"/> — read-after-write consistency must not depend on the filesystem's
    /// mtime granularity (see class remarks).
    /// </summary>
    public static void Invalidate(string path) => Cache.TryRemove(NormalizePathKey(path), out _);

    // Cache key normalization (COR-cache-key-gap): callers are NOT guaranteed to pass byte-identical
    // path strings between a LoadAsync and a later WriteAsync/Invalidate for the SAME file (e.g. one
    // caller's path carries a "./" or other relative segment). Path.GetFullPath resolves such
    // differences to the same canonical absolute string, so the cache key and the eviction key
    // always match for the same underlying file regardless of how the path was spelled.
    private static string NormalizePathKey(string path) => Path.GetFullPath(path);

    public async Task<CanonicalJsonFile> LoadAsync(string path, CancellationToken ct)
    {
        var cacheKey = NormalizePathKey(path);
        var mtimeUtc = File.GetLastWriteTimeUtc(path);
        var length = new FileInfo(path).Length;
        if (Cache.TryGetValue(cacheKey, out var cached) && cached.MtimeUtc == mtimeUtc && cached.Length == length)
            return cached.File;

        await using var stream = File.OpenRead(path);
        var file = await JsonSerializer.DeserializeAsync<CanonicalJsonFile>(stream, JsonOptions, ct)
                   ?? throw new CanonicalJsonSchemaException($"Failed to deserialise canonical JSON at {path}");

        if (!CanonicalJsonSchema.SupportedVersions.Contains(file.SchemaVersion))
            throw new CanonicalJsonSchemaException(
                $"Unsupported schemaVersion '{file.SchemaVersion}' (expected one of {string.Join(", ", CanonicalJsonSchema.SupportedVersions)}) in {path}");

        var seen = new HashSet<string>(StringComparer.Ordinal);
        foreach (var e in file.Entities)
        {
            if (string.IsNullOrEmpty(e.Id))
                throw new CanonicalJsonSchemaException($"Entity with empty id in {path}");
            if (!seen.Add(e.Id))
                throw new CanonicalJsonSchemaException($"duplicate id '{e.Id}' in {path}");
        }

        var seenTables = new HashSet<string>(StringComparer.Ordinal);
        foreach (var t in file.Tables)
        {
            if (string.IsNullOrEmpty(t.Id))
                throw new CanonicalJsonSchemaException($"Table with empty id in {path}");
            if (!seenTables.Add(t.Id))
                throw new CanonicalJsonSchemaException($"duplicate table id '{t.Id}' in {path}");
        }

        var seenChoiceSets = new HashSet<string>(StringComparer.Ordinal);
        foreach (var cs in file.ChoiceSets)
        {
            if (string.IsNullOrEmpty(cs.Id))
                throw new CanonicalJsonSchemaException($"ChoiceSet with empty id in {path}");
            if (!seenChoiceSets.Add(cs.Id))
                throw new CanonicalJsonSchemaException($"duplicate choiceSet id '{cs.Id}' in {path}");
            foreach (var opt in cs.Options)
            {
                if (!seenTables.Contains(opt.TableId))
                    throw new CanonicalJsonSchemaException(
                        $"ChoiceOption key '{opt.Key}' in choiceSet '{cs.Id}' references unknown tableId '{opt.TableId}' in {path}");
            }
        }

        CheckFeatureUses(file, path);
        CheckItemWeights(file, path);
        CheckItemCharges(file, path);
        CheckStartingEquipment(file, path);
        CheckMagicItemGuide(file, path);
        CheckTreasureTables(file, path);
        CheckBastionBonuses(file, path);

        var promoted = file.Entities.Select(PromoteKeywords).ToList();
        var result = file with { Entities = promoted };
        Cache[cacheKey] = (mtimeUtc, length, result);
        return result;
    }

    private static readonly string[] Abilities = ["str", "dex", "con", "int", "wis", "cha"];

    // A wrong number is worse than none: an entry the app couldn't count right refuses the whole file.
    private static void CheckFeatureUses(CanonicalJsonFile file, string path)
    {
        if (file.FeatureUses.Count == 0) return;

        var keys = new HashSet<string>(StringComparer.Ordinal);
        foreach (var use in file.FeatureUses)
        {
            if (string.IsNullOrWhiteSpace(use.Key))
                throw new CanonicalJsonSchemaException($"Feature use with empty key in {path}");
            if (!keys.Add(use.Key))
                throw new CanonicalJsonSchemaException($"duplicate feature use key '{use.Key}' in {path}");
        }

        var entities = file.Entities.ToDictionary(e => e.Id, StringComparer.Ordinal);
        foreach (var use in file.FeatureUses)
        {
            CanonicalJsonSchemaException Refused(string why) => new($"Feature use '{use.Key}' {why} in {path}");

            if (use.EntityId is null || !entities.TryGetValue(use.EntityId, out var entity))
                throw Refused($"names the unknown entityId '{use.EntityId}'");
            if (use.Sentences is not { Count: > 0 } || use.Sentences.Any(string.IsNullOrWhiteSpace))
                throw Refused("has no sentence");
            if (use.Kind == FeatureUseKind.Change && (use.Changes is null || !keys.Contains(use.Changes)))
                throw Refused($"changes the unknown key '{use.Changes}'");
            if (use.RecoversHalfLevelOf is { } back && !keys.Contains(back))
                throw Refused($"gives back to the unknown key '{back}'");
            if (use.Kind == FeatureUseKind.Counter && use.Count is null)
                throw Refused("is a counter without a count");
            if (use.Count?.Ability is { } ability && !Abilities.Contains(ability, StringComparer.OrdinalIgnoreCase))
                throw Refused($"names the unknown ability '{ability}'");
            if (use.Count?.Column is { } column)
            {
                var table = FeatureUseColumns.ClassTable(file, entity);
                // A file with no tables at all is one just re-extracted: project-tables adds them afterwards.
                if (table is null ? file.Tables.Count > 0 : !FeatureUseColumns.TryByLevel(table, column, out _))
                    throw Refused($"needs the column '{column}', which its class's level table lacks or fills with no number");
            }
        }
    }

    private static void CheckItemWeights(CanonicalJsonFile file, string path)
    {
        if (file.ItemWeights.Count == 0) return;

        var entities = file.Entities.Select(e => e.Id).ToHashSet(StringComparer.Ordinal);
        var seen = new HashSet<string>(StringComparer.Ordinal);
        foreach (var weight in file.ItemWeights)
        {
            CanonicalJsonSchemaException Refused(string why) => new($"Item weight of '{weight.EntityId}' {why} in {path}");

            if (weight.EntityId is null || !entities.Contains(weight.EntityId))
                throw Refused("names an unknown entity");
            if (!seen.Add(weight.EntityId))
                throw Refused("is there twice");
            if (weight.Pounds < 0)
                throw Refused("is negative");
            // Entry is also what a missing origin reads as.
            if (weight.Origin == ItemWeightOrigin.Entry)
                throw Refused("has no origin, or the origin Entry");
            if (weight.Origin == ItemWeightOrigin.BookText && string.IsNullOrWhiteSpace(weight.Sentence))
                throw Refused("comes from the book's text and has no sentence");
        }
    }

    private static void CheckItemCharges(CanonicalJsonFile file, string path)
    {
        if (file.ItemCharges.Count == 0) return;

        var entities = file.Entities.ToDictionary(e => e.Id, e => e.Name.Trim(), StringComparer.Ordinal);
        var seen = new HashSet<string>(StringComparer.Ordinal);
        // The rule table has one row per item name of a book.
        var names = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach (var item in file.ItemCharges)
        {
            CanonicalJsonSchemaException Refused(string why) => new($"Item charges of '{item.EntityId}' {why} in {path}");

            if (item.EntityId is null || !entities.TryGetValue(item.EntityId, out var name))
                throw Refused("name an unknown entity");
            if (!seen.Add(item.EntityId) || !names.Add(name))
                throw Refused("are there twice");
            if (item.Charges < 1)
                throw Refused("are fewer than one");
            if (item.Sentences is not { Count: > 0 } || item.Sentences.Any(string.IsNullOrWhiteSpace))
                throw Refused("have no sentence");
            if (item.Regain is { } regain && regain != CanonicalItemCharge.All && !IsDice(regain)
                && !(int.TryParse(regain, NumberStyles.None, CultureInfo.InvariantCulture, out var number) && number > 0))
                throw Refused($"give back '{regain}', which is not dice, \"{CanonicalItemCharge.All}\" or a number");
            if (item.Regain is null != item.When is null)
                throw Refused("give back without saying when, or say when without giving back");
            if (item.LastCharge is not { } last) continue;

            if (last.Die is not (null or 20))
                throw Refused("roll a die that is not a d20 at the last charge");
            if (last.Outcomes is not { Count: > 0 })
                throw Refused("have a last charge without an outcome");
            foreach (var outcome in last.Outcomes)
            {
                if (last.Die is null ? outcome.On is not null : outcome.On is not (1 or 20))
                    throw Refused("have an outcome whose face does not fit the die");
                if (outcome.Result == ChargeOutcome.Regains && (outcome.Regain is null || !IsDice(outcome.Regain)))
                    throw Refused("regain at the last charge without dice");
                if (outcome.Result == ChargeOutcome.Regains && last.Die is null)
                    throw Refused("regain at the last charge without a die to roll");
            }
        }
    }

    private static bool IsDice(string text) => DiceExpression.TryParseCharge(text, out _);

    private static void CheckBastionBonuses(CanonicalJsonFile file, string path)
    {
        if (file.BastionBonuses.Count == 0) return;

        var entities = file.Entities.ToDictionary(e => e.Id, e => e.Type, StringComparer.Ordinal);
        // A hero's boon names its bonus by the key.
        var keys = new HashSet<string>(StringComparer.Ordinal);
        foreach (var bonus in file.BastionBonuses)
        {
            CanonicalJsonSchemaException Refused(string why) => new(
                $"Bastion bonus '{bonus.Key}' of '{bonus.EntityId}' {why} in {path}");

            if (bonus.EntityId is null || !entities.TryGetValue(bonus.EntityId, out var type)
                || type != EntityType.BastionFacility)
                throw Refused("names no Bastion facility");
            if (string.IsNullOrWhiteSpace(bonus.Key) || !keys.Add(bonus.Key))
                throw Refused("has no key, or one that is there twice");
            if (string.IsNullOrWhiteSpace(bonus.Name))
                throw Refused("has no name");
            if (bonus.Sentences is not { Count: > 0 } || bonus.Sentences.Any(string.IsNullOrWhiteSpace))
                throw Refused("has no sentence");
            if (bonus.Days is < 1 || bonus.Uses is < 1)
                throw Refused("lasts no day or has no use");
            if (!Enum.IsDefined(bonus.When) || bonus.Effect is null || !Enum.IsDefined(bonus.Effect.Kind))
                throw Refused("does not say when it is given or what it does");
            if (bonus.When == BonusWhen.Order == string.IsNullOrWhiteSpace(bonus.Option))
                throw Refused("has an option without being an order's, or is one without an option");
            if (bonus.OddRollOnly && bonus.When != BonusWhen.Order)
                throw Refused("asks for a roll that only an order makes");
            if (bonus.BackOnLongRest && bonus.Uses is null)
                throw Refused("comes back without anything to use");

            var effect = bonus.Effect;
            var picked = effect.Kind is BonusEffectKind.Saves or BonusEffectKind.Skill;
            // A rest asks nothing, so it cannot give what has to be picked.
            if (picked && bonus.When is BonusWhen.LongRest or BonusWhen.ShortRest)
                throw Refused("is given by a rest and would need picks");
            if (picked && (effect.Count is not >= 1 || effect.From is not { } from
                           || from.Distinct().Count() != from.Count || from.Count < effect.Count
                           || !from.All(pick => effect.Kind == BonusEffectKind.Saves
                               ? Enum.GetNames<Ability>().Contains(pick)
                               : RetrievalOriginData.AllSkills.Contains(pick))))
                throw Refused("picks from no list of abilities or skills");
            if (effect.Kind == BonusEffectKind.Spell && string.IsNullOrWhiteSpace(effect.Spell))
                throw Refused("names no spell");
            if (effect.Kind == BonusEffectKind.TempHp && effect.PerLevel is not >= 1)
                throw Refused("gives no temporary hit points");
            if (effect.Kind == BonusEffectKind.Slot
                && (effect.MaxSlotLevel is not (>= 1 and <= 9) || effect.Count != 1 || bonus.Uses is null))
                throw Refused("gives back no single slot of a level from 1 to 9");
        }
    }

    private static void CheckStartingEquipment(CanonicalJsonFile file, string path)
    {
        if (file.StartingEquipment.Count == 0) return;

        var entities = file.Entities.ToDictionary(e => e.Id, e => e.Type, StringComparer.Ordinal);
        var seen = new HashSet<string>(StringComparer.Ordinal);
        foreach (var package in file.StartingEquipment)
        {
            CanonicalJsonSchemaException Refused(string why) => new($"Starting equipment of '{package.EntityId}' {why} in {path}");

            if (package.EntityId is null || !entities.TryGetValue(package.EntityId, out var type))
                throw Refused("names an unknown entity");
            if (type is not (EntityType.Class or EntityType.Background))
                throw Refused("is neither a class nor a background");
            if (!seen.Add(package.EntityId))
                throw Refused("is there twice");
            if (package.Choices is not { Count: > 0 } choices || choices.Any(c => c.Options is not { Count: > 0 }))
                throw Refused("has a choice without an option");
            if (package.Gold is { } gold && (gold.Dice < 1 || gold.Sides < 2 || gold.Times < 1))
                throw Refused("has gold that can't be rolled");
            foreach (var choice in choices)
            {
                // The page tells the options apart by their key.
                if (choice.Options.Count > 1
                    && (choice.Options.Any(o => string.IsNullOrWhiteSpace(o.Key))
                        || choice.Options.DistinctBy(o => o.Key).Count() != choice.Options.Count))
                    throw Refused("has options that can't be told apart");
                foreach (var option in choice.Options)
                {
                    if (option.Copper < 0)
                        throw Refused("has less than no coins");
                    if ((option.Items ?? []).Any(i => string.IsNullOrWhiteSpace(i.Name) || i.Quantity < 1))
                        throw Refused("has an item without a name or a number");
                    if ((option.Picks ?? []).Any(p =>
                            string.IsNullOrWhiteSpace(p.Label) || p.Count < 1 || p.From is not { Count: > 0 }))
                        throw Refused("has a pick with nothing to pick from");
                }
            }
        }
    }

    private static void CheckMagicItemGuide(CanonicalJsonFile file, string path)
    {
        if (file.MagicItemGuide.Count == 0) return;

        var entities = file.Entities.Select(e => e.Id).ToHashSet(StringComparer.Ordinal);
        foreach (var row in file.MagicItemGuide)
        {
            CanonicalJsonSchemaException Refused(string why) =>
                new($"Magic item guide for levels {row.FromLevel} to {row.ToLevel} {why} in {path}");

            if (row.EntityId is null || !entities.Contains(row.EntityId))
                throw Refused("names an unknown entity");
            if (row.FromLevel < 1 || row.ToLevel < row.FromLevel || row.ToLevel > 20)
                throw Refused("has levels that don't exist");
            if (row.Common < 0 || row.Uncommon < 0 || row.Rare < 0 || row.VeryRare < 0)
                throw Refused("has a negative number");
        }
    }

    // The dice a printed table can be rolled with: rows that end elsewhere have lost their last ones.
    private static readonly int[] TableDice = [4, 6, 8, 10, 12, 20, 100];

    private static void CheckTreasureTables(CanonicalJsonFile file, string path)
    {
        if (file.TreasureTables.Count == 0) return;

        var entities = file.Entities.Select(e => e.Id).ToHashSet(StringComparer.Ordinal);
        var keys = new HashSet<string>(StringComparer.Ordinal);
        foreach (var table in file.TreasureTables)
        {
            if (string.IsNullOrWhiteSpace(table.Key))
                throw new CanonicalJsonSchemaException($"Treasure table with empty key in {path}");
            if (!keys.Add(table.Key))
                throw new CanonicalJsonSchemaException($"duplicate treasure table '{table.Key}' in {path}");
        }

        foreach (var table in file.TreasureTables)
        {
            CanonicalJsonSchemaException Refused(string why) => new($"Treasure table '{table.Key}' {why} in {path}");

            void Check(TreasureDice? dice, bool money)
            {
                if (dice is null || dice.Count < 1 || dice.Size < 1 || dice.Times < 1 || dice.Minus < 0)
                    throw Refused("has dice that can't be rolled");
                if (money && dice.Coin is null)
                    throw Refused("has money of no kind of coin");
            }

            void CheckDraw(TreasureDraw draw)
            {
                if (draw.Table is null || !keys.Contains(draw.Table))
                    throw Refused($"draws from the unknown table '{draw.Table}'");
                Check(draw.Amount, money: false);
            }

            if (table.EntityId is null || !entities.Contains(table.EntityId))
                throw Refused($"names the unknown entityId '{table.EntityId}'");
            var banded = table.Kind is TreasureTableKind.Individual or TreasureTableKind.Hoard;
            if (banded && (table.FromCr is null or < 0 || table.ToCr < table.FromCr))
                throw Refused("has no band of challenge ratings");
            if (table.Kind is TreasureTableKind.Gemstones or TreasureTableKind.ArtObjects && table.Worth is null or < 1)
                throw Refused("does not say what its pieces are worth");
            foreach (var coin in table.Coins ?? []) Check(coin, money: true);
            if (table.Rows is not { Count: > 0 })
                throw Refused("has no rows");

            var next = 1;
            foreach (var row in table.Rows)
            {
                if (row.From != next || row.To < row.From)
                    throw Refused($"has a gap or an overlap at {next}");
                next = row.To + 1;

                foreach (var coin in row.Coins ?? []) Check(coin, money: true);
                if (row.Valuables is { } valuables) CheckDraw(valuables);
                foreach (var draw in row.Items ?? []) CheckDraw(draw);
                if (table.Kind == TreasureTableKind.Individual && row.Coins is not { Count: > 0 })
                    throw Refused("has a row without coins");
                if (table.Kind is TreasureTableKind.Gemstones or TreasureTableKind.ArtObjects or TreasureTableKind.MagicItems
                    && row.Rarity is null && (row.Names is not { Count: > 0 } || row.Names.Any(string.IsNullOrWhiteSpace)))
                    throw Refused("has a row with nothing to name");
            }
            if (!TableDice.Contains(next - 1))
                throw Refused($"ends at {next - 1}, which no die has");
        }
    }

    // An entry's keywords are its own list, else the "keywords" of its fields, with a monster's trait tags added.
    private static EntityEnvelope PromoteKeywords(EntityEnvelope entity)
    {
        if (entity.Fields.ValueKind != JsonValueKind.Object) return entity;
        IEnumerable<string> own = entity.Keywords;
        if (entity.Keywords.Count == 0 && entity.Fields.TryGetProperty("keywords", out var kws) && kws.ValueKind == JsonValueKind.Array)
            own = kws.EnumerateArray().Where(e => e.ValueKind == JsonValueKind.String).Select(e => e.GetString()!);
        var keywords = own.Union(EntityTags.TraitTags(entity.Type, entity.Fields), StringComparer.OrdinalIgnoreCase).ToList();
        return keywords.Count > entity.Keywords.Count ? entity with { Keywords = keywords } : entity;
    }

    public TFields DeserialiseFields<TFields>(EntityEnvelope envelope)
    {
        return envelope.Fields.Deserialize<TFields>(JsonOptions)
               ?? throw new CanonicalJsonSchemaException(
                   $"Failed to deserialise fields for entity {envelope.Id} as {typeof(TFields).Name}");
    }
}