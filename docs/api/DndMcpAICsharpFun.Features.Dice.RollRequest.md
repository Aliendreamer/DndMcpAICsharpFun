# <a id="DndMcpAICsharpFun_Features_Dice_RollRequest"></a> Class RollRequest

Namespace: [DndMcpAICsharpFun.Features.Dice](DndMcpAICsharpFun.Features.Dice.md)  
Assembly: DndMcpAICsharpFun.dll  

What a page asks for. It holds no faces and no total: only the server rolls.

```csharp
public sealed record RollRequest : IEquatable<RollRequest>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[RollRequest](DndMcpAICsharpFun.Features.Dice.RollRequest.md)

#### Implements

[IEquatable<RollRequest\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Dice_RollRequest__ctor_System_Collections_Generic_IReadOnlyDictionary_System_Int32_System_Int32__DndMcpAICsharpFun_Features_Dice_RollMode_DndMcpAICsharpFun_Features_Dice_RollPurpose_System_Nullable_System_Int64__System_Nullable_System_Boolean__System_Collections_Generic_IReadOnlySet_DndMcpAICsharpFun_Features_Dice_RollBuff__"></a> RollRequest\(IReadOnlyDictionary<int, int\>, RollMode, RollPurpose, long?, bool?, IReadOnlySet<RollBuff\>?\)

What a page asks for. It holds no faces and no total: only the server rolls.

```csharp
public RollRequest(IReadOnlyDictionary<int, int> Counts, RollMode Mode, RollPurpose Purpose, long? HeroId, bool? OneWeaponInHand = null, IReadOnlySet<RollBuff>? Buffs = null)
```

#### Parameters

`Counts` [IReadOnlyDictionary](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary\-2)<[int](https://learn.microsoft.com/dotnet/api/system.int32), [int](https://learn.microsoft.com/dotnet/api/system.int32)\>

`Mode` [RollMode](DndMcpAICsharpFun.Features.Dice.RollMode.md)

`Purpose` [RollPurpose](DndMcpAICsharpFun.Features.Dice.RollPurpose.md)

`HeroId` [long](https://learn.microsoft.com/dotnet/api/system.int64)?

`OneWeaponInHand` [bool](https://learn.microsoft.com/dotnet/api/system.boolean)?

`Buffs` [IReadOnlySet](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlyset\-1)<[RollBuff](DndMcpAICsharpFun.Features.Dice.RollBuff.md)\>?

## Properties

### <a id="DndMcpAICsharpFun_Features_Dice_RollRequest_Buffs"></a> Buffs

```csharp
public IReadOnlySet<RollBuff>? Buffs { get; init; }
```

#### Property Value

 [IReadOnlySet](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlyset\-1)<[RollBuff](DndMcpAICsharpFun.Features.Dice.RollBuff.md)\>?

### <a id="DndMcpAICsharpFun_Features_Dice_RollRequest_Counts"></a> Counts

```csharp
public IReadOnlyDictionary<int, int> Counts { get; init; }
```

#### Property Value

 [IReadOnlyDictionary](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary\-2)<[int](https://learn.microsoft.com/dotnet/api/system.int32), [int](https://learn.microsoft.com/dotnet/api/system.int32)\>

### <a id="DndMcpAICsharpFun_Features_Dice_RollRequest_HeroId"></a> HeroId

```csharp
public long? HeroId { get; init; }
```

#### Property Value

 [long](https://learn.microsoft.com/dotnet/api/system.int64)?

### <a id="DndMcpAICsharpFun_Features_Dice_RollRequest_Mode"></a> Mode

```csharp
public RollMode Mode { get; init; }
```

#### Property Value

 [RollMode](DndMcpAICsharpFun.Features.Dice.RollMode.md)

### <a id="DndMcpAICsharpFun_Features_Dice_RollRequest_OneWeaponInHand"></a> OneWeaponInHand

```csharp
public bool? OneWeaponInHand { get; init; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)?

### <a id="DndMcpAICsharpFun_Features_Dice_RollRequest_Purpose"></a> Purpose

```csharp
public RollPurpose Purpose { get; init; }
```

#### Property Value

 [RollPurpose](DndMcpAICsharpFun.Features.Dice.RollPurpose.md)

