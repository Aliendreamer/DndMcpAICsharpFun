# <a id="DndMcpAICsharpFun_Features_Campaigns_Rests_HeroRestRead"></a> Class HeroRestRead

Namespace: [DndMcpAICsharpFun.Features.Campaigns.Rests](DndMcpAICsharpFun.Features.Campaigns.Rests.md)  
Assembly: DndMcpAICsharpFun.dll  

What a hero's rest buttons and dialogs show. `StateStamp` is handed back to a long rest.

```csharp
public sealed record HeroRestRead : IEquatable<HeroRestRead>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[HeroRestRead](DndMcpAICsharpFun.Features.Campaigns.Rests.HeroRestRead.md)

#### Implements

[IEquatable<HeroRestRead\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Campaigns_Rests_HeroRestRead__ctor_DndMcpAICsharpFun_Domain_OpenShortRest_System_Nullable_System_DateTime__System_DateTime_System_Int32_DndMcpAICsharpFun_Domain_DndVersion_DndMcpAICsharpFun_Features_Campaigns_Rests_RestGains_DndMcpAICsharpFun_Features_Campaigns_Rests_RestGains_DndMcpAICsharpFun_Features_Campaigns_Rests_RestRefusal_DndMcpAICsharpFun_Features_Campaigns_Rests_RestRefusal_System_Collections_Generic_IReadOnlyList_DndMcpAICsharpFun_Features_Campaigns_Rests_SlotChoice__System_Collections_Generic_IReadOnlyList_DndMcpAICsharpFun_Features_Campaigns_Rests_PointChoice__DndMcpAICsharpFun_Features_Campaigns_Rests_ExtraDieChoice_"></a> HeroRestRead\(OpenShortRest?, DateTime?, DateTime, int, DndVersion, RestGains, RestGains, RestRefusal, RestRefusal, IReadOnlyList<SlotChoice\>, IReadOnlyList<PointChoice\>, ExtraDieChoice?\)

What a hero's rest buttons and dialogs show. `StateStamp` is handed back to a long rest.

```csharp
public HeroRestRead(OpenShortRest? Open, DateTime? LastLongRestAt, DateTime StateStamp, int HitDiceBack, DndVersion Edition, RestGains LongPreview, RestGains ShortPreview, RestRefusal LongRefusal, RestRefusal ShortRefusal, IReadOnlyList<SlotChoice> SlotChoices, IReadOnlyList<PointChoice> PointChoices, ExtraDieChoice? ExtraDie)
```

#### Parameters

`Open` [OpenShortRest](DndMcpAICsharpFun.Domain.OpenShortRest.md)?

`LastLongRestAt` [DateTime](https://learn.microsoft.com/dotnet/api/system.datetime)?

`StateStamp` [DateTime](https://learn.microsoft.com/dotnet/api/system.datetime)

`HitDiceBack` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`Edition` [DndVersion](DndMcpAICsharpFun.Domain.DndVersion.md)

`LongPreview` [RestGains](DndMcpAICsharpFun.Features.Campaigns.Rests.RestGains.md)

`ShortPreview` [RestGains](DndMcpAICsharpFun.Features.Campaigns.Rests.RestGains.md)

`LongRefusal` [RestRefusal](DndMcpAICsharpFun.Features.Campaigns.Rests.RestRefusal.md)

`ShortRefusal` [RestRefusal](DndMcpAICsharpFun.Features.Campaigns.Rests.RestRefusal.md)

`SlotChoices` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[SlotChoice](DndMcpAICsharpFun.Features.Campaigns.Rests.SlotChoice.md)\>

`PointChoices` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[PointChoice](DndMcpAICsharpFun.Features.Campaigns.Rests.PointChoice.md)\>

`ExtraDie` [ExtraDieChoice](DndMcpAICsharpFun.Features.Campaigns.Rests.ExtraDieChoice.md)?

## Properties

### <a id="DndMcpAICsharpFun_Features_Campaigns_Rests_HeroRestRead_Edition"></a> Edition

```csharp
public DndVersion Edition { get; init; }
```

#### Property Value

 [DndVersion](DndMcpAICsharpFun.Domain.DndVersion.md)

### <a id="DndMcpAICsharpFun_Features_Campaigns_Rests_HeroRestRead_ExtraDie"></a> ExtraDie

```csharp
public ExtraDieChoice? ExtraDie { get; init; }
```

#### Property Value

 [ExtraDieChoice](DndMcpAICsharpFun.Features.Campaigns.Rests.ExtraDieChoice.md)?

### <a id="DndMcpAICsharpFun_Features_Campaigns_Rests_HeroRestRead_HitDiceBack"></a> HitDiceBack

```csharp
public int HitDiceBack { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Features_Campaigns_Rests_HeroRestRead_LastLongRestAt"></a> LastLongRestAt

```csharp
public DateTime? LastLongRestAt { get; init; }
```

#### Property Value

 [DateTime](https://learn.microsoft.com/dotnet/api/system.datetime)?

### <a id="DndMcpAICsharpFun_Features_Campaigns_Rests_HeroRestRead_LongPreview"></a> LongPreview

```csharp
public RestGains LongPreview { get; init; }
```

#### Property Value

 [RestGains](DndMcpAICsharpFun.Features.Campaigns.Rests.RestGains.md)

### <a id="DndMcpAICsharpFun_Features_Campaigns_Rests_HeroRestRead_LongRefusal"></a> LongRefusal

```csharp
public RestRefusal LongRefusal { get; init; }
```

#### Property Value

 [RestRefusal](DndMcpAICsharpFun.Features.Campaigns.Rests.RestRefusal.md)

### <a id="DndMcpAICsharpFun_Features_Campaigns_Rests_HeroRestRead_Open"></a> Open

```csharp
public OpenShortRest? Open { get; init; }
```

#### Property Value

 [OpenShortRest](DndMcpAICsharpFun.Domain.OpenShortRest.md)?

### <a id="DndMcpAICsharpFun_Features_Campaigns_Rests_HeroRestRead_PointChoices"></a> PointChoices

```csharp
public IReadOnlyList<PointChoice> PointChoices { get; init; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[PointChoice](DndMcpAICsharpFun.Features.Campaigns.Rests.PointChoice.md)\>

### <a id="DndMcpAICsharpFun_Features_Campaigns_Rests_HeroRestRead_ShortPreview"></a> ShortPreview

```csharp
public RestGains ShortPreview { get; init; }
```

#### Property Value

 [RestGains](DndMcpAICsharpFun.Features.Campaigns.Rests.RestGains.md)

### <a id="DndMcpAICsharpFun_Features_Campaigns_Rests_HeroRestRead_ShortRefusal"></a> ShortRefusal

```csharp
public RestRefusal ShortRefusal { get; init; }
```

#### Property Value

 [RestRefusal](DndMcpAICsharpFun.Features.Campaigns.Rests.RestRefusal.md)

### <a id="DndMcpAICsharpFun_Features_Campaigns_Rests_HeroRestRead_SlotChoices"></a> SlotChoices

```csharp
public IReadOnlyList<SlotChoice> SlotChoices { get; init; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[SlotChoice](DndMcpAICsharpFun.Features.Campaigns.Rests.SlotChoice.md)\>

### <a id="DndMcpAICsharpFun_Features_Campaigns_Rests_HeroRestRead_StateStamp"></a> StateStamp

```csharp
public DateTime StateStamp { get; init; }
```

#### Property Value

 [DateTime](https://learn.microsoft.com/dotnet/api/system.datetime)

