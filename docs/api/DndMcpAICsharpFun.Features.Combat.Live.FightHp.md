# <a id="DndMcpAICsharpFun_Features_Combat_Live_FightHp"></a> Class FightHp

Namespace: [DndMcpAICsharpFun.Features.Combat.Live](DndMcpAICsharpFun.Features.Combat.Live.md)  
Assembly: DndMcpAICsharpFun.dll  

A hero's hit points in the running fight. <code class="paramref">MaxHalved</code>: the maximum is the one exhaustion
halved, not one the DM typed.

```csharp
public sealed record FightHp : IEquatable<FightHp>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[FightHp](DndMcpAICsharpFun.Features.Combat.Live.FightHp.md)

#### Implements

[IEquatable<FightHp\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Combat_Live_FightHp__ctor_System_Int32_System_Int32_System_Int32_System_Boolean_"></a> FightHp\(int, int, int, bool\)

A hero's hit points in the running fight. <code class="paramref">MaxHalved</code>: the maximum is the one exhaustion
halved, not one the DM typed.

```csharp
public FightHp(int Current, int Max, int Temp = 0, bool MaxHalved = false)
```

#### Parameters

`Current` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`Max` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`Temp` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`MaxHalved` [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

## Properties

### <a id="DndMcpAICsharpFun_Features_Combat_Live_FightHp_Conditions"></a> Conditions

The conditions the fighter has now.

```csharp
public IReadOnlyList<Condition> Conditions { get; init; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[Condition](DndMcpAICsharpFun.Features.Combat.Condition.md)\>

### <a id="DndMcpAICsharpFun_Features_Combat_Live_FightHp_Current"></a> Current

```csharp
public int Current { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Features_Combat_Live_FightHp_Max"></a> Max

```csharp
public int Max { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Features_Combat_Live_FightHp_MaxHalved"></a> MaxHalved

```csharp
public bool MaxHalved { get; init; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_Features_Combat_Live_FightHp_Temp"></a> Temp

```csharp
public int Temp { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

