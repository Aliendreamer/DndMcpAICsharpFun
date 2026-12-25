# <a id="DndMcpAICsharpFun_Features_Combat_ConditionTimer"></a> Class ConditionTimer

Namespace: [DndMcpAICsharpFun.Features.Combat](DndMcpAICsharpFun.Features.Combat.md)  
Assembly: DndMcpAICsharpFun.dll  

A condition applied to a combatant; null `RoundsRemaining` means indefinite.

```csharp
public sealed record ConditionTimer : IEquatable<ConditionTimer>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[ConditionTimer](DndMcpAICsharpFun.Features.Combat.ConditionTimer.md)

#### Implements

[IEquatable<ConditionTimer\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Combat_ConditionTimer__ctor_DndMcpAICsharpFun_Features_Combat_Condition_System_Nullable_System_Int32__"></a> ConditionTimer\(Condition, int?\)

A condition applied to a combatant; null `RoundsRemaining` means indefinite.

```csharp
public ConditionTimer(Condition Condition, int? RoundsRemaining = null)
```

#### Parameters

`Condition` [Condition](DndMcpAICsharpFun.Features.Combat.Condition.md)

`RoundsRemaining` [int](https://learn.microsoft.com/dotnet/api/system.int32)?

## Properties

### <a id="DndMcpAICsharpFun_Features_Combat_ConditionTimer_Condition"></a> Condition

```csharp
public Condition Condition { get; init; }
```

#### Property Value

 [Condition](DndMcpAICsharpFun.Features.Combat.Condition.md)

### <a id="DndMcpAICsharpFun_Features_Combat_ConditionTimer_RoundsRemaining"></a> RoundsRemaining

```csharp
public int? RoundsRemaining { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)?

