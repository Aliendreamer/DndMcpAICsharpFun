# <a id="DndMcpAICsharpFun_Features_Ingestion_EntityExtraction_EntitySchemaProvider"></a> Class EntitySchemaProvider

Namespace: [DndMcpAICsharpFun.Features.Ingestion.EntityExtraction](DndMcpAICsharpFun.Features.Ingestion.EntityExtraction.md)  
Assembly: DndMcpAICsharpFun.dll  

Loads per-entity-type JSON schemas from disk.

```csharp
public sealed class EntitySchemaProvider
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[EntitySchemaProvider](DndMcpAICsharpFun.Features.Ingestion.EntityExtraction.EntitySchemaProvider.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Ingestion_EntityExtraction_EntitySchemaProvider__ctor_Microsoft_Extensions_Options_IOptions_DndMcpAICsharpFun_Features_Ingestion_EntityExtraction_EntityExtractionOptions__Microsoft_Extensions_Logging_ILogger_DndMcpAICsharpFun_Features_Ingestion_EntityExtraction_EntitySchemaProvider__"></a> EntitySchemaProvider\(IOptions<EntityExtractionOptions\>, ILogger<EntitySchemaProvider\>\)

Loads per-entity-type JSON schemas from disk.

```csharp
public EntitySchemaProvider(IOptions<EntityExtractionOptions> options, ILogger<EntitySchemaProvider> logger)
```

#### Parameters

`options` [IOptions](https://learn.microsoft.com/dotnet/api/microsoft.extensions.options.ioptions\-1)<[EntityExtractionOptions](DndMcpAICsharpFun.Features.Ingestion.EntityExtraction.EntityExtractionOptions.md)\>

`logger` [ILogger](https://learn.microsoft.com/dotnet/api/microsoft.extensions.logging.ilogger\-1)<[EntitySchemaProvider](DndMcpAICsharpFun.Features.Ingestion.EntityExtraction.EntitySchemaProvider.md)\>

## Methods

### <a id="DndMcpAICsharpFun_Features_Ingestion_EntityExtraction_EntitySchemaProvider_LoadSchemas"></a> LoadSchemas\(\)

```csharp
public Dictionary<EntityType, JsonElement> LoadSchemas()
```

#### Returns

 [Dictionary](https://learn.microsoft.com/dotnet/api/system.collections.generic.dictionary\-2)<[EntityType](DndMcpAICsharpFun.Domain.Entities.EntityType.md), [JsonElement](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement)\>

