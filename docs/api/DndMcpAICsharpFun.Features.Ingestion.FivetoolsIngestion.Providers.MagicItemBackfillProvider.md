# <a id="DndMcpAICsharpFun_Features_Ingestion_FivetoolsIngestion_Providers_MagicItemBackfillProvider"></a> Class MagicItemBackfillProvider

Namespace: [DndMcpAICsharpFun.Features.Ingestion.FivetoolsIngestion.Providers](DndMcpAICsharpFun.Features.Ingestion.FivetoolsIngestion.Providers.md)  
Assembly: DndMcpAICsharpFun.dll  

`IFivetoolsBackfillProvider` for `MagicItem`. Reads
<code>items.json</code>'s <code>"item"</code> array, filtering out mundane items (rarity absent or
<code>"none"</code>), and projects the RAW <code>fields</code> shape the
`MagicItemCanonicalTextRenderer` reads
(<code>rarity</code>/<code>type</code>/<code>reqAttune</code> + <code>entries</code>) — NOT a curated domain-record
shape.

```csharp
public sealed class MagicItemBackfillProvider : IFivetoolsBackfillProvider
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[MagicItemBackfillProvider](DndMcpAICsharpFun.Features.Ingestion.FivetoolsIngestion.Providers.MagicItemBackfillProvider.md)

#### Implements

[IFivetoolsBackfillProvider](DndMcpAICsharpFun.Features.Ingestion.FivetoolsIngestion.IFivetoolsBackfillProvider.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Properties

### <a id="DndMcpAICsharpFun_Features_Ingestion_FivetoolsIngestion_Providers_MagicItemBackfillProvider_Type"></a> Type

The canonical entity type this provider backfills (e.g. `Monster`).

```csharp
public EntityType Type { get; }
```

#### Property Value

 [EntityType](DndMcpAICsharpFun.Domain.Entities.EntityType.md)

## Methods

### <a id="DndMcpAICsharpFun_Features_Ingestion_FivetoolsIngestion_Providers_MagicItemBackfillProvider_BuildEntity_System_String_System_String_System_String_System_Text_Json_JsonElement_"></a> BuildEntity\(string, string, string, JsonElement\)

Builds a backfill EntityEnvelope for a roster gap: curated *Fields projection,
dataSource "5etools-backfill", Disposition Accepted, id/edition from the book key.

```csharp
public EntityEnvelope BuildEntity(string sourceKey, string edition, string name, JsonElement element)
```

#### Parameters

`sourceKey` [string](https://learn.microsoft.com/dotnet/api/system.string)

`edition` [string](https://learn.microsoft.com/dotnet/api/system.string)

`name` [string](https://learn.microsoft.com/dotnet/api/system.string)

`element` [JsonElement](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement)

#### Returns

 [EntityEnvelope](DndMcpAICsharpFun.Domain.Entities.EntityEnvelope.md)

### <a id="DndMcpAICsharpFun_Features_Ingestion_FivetoolsIngestion_Providers_MagicItemBackfillProvider_EnumerateRoster_System_String_"></a> EnumerateRoster\(string\)

Raw 5etools item records from items.json's "item" array, PLUS synthetic templated
+N variants expanded from magicvariants.json against the items-base.json base-item pool (see
`MagicVariantExpander`) — both filtered to magic items only (rarity present and
not "none" — this is the magic-item filter).

```csharp
public IEnumerable<JsonElement> EnumerateRoster(string fivetoolsDir)
```

#### Parameters

`fivetoolsDir` [string](https://learn.microsoft.com/dotnet/api/system.string)

#### Returns

 [IEnumerable](https://learn.microsoft.com/dotnet/api/system.collections.generic.ienumerable\-1)<[JsonElement](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement)\>

