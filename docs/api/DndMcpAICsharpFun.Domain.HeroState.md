# <a id="DndMcpAICsharpFun_Domain_HeroState"></a> Class HeroState

Namespace: [DndMcpAICsharpFun.Domain](DndMcpAICsharpFun.Domain.md)  
Assembly: DndMcpAICsharpFun.dll  

What a hero has used up, kept apart from the versions of its sheet: the sheet says how much there is, this says how
much is used. One row per hero.

```csharp
public sealed class HeroState
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[HeroState](DndMcpAICsharpFun.Domain.HeroState.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Fields

### <a id="DndMcpAICsharpFun_Domain_HeroState_SlotLevels"></a> SlotLevels

```csharp
public const int SlotLevels = 9
```

#### Field Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

## Properties

### <a id="DndMcpAICsharpFun_Domain_HeroState_Coins"></a> Coins

```csharp
public Coins Coins { get; set; }
```

#### Property Value

 [Coins](DndMcpAICsharpFun.Domain.Coins.md)

### <a id="DndMcpAICsharpFun_Domain_HeroState_Conditions"></a> Conditions

The marked conditions, without what they bring and never Exhaustion, which is a level of its own.

```csharp
public List<Condition> Conditions { get; set; }
```

#### Property Value

 [List](https://learn.microsoft.com/dotnet/api/system.collections.generic.list\-1)<[Condition](DndMcpAICsharpFun.Features.Combat.Condition.md)\>

### <a id="DndMcpAICsharpFun_Domain_HeroState_CurrentHp"></a> CurrentHp

```csharp
public int CurrentHp { get; set; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Domain_HeroState_Exhaustion"></a> Exhaustion

```csharp
public int Exhaustion { get; set; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Domain_HeroState_HeroId"></a> HeroId

```csharp
public long HeroId { get; set; }
```

#### Property Value

 [long](https://learn.microsoft.com/dotnet/api/system.int64)

### <a id="DndMcpAICsharpFun_Domain_HeroState_LastLongRestAt"></a> LastLongRestAt

```csharp
public DateTime? LastLongRestAt { get; set; }
```

#### Property Value

 [DateTime](https://learn.microsoft.com/dotnet/api/system.datetime)?

### <a id="DndMcpAICsharpFun_Domain_HeroState_OwnCounters"></a> OwnCounters

```csharp
public List<OwnCounter> OwnCounters { get; set; }
```

#### Property Value

 [List](https://learn.microsoft.com/dotnet/api/system.collections.generic.list\-1)<[OwnCounter](DndMcpAICsharpFun.Domain.OwnCounter.md)\>

### <a id="DndMcpAICsharpFun_Domain_HeroState_ShortRest"></a> ShortRest

The open short rest; null when there is none.

```csharp
public OpenShortRest? ShortRest { get; set; }
```

#### Property Value

 [OpenShortRest](DndMcpAICsharpFun.Domain.OpenShortRest.md)?

### <a id="DndMcpAICsharpFun_Domain_HeroState_SpentHitDice"></a> SpentHitDice

Spent Hit Dice: die size to number spent.

```csharp
public Dictionary<int, int> SpentHitDice { get; set; }
```

#### Property Value

 [Dictionary](https://learn.microsoft.com/dotnet/api/system.collections.generic.dictionary\-2)<[int](https://learn.microsoft.com/dotnet/api/system.int32), [int](https://learn.microsoft.com/dotnet/api/system.int32)\>

### <a id="DndMcpAICsharpFun_Domain_HeroState_TempHp"></a> TempHp

```csharp
public int TempHp { get; set; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Domain_HeroState_UpdatedAt"></a> UpdatedAt

```csharp
public DateTime UpdatedAt { get; set; }
```

#### Property Value

 [DateTime](https://learn.microsoft.com/dotnet/api/system.datetime)

### <a id="DndMcpAICsharpFun_Domain_HeroState_UsedFeatures"></a> UsedFeatures

Used counters of the books, by their key; one that is full has no entry.

```csharp
public Dictionary<string, FeatureSpent> UsedFeatures { get; set; }
```

#### Property Value

 [Dictionary](https://learn.microsoft.com/dotnet/api/system.collections.generic.dictionary\-2)<[string](https://learn.microsoft.com/dotnet/api/system.string), [FeatureSpent](DndMcpAICsharpFun.Domain.FeatureSpent.md)\>

### <a id="DndMcpAICsharpFun_Domain_HeroState_UsedPactSlots"></a> UsedPactSlots

```csharp
public int UsedPactSlots { get; set; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Domain_HeroState_UsedSlots"></a> UsedSlots

Used spell slots of levels 1 to 9, Pact Magic not included.

```csharp
public int[] UsedSlots { get; set; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)\[\]

