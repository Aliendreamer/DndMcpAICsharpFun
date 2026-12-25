# <a id="DndMcpAICsharpFun_Features_Encounters_MonsterOffenceLoader"></a> Class MonsterOffenceLoader

Namespace: [DndMcpAICsharpFun.Features.Encounters](DndMcpAICsharpFun.Features.Encounters.md)  
Assembly: DndMcpAICsharpFun.dll  

Reads the attack routines of the monsters an encounter holds from the entity store; a monster it cannot read is left out.

```csharp
public sealed class MonsterOffenceLoader
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[MonsterOffenceLoader](DndMcpAICsharpFun.Features.Encounters.MonsterOffenceLoader.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Encounters_MonsterOffenceLoader__ctor_DndMcpAICsharpFun_Features_Retrieval_Entities_IEntityRetrievalService_Microsoft_Extensions_Logging_ILogger_DndMcpAICsharpFun_Features_Encounters_MonsterOffenceLoader__"></a> MonsterOffenceLoader\(IEntityRetrievalService, ILogger<MonsterOffenceLoader\>\)

Reads the attack routines of the monsters an encounter holds from the entity store; a monster it cannot read is left out.

```csharp
public MonsterOffenceLoader(IEntityRetrievalService entities, ILogger<MonsterOffenceLoader> logger)
```

#### Parameters

`entities` [IEntityRetrievalService](DndMcpAICsharpFun.Features.Retrieval.Entities.IEntityRetrievalService.md)

`logger` [ILogger](https://learn.microsoft.com/dotnet/api/microsoft.extensions.logging.ilogger\-1)<[MonsterOffenceLoader](DndMcpAICsharpFun.Features.Encounters.MonsterOffenceLoader.md)\>

## Properties

### <a id="DndMcpAICsharpFun_Features_Encounters_MonsterOffenceLoader_Timeout"></a> Timeout

How long to wait for the lookup before giving up.

```csharp
public TimeSpan Timeout { get; init; }
```

#### Property Value

 [TimeSpan](https://learn.microsoft.com/dotnet/api/system.timespan)

## Methods

### <a id="DndMcpAICsharpFun_Features_Encounters_MonsterOffenceLoader_LoadAsync_System_Collections_Generic_IReadOnlyCollection_System_String__System_Threading_CancellationToken_"></a> LoadAsync\(IReadOnlyCollection<string\>, CancellationToken\)

```csharp
public Task<IReadOnlyDictionary<string, MonsterOffence>> LoadAsync(IReadOnlyCollection<string> ids, CancellationToken ct)
```

#### Parameters

`ids` [IReadOnlyCollection](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlycollection\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[IReadOnlyDictionary](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary\-2)<[string](https://learn.microsoft.com/dotnet/api/system.string), [MonsterOffence](DndMcpAICsharpFun.Features.Encounters.MonsterOffence.md)\>\>

