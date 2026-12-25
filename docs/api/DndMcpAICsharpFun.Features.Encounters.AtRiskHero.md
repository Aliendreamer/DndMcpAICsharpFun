# <a id="DndMcpAICsharpFun_Features_Encounters_AtRiskHero"></a> Class AtRiskHero

Namespace: [DndMcpAICsharpFun.Features.Encounters](DndMcpAICsharpFun.Features.Encounters.md)  
Assembly: DndMcpAICsharpFun.dll  

The hero a focused monster side would drop first, and in which round.

```csharp
public sealed record AtRiskHero : IEquatable<AtRiskHero>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[AtRiskHero](DndMcpAICsharpFun.Features.Encounters.AtRiskHero.md)

#### Implements

[IEquatable<AtRiskHero\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Encounters_AtRiskHero__ctor_System_String_System_Int32_System_Int32_System_Int32_"></a> AtRiskHero\(string, int, int, int\)

The hero a focused monster side would drop first, and in which round.

```csharp
public AtRiskHero(string Name, int Hp, int Ac, int Round)
```

#### Parameters

`Name` [string](https://learn.microsoft.com/dotnet/api/system.string)

`Hp` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`Ac` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`Round` [int](https://learn.microsoft.com/dotnet/api/system.int32)

## Properties

### <a id="DndMcpAICsharpFun_Features_Encounters_AtRiskHero_Ac"></a> Ac

```csharp
public int Ac { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Features_Encounters_AtRiskHero_Hp"></a> Hp

```csharp
public int Hp { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Features_Encounters_AtRiskHero_Name"></a> Name

```csharp
public string Name { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_Encounters_AtRiskHero_Round"></a> Round

```csharp
public int Round { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

