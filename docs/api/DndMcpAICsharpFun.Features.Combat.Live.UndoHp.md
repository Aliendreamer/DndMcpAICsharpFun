# <a id="DndMcpAICsharpFun_Features_Combat_Live_UndoHp"></a> Class UndoHp

Namespace: [DndMcpAICsharpFun.Features.Combat.Live](DndMcpAICsharpFun.Features.Combat.Live.md)  
Assembly: DndMcpAICsharpFun.dll  

Takes a hit or heal back (DM only); refused once the fighter's HP is no longer what that step left.

```csharp
public sealed record UndoHp : FightCommand, IEquatable<FightCommand>, IEquatable<UndoHp>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[FightCommand](DndMcpAICsharpFun.Features.Combat.Live.FightCommand.md) ← 
[UndoHp](DndMcpAICsharpFun.Features.Combat.Live.UndoHp.md)

#### Implements

[IEquatable<FightCommand\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1), 
[IEquatable<UndoHp\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Combat_Live_UndoHp__ctor_DndMcpAICsharpFun_Features_Combat_Live_HpStep_"></a> UndoHp\(HpStep\)

Takes a hit or heal back (DM only); refused once the fighter's HP is no longer what that step left.

```csharp
public UndoHp(HpStep Step)
```

#### Parameters

`Step` [HpStep](DndMcpAICsharpFun.Features.Combat.Live.HpStep.md)

## Properties

### <a id="DndMcpAICsharpFun_Features_Combat_Live_UndoHp_Step"></a> Step

```csharp
public HpStep Step { get; init; }
```

#### Property Value

 [HpStep](DndMcpAICsharpFun.Features.Combat.Live.HpStep.md)

