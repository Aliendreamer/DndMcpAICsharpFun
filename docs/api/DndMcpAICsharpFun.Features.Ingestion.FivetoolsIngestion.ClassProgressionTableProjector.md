# <a id="DndMcpAICsharpFun_Features_Ingestion_FivetoolsIngestion_ClassProgressionTableProjector"></a> Class ClassProgressionTableProjector

Namespace: [DndMcpAICsharpFun.Features.Ingestion.FivetoolsIngestion](DndMcpAICsharpFun.Features.Ingestion.FivetoolsIngestion.md)  
Assembly: DndMcpAICsharpFun.dll  

Synthesizes one wide progression CanonicalTable per class (levels 1-20).

```csharp
public static class ClassProgressionTableProjector
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[ClassProgressionTableProjector](DndMcpAICsharpFun.Features.Ingestion.FivetoolsIngestion.ClassProgressionTableProjector.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.MemberwiseClone\(\)](https://learn.microsoft.com/dotnet/api/system.object.memberwiseclone), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Methods

### <a id="DndMcpAICsharpFun_Features_Ingestion_FivetoolsIngestion_ClassProgressionTableProjector_LevelLines_System_Text_Json_JsonElement_"></a> LevelLines\(JsonElement\)

One line per level with every value named ("Level 17: proficiency bonus +6; features: Brutal Critical;
Rages 6; Rage Damage +4"). A row of bare numbers under headers far above it is unreadable for a small model.

```csharp
public static IReadOnlyList<string> LevelLines(JsonElement classEntry)
```

#### Parameters

`classEntry` [JsonElement](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement)

#### Returns

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>

### <a id="DndMcpAICsharpFun_Features_Ingestion_FivetoolsIngestion_ClassProgressionTableProjector_Project_System_Text_Json_JsonElement_System_String_"></a> Project\(JsonElement, string\)

```csharp
public static CanonicalTable Project(JsonElement classEntry, string bookKey)
```

#### Parameters

`classEntry` [JsonElement](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement)

`bookKey` [string](https://learn.microsoft.com/dotnet/api/system.string)

#### Returns

 [CanonicalTable](DndMcpAICsharpFun.Domain.Entities.CanonicalTable.md)

