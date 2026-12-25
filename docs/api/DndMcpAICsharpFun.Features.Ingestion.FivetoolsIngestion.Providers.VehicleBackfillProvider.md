# <a id="DndMcpAICsharpFun_Features_Ingestion_FivetoolsIngestion_Providers_VehicleBackfillProvider"></a> Class VehicleBackfillProvider

Namespace: [DndMcpAICsharpFun.Features.Ingestion.FivetoolsIngestion.Providers](DndMcpAICsharpFun.Features.Ingestion.FivetoolsIngestion.Providers.md)  
Assembly: DndMcpAICsharpFun.dll  

`IFivetoolsBackfillProvider` for `VehicleMount`. Reads
<code>vehicles.json</code>'s <code>"vehicle"</code> array (no filter — every vehicle/mount qualifies; the
sibling <code>"vehicleUpgrade"</code> array has no modeled `EntityType` and is out of
scope here) and projects the RAW <code>fields</code> shape the
`VehicleMountCanonicalTextRenderer` reads
(<code>vehicleType</code> + <code>entries</code>) — NOT a curated domain-record shape.

```csharp
public sealed class VehicleBackfillProvider : IFivetoolsBackfillProvider
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[VehicleBackfillProvider](DndMcpAICsharpFun.Features.Ingestion.FivetoolsIngestion.Providers.VehicleBackfillProvider.md)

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

### <a id="DndMcpAICsharpFun_Features_Ingestion_FivetoolsIngestion_Providers_VehicleBackfillProvider_Type"></a> Type

The canonical entity type this provider backfills (e.g. `Monster`).

```csharp
public EntityType Type { get; }
```

#### Property Value

 [EntityType](DndMcpAICsharpFun.Domain.Entities.EntityType.md)

## Methods

### <a id="DndMcpAICsharpFun_Features_Ingestion_FivetoolsIngestion_Providers_VehicleBackfillProvider_BuildEntity_System_String_System_String_System_String_System_Text_Json_JsonElement_"></a> BuildEntity\(string, string, string, JsonElement\)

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

### <a id="DndMcpAICsharpFun_Features_Ingestion_FivetoolsIngestion_Providers_VehicleBackfillProvider_EnumerateRoster_System_String_"></a> EnumerateRoster\(string\)

Raw 5etools vehicle records from vehicles.json's "vehicle" array (no filter).

```csharp
public IEnumerable<JsonElement> EnumerateRoster(string fivetoolsDir)
```

#### Parameters

`fivetoolsDir` [string](https://learn.microsoft.com/dotnet/api/system.string)

#### Returns

 [IEnumerable](https://learn.microsoft.com/dotnet/api/system.collections.generic.ienumerable\-1)<[JsonElement](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement)\>

