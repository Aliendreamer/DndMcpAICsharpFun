# <a id="DndMcpAICsharpFun_Features_Campaigns_RollLogPayload"></a> Class RollLogPayload

Namespace: [DndMcpAICsharpFun.Features.Campaigns](DndMcpAICsharpFun.Features.Campaigns.md)  
Assembly: DndMcpAICsharpFun.dll  

```csharp
public sealed record RollLogPayload : IEquatable<RollLogPayload>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[RollLogPayload](DndMcpAICsharpFun.Features.Campaigns.RollLogPayload.md)

#### Implements

[IEquatable<RollLogPayload\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Campaigns_RollLogPayload__ctor_System_String_System_String_System_Int32_System_Collections_Generic_IReadOnlyList_System_Int32__System_Collections_Generic_IReadOnlyList_System_Int32__System_String_System_String_System_String_System_Collections_Generic_IReadOnlyList_DndMcpAICsharpFun_Features_Campaigns_RolledDieLog__System_Nullable_System_Int32__System_Boolean_System_Boolean_System_Nullable_System_Int64__System_Collections_Generic_IReadOnlyList_DndMcpAICsharpFun_Features_Campaigns_BuffDieLog__System_Nullable_System_Int32__System_Int32_System_Boolean_System_Collections_Generic_IReadOnlyList_DndMcpAICsharpFun_Features_Combat_Condition__System_Collections_Generic_IReadOnlyList_DndMcpAICsharpFun_Features_Combat_Condition__System_Collections_Generic_IReadOnlyList_DndMcpAICsharpFun_Features_Combat_Condition__System_Boolean_System_Boolean_"></a> RollLogPayload\(string, string, int, IReadOnlyList<int\>, IReadOnlyList<int\>, string, string?, string?, IReadOnlyList<RolledDieLog\>?, int?, bool, bool, long?, IReadOnlyList<BuffDieLog\>?, int?, int, bool, IReadOnlyList<Condition\>?, IReadOnlyList<Condition\>?, IReadOnlyList<Condition\>?, bool, bool\)

```csharp
public RollLogPayload(string Expression, string Breakdown, int Total, IReadOnlyList<int> Dice, IReadOnlyList<int> Kept, string Mode, string? Roller = null, string? Purpose = null, IReadOnlyList<RolledDieLog>? Pool = null, int? Bonus = null, bool BonusUnknown = false, bool Rerolled = false, long? HeroId = null, IReadOnlyList<BuffDieLog>? Buffs = null, int? Exhaustion = null, int ExhaustionPenalty = 0, bool AdvantageCancelled = false, IReadOnlyList<Condition>? AdvantageFrom = null, IReadOnlyList<Condition>? DisadvantageFrom = null, IReadOnlyList<Condition>? FailsFrom = null, bool ConditionsUnknown = false, bool HeavyLoad = false)
```

#### Parameters

`Expression` [string](https://learn.microsoft.com/dotnet/api/system.string)

`Breakdown` [string](https://learn.microsoft.com/dotnet/api/system.string)

`Total` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`Dice` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[int](https://learn.microsoft.com/dotnet/api/system.int32)\>

`Kept` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[int](https://learn.microsoft.com/dotnet/api/system.int32)\>

`Mode` [string](https://learn.microsoft.com/dotnet/api/system.string)

`Roller` [string](https://learn.microsoft.com/dotnet/api/system.string)?

`Purpose` [string](https://learn.microsoft.com/dotnet/api/system.string)?

`Pool` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[RolledDieLog](DndMcpAICsharpFun.Features.Campaigns.RolledDieLog.md)\>?

`Bonus` [int](https://learn.microsoft.com/dotnet/api/system.int32)?

`BonusUnknown` [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

`Rerolled` [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

`HeroId` [long](https://learn.microsoft.com/dotnet/api/system.int64)?

`Buffs` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[BuffDieLog](DndMcpAICsharpFun.Features.Campaigns.BuffDieLog.md)\>?

`Exhaustion` [int](https://learn.microsoft.com/dotnet/api/system.int32)?

`ExhaustionPenalty` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`AdvantageCancelled` [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

`AdvantageFrom` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[Condition](DndMcpAICsharpFun.Features.Combat.Condition.md)\>?

`DisadvantageFrom` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[Condition](DndMcpAICsharpFun.Features.Combat.Condition.md)\>?

`FailsFrom` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[Condition](DndMcpAICsharpFun.Features.Combat.Condition.md)\>?

`ConditionsUnknown` [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

`HeavyLoad` [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

## Properties

### <a id="DndMcpAICsharpFun_Features_Campaigns_RollLogPayload_AdvantageCancelled"></a> AdvantageCancelled

```csharp
public bool AdvantageCancelled { get; init; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_Features_Campaigns_RollLogPayload_AdvantageFrom"></a> AdvantageFrom

```csharp
[JsonConverter(typeof(ConditionNamesConverter))]
public IReadOnlyList<Condition>? AdvantageFrom { get; init; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[Condition](DndMcpAICsharpFun.Features.Combat.Condition.md)\>?

### <a id="DndMcpAICsharpFun_Features_Campaigns_RollLogPayload_Bonus"></a> Bonus

```csharp
public int? Bonus { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)?

### <a id="DndMcpAICsharpFun_Features_Campaigns_RollLogPayload_BonusUnknown"></a> BonusUnknown

```csharp
public bool BonusUnknown { get; init; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_Features_Campaigns_RollLogPayload_Breakdown"></a> Breakdown

```csharp
public string Breakdown { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_Campaigns_RollLogPayload_Buffs"></a> Buffs

```csharp
public IReadOnlyList<BuffDieLog>? Buffs { get; init; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[BuffDieLog](DndMcpAICsharpFun.Features.Campaigns.BuffDieLog.md)\>?

### <a id="DndMcpAICsharpFun_Features_Campaigns_RollLogPayload_ConditionsUnknown"></a> ConditionsUnknown

```csharp
public bool ConditionsUnknown { get; init; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_Features_Campaigns_RollLogPayload_Dice"></a> Dice

```csharp
public IReadOnlyList<int> Dice { get; init; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[int](https://learn.microsoft.com/dotnet/api/system.int32)\>

### <a id="DndMcpAICsharpFun_Features_Campaigns_RollLogPayload_DisadvantageFrom"></a> DisadvantageFrom

```csharp
[JsonConverter(typeof(ConditionNamesConverter))]
public IReadOnlyList<Condition>? DisadvantageFrom { get; init; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[Condition](DndMcpAICsharpFun.Features.Combat.Condition.md)\>?

### <a id="DndMcpAICsharpFun_Features_Campaigns_RollLogPayload_Exhaustion"></a> Exhaustion

```csharp
public int? Exhaustion { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)?

### <a id="DndMcpAICsharpFun_Features_Campaigns_RollLogPayload_ExhaustionPenalty"></a> ExhaustionPenalty

```csharp
public int ExhaustionPenalty { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Features_Campaigns_RollLogPayload_Expression"></a> Expression

```csharp
public string Expression { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_Campaigns_RollLogPayload_FailsFrom"></a> FailsFrom

```csharp
[JsonConverter(typeof(ConditionNamesConverter))]
public IReadOnlyList<Condition>? FailsFrom { get; init; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[Condition](DndMcpAICsharpFun.Features.Combat.Condition.md)\>?

### <a id="DndMcpAICsharpFun_Features_Campaigns_RollLogPayload_HeavyLoad"></a> HeavyLoad

```csharp
public bool HeavyLoad { get; init; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_Features_Campaigns_RollLogPayload_HeroId"></a> HeroId

```csharp
public long? HeroId { get; init; }
```

#### Property Value

 [long](https://learn.microsoft.com/dotnet/api/system.int64)?

### <a id="DndMcpAICsharpFun_Features_Campaigns_RollLogPayload_Kept"></a> Kept

```csharp
public IReadOnlyList<int> Kept { get; init; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[int](https://learn.microsoft.com/dotnet/api/system.int32)\>

### <a id="DndMcpAICsharpFun_Features_Campaigns_RollLogPayload_Mode"></a> Mode

```csharp
public string Mode { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_Campaigns_RollLogPayload_Pool"></a> Pool

```csharp
public IReadOnlyList<RolledDieLog>? Pool { get; init; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[RolledDieLog](DndMcpAICsharpFun.Features.Campaigns.RolledDieLog.md)\>?

### <a id="DndMcpAICsharpFun_Features_Campaigns_RollLogPayload_Purpose"></a> Purpose

```csharp
public string? Purpose { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)?

### <a id="DndMcpAICsharpFun_Features_Campaigns_RollLogPayload_Rerolled"></a> Rerolled

```csharp
public bool Rerolled { get; init; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_Features_Campaigns_RollLogPayload_Roller"></a> Roller

```csharp
public string? Roller { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)?

### <a id="DndMcpAICsharpFun_Features_Campaigns_RollLogPayload_Total"></a> Total

```csharp
public int Total { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

