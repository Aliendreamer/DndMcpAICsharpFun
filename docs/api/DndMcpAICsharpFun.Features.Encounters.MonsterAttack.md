# <a id="DndMcpAICsharpFun_Features_Encounters_MonsterAttack"></a> Class MonsterAttack

Namespace: [DndMcpAICsharpFun.Features.Encounters](DndMcpAICsharpFun.Features.Encounters.md)  
Assembly: DndMcpAICsharpFun.dll  

One attack of a monster's routine: its attack bonus, the average damage when it hits and, when read, the dice to roll ("1d8+3 + 1d6").

```csharp
public sealed record MonsterAttack : IEquatable<MonsterAttack>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[MonsterAttack](DndMcpAICsharpFun.Features.Encounters.MonsterAttack.md)

#### Implements

[IEquatable<MonsterAttack\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Encounters_MonsterAttack__ctor_System_Int32_System_Double_System_String_"></a> MonsterAttack\(int, double, string?\)

One attack of a monster's routine: its attack bonus, the average damage when it hits and, when read, the dice to roll ("1d8+3 + 1d6").

```csharp
public MonsterAttack(int ToHit, double Damage, string? Dice = null)
```

#### Parameters

`ToHit` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`Damage` [double](https://learn.microsoft.com/dotnet/api/system.double)

`Dice` [string](https://learn.microsoft.com/dotnet/api/system.string)?

## Properties

### <a id="DndMcpAICsharpFun_Features_Encounters_MonsterAttack_Damage"></a> Damage

```csharp
public double Damage { get; init; }
```

#### Property Value

 [double](https://learn.microsoft.com/dotnet/api/system.double)

### <a id="DndMcpAICsharpFun_Features_Encounters_MonsterAttack_Dice"></a> Dice

```csharp
public string? Dice { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)?

### <a id="DndMcpAICsharpFun_Features_Encounters_MonsterAttack_ToHit"></a> ToHit

```csharp
public int ToHit { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

