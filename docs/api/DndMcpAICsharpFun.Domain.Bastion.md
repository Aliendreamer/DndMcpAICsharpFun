# <a id="DndMcpAICsharpFun_Domain_Bastion"></a> Class Bastion

Namespace: [DndMcpAICsharpFun.Domain](DndMcpAICsharpFun.Domain.md)  
Assembly: DndMcpAICsharpFun.dll  

A 2024 DMG Bastion: its own record owned by a user (like heroes), optionally tied to one campaign.
Facilities and Stores persist as JSON columns; linked heroes live in `BastionHero` rows.

```csharp
public sealed class Bastion
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[Bastion](DndMcpAICsharpFun.Domain.Bastion.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Properties

### <a id="DndMcpAICsharpFun_Domain_Bastion_CampaignId"></a> CampaignId

```csharp
public long? CampaignId { get; set; }
```

#### Property Value

 [long](https://learn.microsoft.com/dotnet/api/system.int64)?

### <a id="DndMcpAICsharpFun_Domain_Bastion_CreatedAt"></a> CreatedAt

```csharp
public DateTime CreatedAt { get; set; }
```

#### Property Value

 [DateTime](https://learn.microsoft.com/dotnet/api/system.datetime)

### <a id="DndMcpAICsharpFun_Domain_Bastion_Day"></a> Day

```csharp
public int Day { get; set; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Domain_Bastion_FunLevel"></a> FunLevel

Level used for slots and qualification when the Bastion is not driven by linked heroes.

```csharp
public int FunLevel { get; set; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Domain_Bastion_FunTicks"></a> FunTicks

```csharp
public FocusTicks FunTicks { get; set; }
```

#### Property Value

 [FocusTicks](DndMcpAICsharpFun.Domain.FocusTicks.md)

### <a id="DndMcpAICsharpFun_Domain_Bastion_History"></a> History

```csharp
public List<BastionChange> History { get; set; }
```

#### Property Value

 [List](https://learn.microsoft.com/dotnet/api/system.collections.generic.list\-1)<[BastionChange](DndMcpAICsharpFun.Domain.BastionChange.md)\>

### <a id="DndMcpAICsharpFun_Domain_Bastion_Id"></a> Id

```csharp
public long Id { get; set; }
```

#### Property Value

 [long](https://learn.microsoft.com/dotnet/api/system.int64)

### <a id="DndMcpAICsharpFun_Domain_Bastion_Layout"></a> Layout

```csharp
public BastionLayout Layout { get; set; }
```

#### Property Value

 [BastionLayout](DndMcpAICsharpFun.Domain.BastionLayout.md)

### <a id="DndMcpAICsharpFun_Domain_Bastion_Name"></a> Name

```csharp
public string Name { get; set; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Domain_Bastion_StoreGold"></a> StoreGold

```csharp
public int StoreGold { get; set; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Domain_Bastion_Stores"></a> Stores

```csharp
public List<StoreItem> Stores { get; set; }
```

#### Property Value

 [List](https://learn.microsoft.com/dotnet/api/system.collections.generic.list\-1)<[StoreItem](DndMcpAICsharpFun.Domain.StoreItem.md)\>

### <a id="DndMcpAICsharpFun_Domain_Bastion_TurnDays"></a> TurnDays

```csharp
public int TurnDays { get; set; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Domain_Bastion_UserId"></a> UserId

```csharp
public long UserId { get; set; }
```

#### Property Value

 [long](https://learn.microsoft.com/dotnet/api/system.int64)

### <a id="DndMcpAICsharpFun_Domain_Bastion_Version"></a> Version

The row's version (PostgreSQL xmin): changes on every write, so a page holding an older one is stale.

```csharp
public uint Version { get; set; }
```

#### Property Value

 [uint](https://learn.microsoft.com/dotnet/api/system.uint32)

