# <a id="DndMcpAICsharpFun_Features_Ingestion_FivetoolsIngestion_Mappers_FivetoolsMonsterMapper"></a> Class FivetoolsMonsterMapper

Namespace: [DndMcpAICsharpFun.Features.Ingestion.FivetoolsIngestion.Mappers](DndMcpAICsharpFun.Features.Ingestion.FivetoolsIngestion.Mappers.md)  
Assembly: DndMcpAICsharpFun.dll  

```csharp
public sealed class FivetoolsMonsterMapper : FivetoolsMapperBase, IFivetoolsEntityMapper
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[FivetoolsMapperBase](DndMcpAICsharpFun.Features.Ingestion.FivetoolsIngestion.FivetoolsMapperBase.md) ← 
[FivetoolsMonsterMapper](DndMcpAICsharpFun.Features.Ingestion.FivetoolsIngestion.Mappers.FivetoolsMonsterMapper.md)

#### Implements

[IFivetoolsEntityMapper](DndMcpAICsharpFun.Features.Ingestion.FivetoolsIngestion.IFivetoolsEntityMapper.md)

#### Inherited Members

[FivetoolsMapperBase.Map\(JsonElement\)](DndMcpAICsharpFun.Features.Ingestion.FivetoolsIngestion.FivetoolsMapperBase.md\#DndMcpAICsharpFun\_Features\_Ingestion\_FivetoolsIngestion\_FivetoolsMapperBase\_Map\_System\_Text\_Json\_JsonElement\_), 
[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Properties

### <a id="DndMcpAICsharpFun_Features_Ingestion_FivetoolsIngestion_Mappers_FivetoolsMonsterMapper_EntityType"></a> EntityType

```csharp
protected override EntityType EntityType { get; }
```

#### Property Value

 [EntityType](DndMcpAICsharpFun.Domain.Entities.EntityType.md)

## Methods

### <a id="DndMcpAICsharpFun_Features_Ingestion_FivetoolsIngestion_Mappers_FivetoolsMonsterMapper_GetKeywords_System_Text_Json_JsonElement_"></a> GetKeywords\(JsonElement\)

```csharp
protected override IReadOnlyList<string> GetKeywords(JsonElement entry)
```

#### Parameters

`entry` [JsonElement](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement)

#### Returns

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>

