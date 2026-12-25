# <a id="DndMcpAICsharpFun_Features_Combat_Live_RollDice"></a> Class RollDice

Namespace: [DndMcpAICsharpFun.Features.Combat.Live](DndMcpAICsharpFun.Features.Combat.Live.md)  
Assembly: DndMcpAICsharpFun.dll  

One roll. The pool, the bonus and the log text were made and checked by <code>RollService</code>; the actor
rolls the faces itself. <code class="paramref">NoDice</code> is an automatic failure: nothing is rolled. A roll that is
<code class="paramref">Final</code> can never be rerolled (a death save), and a <code class="paramref">Hidden</code> one is the DMs' only.
Answers `RollReply`.

```csharp
public sealed record RollDice : IRollMessage, IExpiring, ITableMessage, IEquatable<RollDice>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[RollDice](DndMcpAICsharpFun.Features.Combat.Live.RollDice.md)

#### Implements

[IRollMessage](DndMcpAICsharpFun.Features.Combat.Live.IRollMessage.md), 
[IExpiring](DndMcpAICsharpFun.Features.Combat.Live.IExpiring.md), 
[ITableMessage](DndMcpAICsharpFun.Features.Combat.Live.ITableMessage.md), 
[IEquatable<RollDice\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Combat_Live_RollDice__ctor_System_Int64_DndMcpAICsharpFun_Features_Combat_Live_FightCaller_DndMcpAICsharpFun_Features_Dice_DicePool_DndMcpAICsharpFun_Features_Campaigns_RollLogPayload_System_String_System_Nullable_System_DateTimeOffset__System_Collections_Generic_IReadOnlyList_DndMcpAICsharpFun_Features_Dice_RollBuff__System_Boolean_System_Boolean_System_Boolean_"></a> RollDice\(long, FightCaller, DicePool, RollLogPayload, string, DateTimeOffset?, IReadOnlyList<RollBuff\>?, bool, bool, bool\)

One roll. The pool, the bonus and the log text were made and checked by <code>RollService</code>; the actor
rolls the faces itself. <code class="paramref">NoDice</code> is an automatic failure: nothing is rolled. A roll that is
<code class="paramref">Final</code> can never be rerolled (a death save), and a <code class="paramref">Hidden</code> one is the DMs' only.
Answers `RollReply`.

```csharp
public RollDice(long CampaignId, FightCaller Caller, DicePool Pool, RollLogPayload Payload, string Label, DateTimeOffset? Deadline = null, IReadOnlyList<RollBuff>? Buffs = null, bool NoDice = false, bool Final = false, bool Hidden = false)
```

#### Parameters

`CampaignId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`Caller` [FightCaller](DndMcpAICsharpFun.Features.Combat.Live.FightCaller.md)

`Pool` [DicePool](DndMcpAICsharpFun.Features.Dice.DicePool.md)

`Payload` [RollLogPayload](DndMcpAICsharpFun.Features.Campaigns.RollLogPayload.md)

`Label` [string](https://learn.microsoft.com/dotnet/api/system.string)

`Deadline` [DateTimeOffset](https://learn.microsoft.com/dotnet/api/system.datetimeoffset)?

`Buffs` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[RollBuff](DndMcpAICsharpFun.Features.Dice.RollBuff.md)\>?

`NoDice` [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

`Final` [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

`Hidden` [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

## Properties

### <a id="DndMcpAICsharpFun_Features_Combat_Live_RollDice_Buffs"></a> Buffs

```csharp
public IReadOnlyList<RollBuff>? Buffs { get; init; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[RollBuff](DndMcpAICsharpFun.Features.Dice.RollBuff.md)\>?

### <a id="DndMcpAICsharpFun_Features_Combat_Live_RollDice_Caller"></a> Caller

```csharp
public FightCaller Caller { get; init; }
```

#### Property Value

 [FightCaller](DndMcpAICsharpFun.Features.Combat.Live.FightCaller.md)

### <a id="DndMcpAICsharpFun_Features_Combat_Live_RollDice_CampaignId"></a> CampaignId

```csharp
public long CampaignId { get; init; }
```

#### Property Value

 [long](https://learn.microsoft.com/dotnet/api/system.int64)

### <a id="DndMcpAICsharpFun_Features_Combat_Live_RollDice_Deadline"></a> Deadline

```csharp
public DateTimeOffset? Deadline { get; init; }
```

#### Property Value

 [DateTimeOffset](https://learn.microsoft.com/dotnet/api/system.datetimeoffset)?

### <a id="DndMcpAICsharpFun_Features_Combat_Live_RollDice_Final"></a> Final

```csharp
public bool Final { get; init; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_Features_Combat_Live_RollDice_Hidden"></a> Hidden

```csharp
public bool Hidden { get; init; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_Features_Combat_Live_RollDice_Label"></a> Label

```csharp
public string Label { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_Combat_Live_RollDice_NoDice"></a> NoDice

```csharp
public bool NoDice { get; init; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_Features_Combat_Live_RollDice_Payload"></a> Payload

```csharp
public RollLogPayload Payload { get; init; }
```

#### Property Value

 [RollLogPayload](DndMcpAICsharpFun.Features.Campaigns.RollLogPayload.md)

### <a id="DndMcpAICsharpFun_Features_Combat_Live_RollDice_Pool"></a> Pool

```csharp
public DicePool Pool { get; init; }
```

#### Property Value

 [DicePool](DndMcpAICsharpFun.Features.Dice.DicePool.md)

