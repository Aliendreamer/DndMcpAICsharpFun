# <a id="DndMcpAICsharpFun_Features_Combat_Live_FightTimings"></a> Class FightTimings

Namespace: [DndMcpAICsharpFun.Features.Combat.Live](DndMcpAICsharpFun.Features.Combat.Live.md)  
Assembly: DndMcpAICsharpFun.dll  

How long the fight actors wait; the defaults are the real values, tests shorten them.

```csharp
public sealed record FightTimings : IEquatable<FightTimings>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[FightTimings](DndMcpAICsharpFun.Features.Combat.Live.FightTimings.md)

#### Implements

[IEquatable<FightTimings\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Combat_Live_FightTimings__ctor_System_TimeSpan_System_TimeSpan_System_TimeSpan_System_TimeSpan_System_Nullable_System_TimeSpan__System_Nullable_System_TimeSpan__"></a> FightTimings\(TimeSpan, TimeSpan, TimeSpan, TimeSpan, TimeSpan?, TimeSpan?\)

How long the fight actors wait; the defaults are the real values, tests shorten them.

```csharp
public FightTimings(TimeSpan SyncDelay, TimeSpan RetryDelay, TimeSpan Idle, TimeSpan DeleteWait, TimeSpan? CleanupLimit = null, TimeSpan? RequestTimeout = null)
```

#### Parameters

`SyncDelay` [TimeSpan](https://learn.microsoft.com/dotnet/api/system.timespan)

`RetryDelay` [TimeSpan](https://learn.microsoft.com/dotnet/api/system.timespan)

`Idle` [TimeSpan](https://learn.microsoft.com/dotnet/api/system.timespan)

`DeleteWait` [TimeSpan](https://learn.microsoft.com/dotnet/api/system.timespan)

`CleanupLimit` [TimeSpan](https://learn.microsoft.com/dotnet/api/system.timespan)?

`RequestTimeout` [TimeSpan](https://learn.microsoft.com/dotnet/api/system.timespan)?

## Properties

### <a id="DndMcpAICsharpFun_Features_Combat_Live_FightTimings_CleanupLimit"></a> CleanupLimit

```csharp
public TimeSpan? CleanupLimit { get; init; }
```

#### Property Value

 [TimeSpan](https://learn.microsoft.com/dotnet/api/system.timespan)?

### <a id="DndMcpAICsharpFun_Features_Combat_Live_FightTimings_Default"></a> Default

```csharp
public static FightTimings Default { get; }
```

#### Property Value

 [FightTimings](DndMcpAICsharpFun.Features.Combat.Live.FightTimings.md)

### <a id="DndMcpAICsharpFun_Features_Combat_Live_FightTimings_DeleteWait"></a> DeleteWait

```csharp
public TimeSpan DeleteWait { get; init; }
```

#### Property Value

 [TimeSpan](https://learn.microsoft.com/dotnet/api/system.timespan)

### <a id="DndMcpAICsharpFun_Features_Combat_Live_FightTimings_Idle"></a> Idle

```csharp
public TimeSpan Idle { get; init; }
```

#### Property Value

 [TimeSpan](https://learn.microsoft.com/dotnet/api/system.timespan)

### <a id="DndMcpAICsharpFun_Features_Combat_Live_FightTimings_RequestTimeout"></a> RequestTimeout

```csharp
public TimeSpan? RequestTimeout { get; init; }
```

#### Property Value

 [TimeSpan](https://learn.microsoft.com/dotnet/api/system.timespan)?

### <a id="DndMcpAICsharpFun_Features_Combat_Live_FightTimings_RetryDelay"></a> RetryDelay

```csharp
public TimeSpan RetryDelay { get; init; }
```

#### Property Value

 [TimeSpan](https://learn.microsoft.com/dotnet/api/system.timespan)

### <a id="DndMcpAICsharpFun_Features_Combat_Live_FightTimings_SyncDelay"></a> SyncDelay

```csharp
public TimeSpan SyncDelay { get; init; }
```

#### Property Value

 [TimeSpan](https://learn.microsoft.com/dotnet/api/system.timespan)

