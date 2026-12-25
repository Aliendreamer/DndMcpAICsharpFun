# <a id="DndMcpAICsharpFun_Features_Encounters_SimulatedAttack"></a> Class SimulatedAttack

Namespace: [DndMcpAICsharpFun.Features.Encounters](DndMcpAICsharpFun.Features.Encounters.md)  
Assembly: DndMcpAICsharpFun.dll  

One attack in a simulated fight: the d20, the total to-hit (with Bless), the target's AC, the damage and the
target's HP after it.

```csharp
public sealed record SimulatedAttack : IEquatable<SimulatedAttack>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[SimulatedAttack](DndMcpAICsharpFun.Features.Encounters.SimulatedAttack.md)

#### Implements

[IEquatable<SimulatedAttack\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Encounters_SimulatedAttack__ctor_System_String_System_Boolean_System_String_System_Int32_System_Int32_System_Int32_System_Int32_System_Boolean_System_Boolean_System_Int32_System_Int32_System_Int32_"></a> SimulatedAttack\(string, bool, string, int, int, int, int, bool, bool, int, int, int\)

One attack in a simulated fight: the d20, the total to-hit (with Bless), the target's AC, the damage and the
target's HP after it.

```csharp
public SimulatedAttack(string Actor, bool ActorIsHero, string Target, int D20, int Bless, int ToHit, int TargetAc, bool Hit, bool Crit, int Damage, int TargetHp, int TargetMaxHp)
```

#### Parameters

`Actor` [string](https://learn.microsoft.com/dotnet/api/system.string)

`ActorIsHero` [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

`Target` [string](https://learn.microsoft.com/dotnet/api/system.string)

`D20` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`Bless` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`ToHit` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`TargetAc` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`Hit` [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

`Crit` [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

`Damage` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`TargetHp` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`TargetMaxHp` [int](https://learn.microsoft.com/dotnet/api/system.int32)

## Properties

### <a id="DndMcpAICsharpFun_Features_Encounters_SimulatedAttack_Actor"></a> Actor

```csharp
public string Actor { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_Encounters_SimulatedAttack_ActorIsHero"></a> ActorIsHero

```csharp
public bool ActorIsHero { get; init; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_Features_Encounters_SimulatedAttack_Bless"></a> Bless

```csharp
public int Bless { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Features_Encounters_SimulatedAttack_Crit"></a> Crit

```csharp
public bool Crit { get; init; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_Features_Encounters_SimulatedAttack_D20"></a> D20

```csharp
public int D20 { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Features_Encounters_SimulatedAttack_Damage"></a> Damage

```csharp
public int Damage { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Features_Encounters_SimulatedAttack_Downed"></a> Downed

```csharp
public bool Downed { get; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_Features_Encounters_SimulatedAttack_Hit"></a> Hit

```csharp
public bool Hit { get; init; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_Features_Encounters_SimulatedAttack_Target"></a> Target

```csharp
public string Target { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_Encounters_SimulatedAttack_TargetAc"></a> TargetAc

```csharp
public int TargetAc { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Features_Encounters_SimulatedAttack_TargetHp"></a> TargetHp

```csharp
public int TargetHp { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Features_Encounters_SimulatedAttack_TargetMaxHp"></a> TargetMaxHp

```csharp
public int TargetMaxHp { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Features_Encounters_SimulatedAttack_Text"></a> Text

```csharp
public string Text { get; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_Encounters_SimulatedAttack_ToHit"></a> ToHit

```csharp
public int ToHit { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Features_Encounters_SimulatedAttack_Total"></a> Total

```csharp
public int Total { get; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

