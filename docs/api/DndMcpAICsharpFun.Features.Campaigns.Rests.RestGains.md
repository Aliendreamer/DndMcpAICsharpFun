# <a id="DndMcpAICsharpFun_Features_Campaigns_Rests_RestGains"></a> Class RestGains

Namespace: [DndMcpAICsharpFun.Features.Campaigns.Rests](DndMcpAICsharpFun.Features.Campaigns.Rests.md)  
Assembly: DndMcpAICsharpFun.dll  

What a rest gives. `Slots` holds, per level, the slots given back (as
`Left`) of the total; `HitDice` the dice given back per size;
`ExtraHp` the hit points of the extra die, not part of `Hp`.

```csharp
public sealed record RestGains : IEquatable<RestGains>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[RestGains](DndMcpAICsharpFun.Features.Campaigns.Rests.RestGains.md)

#### Implements

[IEquatable<RestGains\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Campaigns_Rests_RestGains__ctor_System_Int32_System_Int32_System_Collections_Generic_IReadOnlyList_DndMcpAICsharpFun_Features_Campaigns_State_SlotsLeft__System_Int32_System_Collections_Generic_IReadOnlyDictionary_System_Int32_System_Int32__System_Int32_System_Collections_Generic_IReadOnlyList_DndMcpAICsharpFun_Features_Campaigns_Rests_CounterBack__System_Int32_"></a> RestGains\(int, int, IReadOnlyList<SlotsLeft\>, int, IReadOnlyDictionary<int, int\>, int, IReadOnlyList<CounterBack\>, int\)

What a rest gives. `Slots` holds, per level, the slots given back (as
`Left`) of the total; `HitDice` the dice given back per size;
`ExtraHp` the hit points of the extra die, not part of `Hp`.

```csharp
public RestGains(int Hp, int TempHpLost, IReadOnlyList<SlotsLeft> Slots, int PactSlots, IReadOnlyDictionary<int, int> HitDice, int Exhaustion, IReadOnlyList<CounterBack> Uses, int ExtraHp)
```

#### Parameters

`Hp` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`TempHpLost` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`Slots` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[SlotsLeft](DndMcpAICsharpFun.Features.Campaigns.State.SlotsLeft.md)\>

`PactSlots` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`HitDice` [IReadOnlyDictionary](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary\-2)<[int](https://learn.microsoft.com/dotnet/api/system.int32), [int](https://learn.microsoft.com/dotnet/api/system.int32)\>

`Exhaustion` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`Uses` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[CounterBack](DndMcpAICsharpFun.Features.Campaigns.Rests.CounterBack.md)\>

`ExtraHp` [int](https://learn.microsoft.com/dotnet/api/system.int32)

## Properties

### <a id="DndMcpAICsharpFun_Features_Campaigns_Rests_RestGains_Exhaustion"></a> Exhaustion

```csharp
public int Exhaustion { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Features_Campaigns_Rests_RestGains_ExtraHp"></a> ExtraHp

```csharp
public int ExtraHp { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Features_Campaigns_Rests_RestGains_HitDice"></a> HitDice

```csharp
public IReadOnlyDictionary<int, int> HitDice { get; init; }
```

#### Property Value

 [IReadOnlyDictionary](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary\-2)<[int](https://learn.microsoft.com/dotnet/api/system.int32), [int](https://learn.microsoft.com/dotnet/api/system.int32)\>

### <a id="DndMcpAICsharpFun_Features_Campaigns_Rests_RestGains_Hp"></a> Hp

```csharp
public int Hp { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Features_Campaigns_Rests_RestGains_Nothing"></a> Nothing

```csharp
public bool Nothing { get; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_Features_Campaigns_Rests_RestGains_PactSlots"></a> PactSlots

```csharp
public int PactSlots { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Features_Campaigns_Rests_RestGains_Slots"></a> Slots

```csharp
public IReadOnlyList<SlotsLeft> Slots { get; init; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[SlotsLeft](DndMcpAICsharpFun.Features.Campaigns.State.SlotsLeft.md)\>

### <a id="DndMcpAICsharpFun_Features_Campaigns_Rests_RestGains_TempHpLost"></a> TempHpLost

```csharp
public int TempHpLost { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Features_Campaigns_Rests_RestGains_Uses"></a> Uses

```csharp
public IReadOnlyList<CounterBack> Uses { get; init; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[CounterBack](DndMcpAICsharpFun.Features.Campaigns.Rests.CounterBack.md)\>

