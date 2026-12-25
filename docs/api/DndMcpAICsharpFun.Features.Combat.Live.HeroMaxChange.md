# <a id="DndMcpAICsharpFun_Features_Combat_Live_HeroMaxChange"></a> Class HeroMaxChange

Namespace: [DndMcpAICsharpFun.Features.Combat.Live](DndMcpAICsharpFun.Features.Combat.Live.md)  
Assembly: DndMcpAICsharpFun.dll  

Whether exhaustion halves a hero's maximum now. No number: the fight works it out from the maximum the hero
joined with. <code class="paramref">SavedAt</code> gives the order of two steps.

```csharp
public sealed record HeroMaxChange : IEquatable<HeroMaxChange>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[HeroMaxChange](DndMcpAICsharpFun.Features.Combat.Live.HeroMaxChange.md)

#### Implements

[IEquatable<HeroMaxChange\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Combat_Live_HeroMaxChange__ctor_System_Boolean_System_DateTime_"></a> HeroMaxChange\(bool, DateTime\)

Whether exhaustion halves a hero's maximum now. No number: the fight works it out from the maximum the hero
joined with. <code class="paramref">SavedAt</code> gives the order of two steps.

```csharp
public HeroMaxChange(bool Halved, DateTime SavedAt)
```

#### Parameters

`Halved` [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

`SavedAt` [DateTime](https://learn.microsoft.com/dotnet/api/system.datetime)

## Properties

### <a id="DndMcpAICsharpFun_Features_Combat_Live_HeroMaxChange_Halved"></a> Halved

```csharp
public bool Halved { get; init; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_Features_Combat_Live_HeroMaxChange_SavedAt"></a> SavedAt

```csharp
public DateTime SavedAt { get; init; }
```

#### Property Value

 [DateTime](https://learn.microsoft.com/dotnet/api/system.datetime)

