# <a id="DndMcpAICsharpFun_Features_Bastions_BastionSummary"></a> Class BastionSummary

Namespace: [DndMcpAICsharpFun.Features.Bastions](DndMcpAICsharpFun.Features.Bastions.md)  
Assembly: DndMcpAICsharpFun.dll  

One row of the Bastions list.

```csharp
public sealed record BastionSummary : IEquatable<BastionSummary>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[BastionSummary](DndMcpAICsharpFun.Features.Bastions.BastionSummary.md)

#### Implements

[IEquatable<BastionSummary\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Bastions_BastionSummary__ctor_System_Int64_System_String_System_Collections_Generic_IReadOnlyList_System_String__System_String_System_Int32_System_Int32_System_Int32_System_Nullable_System_Int64__System_Int32_System_Int32_System_UInt32_"></a> BastionSummary\(long, string, IReadOnlyList<string\>, string?, int, int, int, long?, int, int, uint\)

One row of the Bastions list.

```csharp
public BastionSummary(long Id, string Name, IReadOnlyList<string> HeroNames, string? CampaignName, int SpecialUsed, int SpecialTotal, int SpecialFlagged = 0, long? CampaignId = null, int Day = 0, int StoreItems = 0, uint Version = 0)
```

#### Parameters

`Id` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`Name` [string](https://learn.microsoft.com/dotnet/api/system.string)

`HeroNames` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>

`CampaignName` [string](https://learn.microsoft.com/dotnet/api/system.string)?

`SpecialUsed` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`SpecialTotal` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`SpecialFlagged` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`CampaignId` [long](https://learn.microsoft.com/dotnet/api/system.int64)?

`Day` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`StoreItems` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`Version` [uint](https://learn.microsoft.com/dotnet/api/system.uint32)

## Properties

### <a id="DndMcpAICsharpFun_Features_Bastions_BastionSummary_CampaignId"></a> CampaignId

```csharp
public long? CampaignId { get; init; }
```

#### Property Value

 [long](https://learn.microsoft.com/dotnet/api/system.int64)?

### <a id="DndMcpAICsharpFun_Features_Bastions_BastionSummary_CampaignName"></a> CampaignName

```csharp
public string? CampaignName { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)?

### <a id="DndMcpAICsharpFun_Features_Bastions_BastionSummary_Day"></a> Day

```csharp
public int Day { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Features_Bastions_BastionSummary_HeroNames"></a> HeroNames

```csharp
public IReadOnlyList<string> HeroNames { get; init; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>

### <a id="DndMcpAICsharpFun_Features_Bastions_BastionSummary_Id"></a> Id

```csharp
public long Id { get; init; }
```

#### Property Value

 [long](https://learn.microsoft.com/dotnet/api/system.int64)

### <a id="DndMcpAICsharpFun_Features_Bastions_BastionSummary_Name"></a> Name

```csharp
public string Name { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_Bastions_BastionSummary_SpecialFlagged"></a> SpecialFlagged

```csharp
public int SpecialFlagged { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Features_Bastions_BastionSummary_SpecialTotal"></a> SpecialTotal

```csharp
public int SpecialTotal { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Features_Bastions_BastionSummary_SpecialUsed"></a> SpecialUsed

```csharp
public int SpecialUsed { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Features_Bastions_BastionSummary_StoreItems"></a> StoreItems

```csharp
public int StoreItems { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Features_Bastions_BastionSummary_Version"></a> Version

```csharp
public uint Version { get; init; }
```

#### Property Value

 [uint](https://learn.microsoft.com/dotnet/api/system.uint32)

