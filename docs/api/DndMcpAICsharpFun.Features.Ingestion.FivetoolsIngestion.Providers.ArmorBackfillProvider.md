# <a id="DndMcpAICsharpFun_Features_Ingestion_FivetoolsIngestion_Providers_ArmorBackfillProvider"></a> Class ArmorBackfillProvider

Namespace: [DndMcpAICsharpFun.Features.Ingestion.FivetoolsIngestion.Providers](DndMcpAICsharpFun.Features.Ingestion.FivetoolsIngestion.Providers.md)  
Assembly: DndMcpAICsharpFun.dll  

`IFivetoolsBackfillProvider` for `Armor` — the armor
partition of the base-item split (see `BaseItemPartition`): every mundane
items-base.json/items.json element whose <code>"type"</code> code (source suffix stripped) is
LA/MA/HA/S. Projects the RAW <code>fields</code> shape the
`ArmorCanonicalTextRenderer` reads (<code>type</code> +
<code>ac</code> + <code>entries</code>) — NOT a curated domain-record shape.

```csharp
public sealed class ArmorBackfillProvider : IFivetoolsBackfillProvider
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[ArmorBackfillProvider](DndMcpAICsharpFun.Features.Ingestion.FivetoolsIngestion.Providers.ArmorBackfillProvider.md)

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

### <a id="DndMcpAICsharpFun_Features_Ingestion_FivetoolsIngestion_Providers_ArmorBackfillProvider_Type"></a> Type

The canonical entity type this provider backfills (e.g. `Monster`).

```csharp
public EntityType Type { get; }
```

#### Property Value

 [EntityType](DndMcpAICsharpFun.Domain.Entities.EntityType.md)

## Methods

### <a id="DndMcpAICsharpFun_Features_Ingestion_FivetoolsIngestion_Providers_ArmorBackfillProvider_BuildEntity_System_String_System_String_System_String_System_Text_Json_JsonElement_"></a> BuildEntity\(string, string, string, JsonElement\)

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

### <a id="DndMcpAICsharpFun_Features_Ingestion_FivetoolsIngestion_Providers_ArmorBackfillProvider_EnumerateRoster_System_String_"></a> EnumerateRoster\(string\)

Every QUALIFYING 5etools element of this type across all sources (all bestiary/spell files,
or the single global file). MagicItem applies the rarity filter here. Name/source are read by the engine.

```csharp
public IEnumerable<JsonElement> EnumerateRoster(string fivetoolsDir)
```

#### Parameters

`fivetoolsDir` [string](https://learn.microsoft.com/dotnet/api/system.string)

#### Returns

 [IEnumerable](https://learn.microsoft.com/dotnet/api/system.collections.generic.ienumerable\-1)<[JsonElement](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement)\>

