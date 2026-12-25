# <a id="DndMcpAICsharpFun_Features_Ingestion_FivetoolsIngestion_CaptionedTableProjector"></a> Class CaptionedTableProjector

Namespace: [DndMcpAICsharpFun.Features.Ingestion.FivetoolsIngestion](DndMcpAICsharpFun.Features.Ingestion.FivetoolsIngestion.md)  
Assembly: DndMcpAICsharpFun.dll  

Projects captioned 5etools {type:table} blocks embedded in an entity into CanonicalTables.

```csharp
public static class CaptionedTableProjector
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[CaptionedTableProjector](DndMcpAICsharpFun.Features.Ingestion.FivetoolsIngestion.CaptionedTableProjector.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.MemberwiseClone\(\)](https://learn.microsoft.com/dotnet/api/system.object.memberwiseclone), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Methods

### <a id="DndMcpAICsharpFun_Features_Ingestion_FivetoolsIngestion_CaptionedTableProjector_Project_System_Text_Json_JsonElement_System_String_System_Nullable_System_Int32__"></a> Project\(JsonElement, string, int?\)

```csharp
public static IReadOnlyList<CanonicalTable> Project(JsonElement entity, string bookKey, int? page)
```

#### Parameters

`entity` [JsonElement](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement)

`bookKey` [string](https://learn.microsoft.com/dotnet/api/system.string)

`page` [int](https://learn.microsoft.com/dotnet/api/system.int32)?

#### Returns

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[CanonicalTable](DndMcpAICsharpFun.Domain.Entities.CanonicalTable.md)\>

