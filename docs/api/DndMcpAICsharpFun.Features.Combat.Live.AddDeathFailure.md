# <a id="DndMcpAICsharpFun_Features_Combat_Live_AddDeathFailure"></a> Class AddDeathFailure

Namespace: [DndMcpAICsharpFun.Features.Combat.Live](DndMcpAICsharpFun.Features.Combat.Live.md)  
Assembly: DndMcpAICsharpFun.dll  

The DM adds one failure to what the fight holds now.

```csharp
public sealed record AddDeathFailure : FightCommand, IEquatable<FightCommand>, IEquatable<AddDeathFailure>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[FightCommand](DndMcpAICsharpFun.Features.Combat.Live.FightCommand.md) ← 
[AddDeathFailure](DndMcpAICsharpFun.Features.Combat.Live.AddDeathFailure.md)

#### Implements

[IEquatable<FightCommand\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1), 
[IEquatable<AddDeathFailure\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Combat_Live_AddDeathFailure__ctor_System_Int64_"></a> AddDeathFailure\(long\)

The DM adds one failure to what the fight holds now.

```csharp
public AddDeathFailure(long FighterId)
```

#### Parameters

`FighterId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

## Properties

### <a id="DndMcpAICsharpFun_Features_Combat_Live_AddDeathFailure_FighterId"></a> FighterId

```csharp
public long FighterId { get; init; }
```

#### Property Value

 [long](https://learn.microsoft.com/dotnet/api/system.int64)

