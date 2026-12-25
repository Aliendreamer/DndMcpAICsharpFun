# <a id="DndMcpAICsharpFun_Features_Ingestion_FivetoolsIngestion_IFivetoolsBackfillProvider"></a> Interface IFivetoolsBackfillProvider

Namespace: [DndMcpAICsharpFun.Features.Ingestion.FivetoolsIngestion](DndMcpAICsharpFun.Features.Ingestion.FivetoolsIngestion.md)  
Assembly: DndMcpAICsharpFun.dll  

Per-entity-type seam for the generic `EntityBackfillService`: supplies the roster of
qualifying 5etools elements for a type and builds a backfill `EntityEnvelope` for a
roster gap. The engine reads <code>name</code>/<code>source</code> off each `JsonElement` itself;
implementations only need to enumerate and build.

```csharp
public interface IFivetoolsBackfillProvider
```

## Properties

### <a id="DndMcpAICsharpFun_Features_Ingestion_FivetoolsIngestion_IFivetoolsBackfillProvider_Type"></a> Type

The canonical entity type this provider backfills (e.g. `Monster`).

```csharp
EntityType Type { get; }
```

#### Property Value

 [EntityType](DndMcpAICsharpFun.Domain.Entities.EntityType.md)

## Methods

### <a id="DndMcpAICsharpFun_Features_Ingestion_FivetoolsIngestion_IFivetoolsBackfillProvider_BuildEntity_System_String_System_String_System_String_System_Text_Json_JsonElement_"></a> BuildEntity\(string, string, string, JsonElement\)

Builds a backfill EntityEnvelope for a roster gap: curated *Fields projection,
dataSource "5etools-backfill", Disposition Accepted, id/edition from the book key.

```csharp
EntityEnvelope BuildEntity(string sourceKey, string edition, string name, JsonElement element)
```

#### Parameters

`sourceKey` [string](https://learn.microsoft.com/dotnet/api/system.string)

`edition` [string](https://learn.microsoft.com/dotnet/api/system.string)

`name` [string](https://learn.microsoft.com/dotnet/api/system.string)

`element` [JsonElement](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement)

#### Returns

 [EntityEnvelope](DndMcpAICsharpFun.Domain.Entities.EntityEnvelope.md)

### <a id="DndMcpAICsharpFun_Features_Ingestion_FivetoolsIngestion_IFivetoolsBackfillProvider_EnumerateRoster_System_String_"></a> EnumerateRoster\(string\)

Every QUALIFYING 5etools element of this type across all sources (all bestiary/spell files,
or the single global file). MagicItem applies the rarity filter here. Name/source are read by the engine.

```csharp
IEnumerable<JsonElement> EnumerateRoster(string fivetoolsDir)
```

#### Parameters

`fivetoolsDir` [string](https://learn.microsoft.com/dotnet/api/system.string)

#### Returns

 [IEnumerable](https://learn.microsoft.com/dotnet/api/system.collections.generic.ienumerable\-1)<[JsonElement](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement)\>

