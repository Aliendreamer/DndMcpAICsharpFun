# <a id="DndMcpAICsharpFun_Features_Encounters_SimulatedInitiative"></a> Class SimulatedInitiative

Namespace: [DndMcpAICsharpFun.Features.Encounters](DndMcpAICsharpFun.Features.Encounters.md)  
Assembly: DndMcpAICsharpFun.dll  

One combatant's place in the initiative order: the d20 plus the modifier.

```csharp
public sealed record SimulatedInitiative : IEquatable<SimulatedInitiative>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[SimulatedInitiative](DndMcpAICsharpFun.Features.Encounters.SimulatedInitiative.md)

#### Implements

[IEquatable<SimulatedInitiative\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Encounters_SimulatedInitiative__ctor_System_String_System_Boolean_System_Int32_System_Int32_"></a> SimulatedInitiative\(string, bool, int, int\)

One combatant's place in the initiative order: the d20 plus the modifier.

```csharp
public SimulatedInitiative(string Name, bool IsHero, int D20, int Modifier)
```

#### Parameters

`Name` [string](https://learn.microsoft.com/dotnet/api/system.string)

`IsHero` [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

`D20` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`Modifier` [int](https://learn.microsoft.com/dotnet/api/system.int32)

## Properties

### <a id="DndMcpAICsharpFun_Features_Encounters_SimulatedInitiative_D20"></a> D20

```csharp
public int D20 { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Features_Encounters_SimulatedInitiative_IsHero"></a> IsHero

```csharp
public bool IsHero { get; init; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_Features_Encounters_SimulatedInitiative_Modifier"></a> Modifier

```csharp
public int Modifier { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Features_Encounters_SimulatedInitiative_Name"></a> Name

```csharp
public string Name { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_Encounters_SimulatedInitiative_Total"></a> Total

```csharp
public int Total { get; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

