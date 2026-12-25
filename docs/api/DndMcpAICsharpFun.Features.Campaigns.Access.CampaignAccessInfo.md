# <a id="DndMcpAICsharpFun_Features_Campaigns_Access_CampaignAccessInfo"></a> Class CampaignAccessInfo

Namespace: [DndMcpAICsharpFun.Features.Campaigns.Access](DndMcpAICsharpFun.Features.Campaigns.Access.md)  
Assembly: DndMcpAICsharpFun.dll  

What one user may do in one campaign, answered by `CampaignPermissions` so the app and the database agree.

```csharp
public sealed record CampaignAccessInfo : IEquatable<CampaignAccessInfo>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[CampaignAccessInfo](DndMcpAICsharpFun.Features.Campaigns.Access.CampaignAccessInfo.md)

#### Implements

[IEquatable<CampaignAccessInfo\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Campaigns_Access_CampaignAccessInfo__ctor_System_Int64_System_Int64_System_Nullable_DndMcpAICsharpFun_Domain_CampaignRole__System_Boolean_System_Boolean_System_Boolean_DndMcpAICsharpFun_Domain_DndVersion_System_Boolean_System_Boolean_System_Boolean_"></a> CampaignAccessInfo\(long, long, CampaignRole?, bool, bool, bool, DndVersion, bool, bool, bool\)

What one user may do in one campaign, answered by `CampaignPermissions` so the app and the database agree.

```csharp
public CampaignAccessInfo(long CampaignId, long OwnerUserId, CampaignRole? Role, bool IsAdmin, bool IsPublic, bool IsArchived, DndVersion Edition, bool UsesBastions, bool IsMember, bool UsesEncumbrance = false)
```

#### Parameters

`CampaignId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`OwnerUserId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`Role` [CampaignRole](DndMcpAICsharpFun.Domain.CampaignRole.md)?

`IsAdmin` [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

`IsPublic` [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

`IsArchived` [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

`Edition` [DndVersion](DndMcpAICsharpFun.Domain.DndVersion.md)

`UsesBastions` [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

`IsMember` [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

`UsesEncumbrance` [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

## Properties

### <a id="DndMcpAICsharpFun_Features_Campaigns_Access_CampaignAccessInfo_CampaignId"></a> CampaignId

```csharp
public long CampaignId { get; init; }
```

#### Property Value

 [long](https://learn.microsoft.com/dotnet/api/system.int64)

### <a id="DndMcpAICsharpFun_Features_Campaigns_Access_CampaignAccessInfo_CanRunSessionPrep"></a> CanRunSessionPrep

```csharp
public bool CanRunSessionPrep { get; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_Features_Campaigns_Access_CampaignAccessInfo_CanSee"></a> CanSee

```csharp
public bool CanSee { get; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_Features_Campaigns_Access_CampaignAccessInfo_CanUseInChat"></a> CanUseInChat

```csharp
public bool CanUseInChat { get; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_Features_Campaigns_Access_CampaignAccessInfo_Edition"></a> Edition

```csharp
public DndVersion Edition { get; init; }
```

#### Property Value

 [DndVersion](DndMcpAICsharpFun.Domain.DndVersion.md)

### <a id="DndMcpAICsharpFun_Features_Campaigns_Access_CampaignAccessInfo_IsAdmin"></a> IsAdmin

```csharp
public bool IsAdmin { get; init; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_Features_Campaigns_Access_CampaignAccessInfo_IsArchived"></a> IsArchived

```csharp
public bool IsArchived { get; init; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_Features_Campaigns_Access_CampaignAccessInfo_IsFrozen"></a> IsFrozen

```csharp
public bool IsFrozen { get; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_Features_Campaigns_Access_CampaignAccessInfo_IsMember"></a> IsMember

```csharp
public bool IsMember { get; init; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_Features_Campaigns_Access_CampaignAccessInfo_IsPublic"></a> IsPublic

```csharp
public bool IsPublic { get; init; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_Features_Campaigns_Access_CampaignAccessInfo_OwnerUserId"></a> OwnerUserId

```csharp
public long OwnerUserId { get; init; }
```

#### Property Value

 [long](https://learn.microsoft.com/dotnet/api/system.int64)

### <a id="DndMcpAICsharpFun_Features_Campaigns_Access_CampaignAccessInfo_Role"></a> Role

```csharp
public CampaignRole? Role { get; init; }
```

#### Property Value

 [CampaignRole](DndMcpAICsharpFun.Domain.CampaignRole.md)?

### <a id="DndMcpAICsharpFun_Features_Campaigns_Access_CampaignAccessInfo_UsesBastions"></a> UsesBastions

```csharp
public bool UsesBastions { get; init; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_Features_Campaigns_Access_CampaignAccessInfo_UsesEncumbrance"></a> UsesEncumbrance

```csharp
public bool UsesEncumbrance { get; init; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_Features_Campaigns_Access_CampaignAccessInfo_Viewer"></a> Viewer

```csharp
public CampaignViewer Viewer { get; }
```

#### Property Value

 [CampaignViewer](DndMcpAICsharpFun.Features.Campaigns.Access.CampaignViewer.md)

## Methods

### <a id="DndMcpAICsharpFun_Features_Campaigns_Access_CampaignAccessInfo_CanEdit_DndMcpAICsharpFun_Features_Campaigns_Access_CampaignTable_DndMcpAICsharpFun_Features_Campaigns_Access_RowOwner_"></a> CanEdit\(CampaignTable, RowOwner\)

```csharp
public bool CanEdit(CampaignTable table, RowOwner row)
```

#### Parameters

`table` [CampaignTable](DndMcpAICsharpFun.Features.Campaigns.Access.CampaignTable.md)

`row` [RowOwner](DndMcpAICsharpFun.Features.Campaigns.Access.RowOwner.md)

#### Returns

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

