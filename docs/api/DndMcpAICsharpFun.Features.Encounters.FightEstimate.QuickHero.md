# <a id="DndMcpAICsharpFun_Features_Encounters_FightEstimate_QuickHero"></a> Class FightEstimate.QuickHero

Namespace: [DndMcpAICsharpFun.Features.Encounters](DndMcpAICsharpFun.Features.Encounters.md)  
Assembly: DndMcpAICsharpFun.dll  

A default hero of a quick party (levels only): to-hit is proficiency + 3.

```csharp
public sealed record FightEstimate.QuickHero : IEquatable<FightEstimate.QuickHero>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[FightEstimate.QuickHero](DndMcpAICsharpFun.Features.Encounters.FightEstimate.QuickHero.md)

#### Implements

[IEquatable<FightEstimate.QuickHero\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Encounters_FightEstimate_QuickHero__ctor_System_Int32_System_Int32_System_Double_System_Int32_System_Int32_"></a> QuickHero\(int, int, double, int, int\)

A default hero of a quick party (levels only): to-hit is proficiency + 3.

```csharp
public QuickHero(int Attacks, int ToHit, double Damage, int Ac, int Hp)
```

#### Parameters

`Attacks` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`ToHit` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`Damage` [double](https://learn.microsoft.com/dotnet/api/system.double)

`Ac` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`Hp` [int](https://learn.microsoft.com/dotnet/api/system.int32)

## Properties

### <a id="DndMcpAICsharpFun_Features_Encounters_FightEstimate_QuickHero_Ac"></a> Ac

```csharp
public int Ac { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Features_Encounters_FightEstimate_QuickHero_Attacks"></a> Attacks

```csharp
public int Attacks { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Features_Encounters_FightEstimate_QuickHero_Damage"></a> Damage

```csharp
public double Damage { get; init; }
```

#### Property Value

 [double](https://learn.microsoft.com/dotnet/api/system.double)

### <a id="DndMcpAICsharpFun_Features_Encounters_FightEstimate_QuickHero_Hp"></a> Hp

```csharp
public int Hp { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Features_Encounters_FightEstimate_QuickHero_ToHit"></a> ToHit

```csharp
public int ToHit { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

