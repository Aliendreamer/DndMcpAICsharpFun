# <a id="DndMcpAICsharpFun_Features_Combat_Live_ToggleCondition"></a> Class ToggleCondition

Namespace: [DndMcpAICsharpFun.Features.Combat.Live](DndMcpAICsharpFun.Features.Combat.Live.md)  
Assembly: DndMcpAICsharpFun.dll  

```csharp
public sealed record ToggleCondition : FightCommand, IEquatable<FightCommand>, IEquatable<ToggleCondition>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[FightCommand](DndMcpAICsharpFun.Features.Combat.Live.FightCommand.md) ← 
[ToggleCondition](DndMcpAICsharpFun.Features.Combat.Live.ToggleCondition.md)

#### Implements

[IEquatable<FightCommand\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1), 
[IEquatable<ToggleCondition\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Combat_Live_ToggleCondition__ctor_System_Int64_DndMcpAICsharpFun_Features_Combat_Condition_"></a> ToggleCondition\(long, Condition\)

```csharp
public ToggleCondition(long FighterId, Condition Condition)
```

#### Parameters

`FighterId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`Condition` [Condition](DndMcpAICsharpFun.Features.Combat.Condition.md)

## Properties

### <a id="DndMcpAICsharpFun_Features_Combat_Live_ToggleCondition_Condition"></a> Condition

```csharp
public Condition Condition { get; init; }
```

#### Property Value

 [Condition](DndMcpAICsharpFun.Features.Combat.Condition.md)

### <a id="DndMcpAICsharpFun_Features_Combat_Live_ToggleCondition_FighterId"></a> FighterId

```csharp
public long FighterId { get; init; }
```

#### Property Value

 [long](https://learn.microsoft.com/dotnet/api/system.int64)

