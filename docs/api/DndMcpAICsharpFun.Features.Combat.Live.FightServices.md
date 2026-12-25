# <a id="DndMcpAICsharpFun_Features_Combat_Live_FightServices"></a> Class FightServices

Namespace: [DndMcpAICsharpFun.Features.Combat.Live](DndMcpAICsharpFun.Features.Combat.Live.md)  
Assembly: DndMcpAICsharpFun.dll  

What the actors need from the host. Resolved on first use, so a host that never runs a fight needs none of it.

```csharp
public sealed record FightServices : IEquatable<FightServices>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[FightServices](DndMcpAICsharpFun.Features.Combat.Live.FightServices.md)

#### Implements

[IEquatable<FightServices\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Combat_Live_FightServices__ctor_DndMcpAICsharpFun_Features_Combat_CombatRepository_Microsoft_Extensions_DependencyInjection_IServiceScopeFactory_DndMcpAICsharpFun_Infrastructure_Persistence_DbSession_DbSessionContext_DndMcpAICsharpFun_Features_Live_ILiveAnnouncer_Microsoft_Extensions_Logging_ILoggerFactory_DndMcpAICsharpFun_Features_Combat_Live_FightTimings_System_String_System_TimeProvider_DndMcpAICsharpFun_Features_Campaigns_CampaignLogRepository_DndMcpAICsharpFun_Features_Dice_DiceRoller_"></a> FightServices\(CombatRepository, IServiceScopeFactory, DbSessionContext, ILiveAnnouncer, ILoggerFactory, FightTimings, string, TimeProvider, CampaignLogRepository, DiceRoller\)

What the actors need from the host. Resolved on first use, so a host that never runs a fight needs none of it.

```csharp
public FightServices(CombatRepository Combats, IServiceScopeFactory Scopes, DbSessionContext Session, ILiveAnnouncer Live, ILoggerFactory Loggers, FightTimings Timings, string JournalConnection, TimeProvider Clock, CampaignLogRepository Logs, DiceRoller Dice)
```

#### Parameters

`Combats` [CombatRepository](DndMcpAICsharpFun.Features.Combat.CombatRepository.md)

`Scopes` [IServiceScopeFactory](https://learn.microsoft.com/dotnet/api/microsoft.extensions.dependencyinjection.iservicescopefactory)

`Session` [DbSessionContext](DndMcpAICsharpFun.Infrastructure.Persistence.DbSession.DbSessionContext.md)

`Live` [ILiveAnnouncer](DndMcpAICsharpFun.Features.Live.ILiveAnnouncer.md)

`Loggers` [ILoggerFactory](https://learn.microsoft.com/dotnet/api/microsoft.extensions.logging.iloggerfactory)

`Timings` [FightTimings](DndMcpAICsharpFun.Features.Combat.Live.FightTimings.md)

`JournalConnection` [string](https://learn.microsoft.com/dotnet/api/system.string)

`Clock` [TimeProvider](https://learn.microsoft.com/dotnet/api/system.timeprovider)

`Logs` [CampaignLogRepository](DndMcpAICsharpFun.Features.Campaigns.CampaignLogRepository.md)

`Dice` [DiceRoller](DndMcpAICsharpFun.Features.Dice.DiceRoller.md)

## Properties

### <a id="DndMcpAICsharpFun_Features_Combat_Live_FightServices_Clock"></a> Clock

```csharp
public TimeProvider Clock { get; init; }
```

#### Property Value

 [TimeProvider](https://learn.microsoft.com/dotnet/api/system.timeprovider)

### <a id="DndMcpAICsharpFun_Features_Combat_Live_FightServices_Combats"></a> Combats

```csharp
public CombatRepository Combats { get; init; }
```

#### Property Value

 [CombatRepository](DndMcpAICsharpFun.Features.Combat.CombatRepository.md)

### <a id="DndMcpAICsharpFun_Features_Combat_Live_FightServices_Dice"></a> Dice

```csharp
public DiceRoller Dice { get; init; }
```

#### Property Value

 [DiceRoller](DndMcpAICsharpFun.Features.Dice.DiceRoller.md)

### <a id="DndMcpAICsharpFun_Features_Combat_Live_FightServices_JournalConnection"></a> JournalConnection

```csharp
public string JournalConnection { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_Combat_Live_FightServices_Live"></a> Live

```csharp
public ILiveAnnouncer Live { get; init; }
```

#### Property Value

 [ILiveAnnouncer](DndMcpAICsharpFun.Features.Live.ILiveAnnouncer.md)

### <a id="DndMcpAICsharpFun_Features_Combat_Live_FightServices_Loggers"></a> Loggers

```csharp
public ILoggerFactory Loggers { get; init; }
```

#### Property Value

 [ILoggerFactory](https://learn.microsoft.com/dotnet/api/microsoft.extensions.logging.iloggerfactory)

### <a id="DndMcpAICsharpFun_Features_Combat_Live_FightServices_Logs"></a> Logs

```csharp
public CampaignLogRepository Logs { get; init; }
```

#### Property Value

 [CampaignLogRepository](DndMcpAICsharpFun.Features.Campaigns.CampaignLogRepository.md)

### <a id="DndMcpAICsharpFun_Features_Combat_Live_FightServices_Scopes"></a> Scopes

```csharp
public IServiceScopeFactory Scopes { get; init; }
```

#### Property Value

 [IServiceScopeFactory](https://learn.microsoft.com/dotnet/api/microsoft.extensions.dependencyinjection.iservicescopefactory)

### <a id="DndMcpAICsharpFun_Features_Combat_Live_FightServices_Session"></a> Session

```csharp
public DbSessionContext Session { get; init; }
```

#### Property Value

 [DbSessionContext](DndMcpAICsharpFun.Infrastructure.Persistence.DbSession.DbSessionContext.md)

### <a id="DndMcpAICsharpFun_Features_Combat_Live_FightServices_Timings"></a> Timings

```csharp
public FightTimings Timings { get; init; }
```

#### Property Value

 [FightTimings](DndMcpAICsharpFun.Features.Combat.Live.FightTimings.md)

## Methods

### <a id="DndMcpAICsharpFun_Features_Combat_Live_FightServices_From_System_IServiceProvider_"></a> From\(IServiceProvider\)

```csharp
public static FightServices From(IServiceProvider sp)
```

#### Parameters

`sp` [IServiceProvider](https://learn.microsoft.com/dotnet/api/system.iserviceprovider)

#### Returns

 [FightServices](DndMcpAICsharpFun.Features.Combat.Live.FightServices.md)

