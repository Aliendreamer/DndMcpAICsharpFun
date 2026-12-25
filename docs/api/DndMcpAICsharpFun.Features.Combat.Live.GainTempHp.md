# <a id="DndMcpAICsharpFun_Features_Combat_Live_GainTempHp"></a> Class GainTempHp

Namespace: [DndMcpAICsharpFun.Features.Combat.Live](DndMcpAICsharpFun.Features.Combat.Live.md)  
Assembly: DndMcpAICsharpFun.dll  

Temporary hit points for a hero's fighter (the DM, or its player); the larger of the old and new number counts.

```csharp
public sealed record GainTempHp : FightCommand, IEquatable<FightCommand>, IEquatable<GainTempHp>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[FightCommand](DndMcpAICsharpFun.Features.Combat.Live.FightCommand.md) ← 
[GainTempHp](DndMcpAICsharpFun.Features.Combat.Live.GainTempHp.md)

#### Implements

[IEquatable<FightCommand\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1), 
[IEquatable<GainTempHp\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Combat_Live_GainTempHp__ctor_System_Int64_System_Int32_"></a> GainTempHp\(long, int\)

Temporary hit points for a hero's fighter (the DM, or its player); the larger of the old and new number counts.

```csharp
public GainTempHp(long FighterId, int Amount)
```

#### Parameters

`FighterId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`Amount` [int](https://learn.microsoft.com/dotnet/api/system.int32)

## Properties

### <a id="DndMcpAICsharpFun_Features_Combat_Live_GainTempHp_Amount"></a> Amount

```csharp
public int Amount { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Features_Combat_Live_GainTempHp_FighterId"></a> FighterId

```csharp
public long FighterId { get; init; }
```

#### Property Value

 [long](https://learn.microsoft.com/dotnet/api/system.int64)

