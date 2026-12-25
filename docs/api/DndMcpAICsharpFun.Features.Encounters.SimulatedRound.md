# <a id="DndMcpAICsharpFun_Features_Encounters_SimulatedRound"></a> Class SimulatedRound

Namespace: [DndMcpAICsharpFun.Features.Encounters](DndMcpAICsharpFun.Features.Encounters.md)  
Assembly: DndMcpAICsharpFun.dll  

One round of a simulated fight: its number and every attack, in initiative order.

```csharp
public sealed record SimulatedRound : IEquatable<SimulatedRound>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[SimulatedRound](DndMcpAICsharpFun.Features.Encounters.SimulatedRound.md)

#### Implements

[IEquatable<SimulatedRound\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Encounters_SimulatedRound__ctor_System_Int32_System_Collections_Generic_IReadOnlyList_DndMcpAICsharpFun_Features_Encounters_SimulatedAttack__"></a> SimulatedRound\(int, IReadOnlyList<SimulatedAttack\>\)

One round of a simulated fight: its number and every attack, in initiative order.

```csharp
public SimulatedRound(int Number, IReadOnlyList<SimulatedAttack> Attacks)
```

#### Parameters

`Number` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`Attacks` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[SimulatedAttack](DndMcpAICsharpFun.Features.Encounters.SimulatedAttack.md)\>

## Properties

### <a id="DndMcpAICsharpFun_Features_Encounters_SimulatedRound_Attacks"></a> Attacks

```csharp
public IReadOnlyList<SimulatedAttack> Attacks { get; init; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[SimulatedAttack](DndMcpAICsharpFun.Features.Encounters.SimulatedAttack.md)\>

### <a id="DndMcpAICsharpFun_Features_Encounters_SimulatedRound_Events"></a> Events

```csharp
public IReadOnlyList<string> Events { get; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>

### <a id="DndMcpAICsharpFun_Features_Encounters_SimulatedRound_Number"></a> Number

```csharp
public int Number { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Features_Encounters_SimulatedRound_Text"></a> Text

```csharp
public string Text { get; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

