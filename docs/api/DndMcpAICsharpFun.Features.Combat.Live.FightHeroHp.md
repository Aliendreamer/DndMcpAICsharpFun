# <a id="DndMcpAICsharpFun_Features_Combat_Live_FightHeroHp"></a> Class FightHeroHp

Namespace: [DndMcpAICsharpFun.Features.Combat.Live](DndMcpAICsharpFun.Features.Combat.Live.md)  
Assembly: DndMcpAICsharpFun.dll  

```csharp
public sealed class FightHeroHp : IFightHeroHp
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[FightHeroHp](DndMcpAICsharpFun.Features.Combat.Live.FightHeroHp.md)

#### Implements

[IFightHeroHp](DndMcpAICsharpFun.Features.Combat.Live.IFightHeroHp.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Combat_Live_FightHeroHp__ctor_DndMcpAICsharpFun_Features_Combat_Live_FightService_Microsoft_Extensions_Logging_ILogger_DndMcpAICsharpFun_Features_Combat_Live_FightHeroHp__"></a> FightHeroHp\(FightService, ILogger<FightHeroHp\>\)

```csharp
public FightHeroHp(FightService fights, ILogger<FightHeroHp> logger)
```

#### Parameters

`fights` [FightService](DndMcpAICsharpFun.Features.Combat.Live.FightService.md)

`logger` [ILogger](https://learn.microsoft.com/dotnet/api/microsoft.extensions.logging.ilogger\-1)<[FightHeroHp](DndMcpAICsharpFun.Features.Combat.Live.FightHeroHp.md)\>

## Properties

### <a id="DndMcpAICsharpFun_Features_Combat_Live_FightHeroHp_None"></a> None

```csharp
public static IReadOnlyDictionary<long, FightHp> None { get; }
```

#### Property Value

 [IReadOnlyDictionary](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary\-2)<[long](https://learn.microsoft.com/dotnet/api/system.int64), [FightHp](DndMcpAICsharpFun.Features.Combat.Live.FightHp.md)\>

## Methods

### <a id="DndMcpAICsharpFun_Features_Combat_Live_FightHeroHp_ReadAsync_System_Int64_System_Int64_"></a> ReadAsync\(long, long\)

By hero id, as this user may see them. Never throws: empty without a fight or when it does not answer.

```csharp
public Task<IReadOnlyDictionary<long, FightHp>> ReadAsync(long campaignId, long userId)
```

#### Parameters

`campaignId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`userId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[IReadOnlyDictionary](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary\-2)<[long](https://learn.microsoft.com/dotnet/api/system.int64), [FightHp](DndMcpAICsharpFun.Features.Combat.Live.FightHp.md)\>\>

