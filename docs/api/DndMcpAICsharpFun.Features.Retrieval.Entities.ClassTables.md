# <a id="DndMcpAICsharpFun_Features_Retrieval_Entities_ClassTables"></a> Class ClassTables

Namespace: [DndMcpAICsharpFun.Features.Retrieval.Entities](DndMcpAICsharpFun.Features.Retrieval.Entities.md)  
Assembly: DndMcpAICsharpFun.dll  

A class's level table reaches the chat with every value named. The stored text holds the printed table read
row by row ("17th +6 Brutal Critical 6 +4"), its headers lines away: the chat model mixes the columns up.

```csharp
public sealed class ClassTables
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[ClassTables](DndMcpAICsharpFun.Features.Retrieval.Entities.ClassTables.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Retrieval_Entities_ClassTables__ctor_Microsoft_Extensions_Logging_ILogger_DndMcpAICsharpFun_Features_Retrieval_Entities_ClassTables__"></a> ClassTables\(ILogger<ClassTables\>\)

```csharp
public ClassTables(ILogger<ClassTables> logger)
```

#### Parameters

`logger` [ILogger](https://learn.microsoft.com/dotnet/api/microsoft.extensions.logging.ilogger\-1)<[ClassTables](DndMcpAICsharpFun.Features.Retrieval.Entities.ClassTables.md)\>

## Methods

### <a id="DndMcpAICsharpFun_Features_Retrieval_Entities_ClassTables_Relabel_DndMcpAICsharpFun_Domain_Entities_EntityEnvelope_System_String_"></a> Relabel\(EntityEnvelope, string\)

The text with the printed class table swapped for named lines, and a spell's damage or healing dice worked out
per slot level (`SpellSlotDice`); any other text unchanged.

```csharp
public string Relabel(EntityEnvelope e, string text)
```

#### Parameters

`e` [EntityEnvelope](DndMcpAICsharpFun.Domain.Entities.EntityEnvelope.md)

`text` [string](https://learn.microsoft.com/dotnet/api/system.string)

#### Returns

 [string](https://learn.microsoft.com/dotnet/api/system.string)

