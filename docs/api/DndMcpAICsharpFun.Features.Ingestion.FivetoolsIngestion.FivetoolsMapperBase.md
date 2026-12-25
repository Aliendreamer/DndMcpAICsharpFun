# <a id="DndMcpAICsharpFun_Features_Ingestion_FivetoolsIngestion_FivetoolsMapperBase"></a> Class FivetoolsMapperBase

Namespace: [DndMcpAICsharpFun.Features.Ingestion.FivetoolsIngestion](DndMcpAICsharpFun.Features.Ingestion.FivetoolsIngestion.md)  
Assembly: DndMcpAICsharpFun.dll  

```csharp
public abstract class FivetoolsMapperBase : IFivetoolsEntityMapper
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[FivetoolsMapperBase](DndMcpAICsharpFun.Features.Ingestion.FivetoolsIngestion.FivetoolsMapperBase.md)

#### Derived

[FivetoolsArmorMapper](DndMcpAICsharpFun.Features.Ingestion.FivetoolsIngestion.Mappers.FivetoolsArmorMapper.md), 
[FivetoolsBackgroundMapper](DndMcpAICsharpFun.Features.Ingestion.FivetoolsIngestion.Mappers.FivetoolsBackgroundMapper.md), 
[FivetoolsClassMapper](DndMcpAICsharpFun.Features.Ingestion.FivetoolsIngestion.Mappers.FivetoolsClassMapper.md), 
[FivetoolsConditionMapper](DndMcpAICsharpFun.Features.Ingestion.FivetoolsIngestion.Mappers.FivetoolsConditionMapper.md), 
[FivetoolsDiseasePoisonMapper](DndMcpAICsharpFun.Features.Ingestion.FivetoolsIngestion.Mappers.FivetoolsDiseasePoisonMapper.md), 
[FivetoolsFeatMapper](DndMcpAICsharpFun.Features.Ingestion.FivetoolsIngestion.Mappers.FivetoolsFeatMapper.md), 
[FivetoolsGodMapper](DndMcpAICsharpFun.Features.Ingestion.FivetoolsIngestion.Mappers.FivetoolsGodMapper.md), 
[FivetoolsItemMapper](DndMcpAICsharpFun.Features.Ingestion.FivetoolsIngestion.Mappers.FivetoolsItemMapper.md), 
[FivetoolsMagicItemMapper](DndMcpAICsharpFun.Features.Ingestion.FivetoolsIngestion.Mappers.FivetoolsMagicItemMapper.md), 
[FivetoolsMonsterMapper](DndMcpAICsharpFun.Features.Ingestion.FivetoolsIngestion.Mappers.FivetoolsMonsterMapper.md), 
[FivetoolsRaceMapper](DndMcpAICsharpFun.Features.Ingestion.FivetoolsIngestion.Mappers.FivetoolsRaceMapper.md), 
[FivetoolsRuleMapper](DndMcpAICsharpFun.Features.Ingestion.FivetoolsIngestion.Mappers.FivetoolsRuleMapper.md), 
[FivetoolsSpellMapper](DndMcpAICsharpFun.Features.Ingestion.FivetoolsIngestion.Mappers.FivetoolsSpellMapper.md), 
[FivetoolsSubclassMapper](DndMcpAICsharpFun.Features.Ingestion.FivetoolsIngestion.Mappers.FivetoolsSubclassMapper.md), 
[FivetoolsSubraceMapper](DndMcpAICsharpFun.Features.Ingestion.FivetoolsIngestion.Mappers.FivetoolsSubraceMapper.md), 
[FivetoolsTrapMapper](DndMcpAICsharpFun.Features.Ingestion.FivetoolsIngestion.Mappers.FivetoolsTrapMapper.md), 
[FivetoolsVehicleMapper](DndMcpAICsharpFun.Features.Ingestion.FivetoolsIngestion.Mappers.FivetoolsVehicleMapper.md), 
[FivetoolsWeaponMapper](DndMcpAICsharpFun.Features.Ingestion.FivetoolsIngestion.Mappers.FivetoolsWeaponMapper.md)

#### Implements

[IFivetoolsEntityMapper](DndMcpAICsharpFun.Features.Ingestion.FivetoolsIngestion.IFivetoolsEntityMapper.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.MemberwiseClone\(\)](https://learn.microsoft.com/dotnet/api/system.object.memberwiseclone), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Properties

### <a id="DndMcpAICsharpFun_Features_Ingestion_FivetoolsIngestion_FivetoolsMapperBase_EntityType"></a> EntityType

```csharp
protected abstract EntityType EntityType { get; }
```

#### Property Value

 [EntityType](DndMcpAICsharpFun.Domain.Entities.EntityType.md)

## Methods

### <a id="DndMcpAICsharpFun_Features_Ingestion_FivetoolsIngestion_FivetoolsMapperBase_BuildFields_System_Text_Json_JsonElement_"></a> BuildFields\(JsonElement\)

```csharp
protected virtual JsonElement BuildFields(JsonElement entry)
```

#### Parameters

`entry` [JsonElement](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement)

#### Returns

 [JsonElement](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement)

### <a id="DndMcpAICsharpFun_Features_Ingestion_FivetoolsIngestion_FivetoolsMapperBase_GetKeywords_System_Text_Json_JsonElement_"></a> GetKeywords\(JsonElement\)

```csharp
protected virtual IReadOnlyList<string> GetKeywords(JsonElement entry)
```

#### Parameters

`entry` [JsonElement](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement)

#### Returns

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>

### <a id="DndMcpAICsharpFun_Features_Ingestion_FivetoolsIngestion_FivetoolsMapperBase_Map_System_Text_Json_JsonElement_"></a> Map\(JsonElement\)

```csharp
public virtual EntityEnvelope? Map(JsonElement entry)
```

#### Parameters

`entry` [JsonElement](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement)

#### Returns

 [EntityEnvelope](DndMcpAICsharpFun.Domain.Entities.EntityEnvelope.md)?

