# <a id="DndMcpAICsharpFun_Features_Dice_SimulatedHero"></a> Class SimulatedHero

Namespace: [DndMcpAICsharpFun.Features.Dice](DndMcpAICsharpFun.Features.Dice.md)  
Assembly: DndMcpAICsharpFun.dll  

What the Simulate tab rolls with in place of the hero's own conditions and exhaustion.

```csharp
public sealed record SimulatedHero : IEquatable<SimulatedHero>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[SimulatedHero](DndMcpAICsharpFun.Features.Dice.SimulatedHero.md)

#### Implements

[IEquatable<SimulatedHero\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Dice_SimulatedHero__ctor_System_Collections_Generic_IReadOnlySet_DndMcpAICsharpFun_Features_Combat_Condition__System_Int32_"></a> SimulatedHero\(IReadOnlySet<Condition\>, int\)

What the Simulate tab rolls with in place of the hero's own conditions and exhaustion.

```csharp
public SimulatedHero(IReadOnlySet<Condition> Conditions, int Exhaustion)
```

#### Parameters

`Conditions` [IReadOnlySet](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlyset\-1)<[Condition](DndMcpAICsharpFun.Features.Combat.Condition.md)\>

`Exhaustion` [int](https://learn.microsoft.com/dotnet/api/system.int32)

## Properties

### <a id="DndMcpAICsharpFun_Features_Dice_SimulatedHero_Conditions"></a> Conditions

```csharp
public IReadOnlySet<Condition> Conditions { get; init; }
```

#### Property Value

 [IReadOnlySet](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlyset\-1)<[Condition](DndMcpAICsharpFun.Features.Combat.Condition.md)\>

### <a id="DndMcpAICsharpFun_Features_Dice_SimulatedHero_Exhaustion"></a> Exhaustion

```csharp
public int Exhaustion { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

