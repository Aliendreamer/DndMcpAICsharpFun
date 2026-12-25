# <a id="DndMcpAICsharpFun_Features_Combat_Live_FightRecoveryFailed"></a> Class FightRecoveryFailed

Namespace: [DndMcpAICsharpFun.Features.Combat.Live](DndMcpAICsharpFun.Features.Combat.Live.md)  
Assembly: DndMcpAICsharpFun.dll  

Unreadable: the stored data cannot be deserialized, so the fight starts from its rows. Otherwise the journal stays.

```csharp
public sealed record FightRecoveryFailed : IEquatable<FightRecoveryFailed>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[FightRecoveryFailed](DndMcpAICsharpFun.Features.Combat.Live.FightRecoveryFailed.md)

#### Implements

[IEquatable<FightRecoveryFailed\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Combat_Live_FightRecoveryFailed__ctor_System_Int64_System_Boolean_"></a> FightRecoveryFailed\(long, bool\)

Unreadable: the stored data cannot be deserialized, so the fight starts from its rows. Otherwise the journal stays.

```csharp
public FightRecoveryFailed(long CombatId, bool Unreadable)
```

#### Parameters

`CombatId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`Unreadable` [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

## Properties

### <a id="DndMcpAICsharpFun_Features_Combat_Live_FightRecoveryFailed_CombatId"></a> CombatId

```csharp
public long CombatId { get; init; }
```

#### Property Value

 [long](https://learn.microsoft.com/dotnet/api/system.int64)

### <a id="DndMcpAICsharpFun_Features_Combat_Live_FightRecoveryFailed_Unreadable"></a> Unreadable

```csharp
public bool Unreadable { get; init; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

