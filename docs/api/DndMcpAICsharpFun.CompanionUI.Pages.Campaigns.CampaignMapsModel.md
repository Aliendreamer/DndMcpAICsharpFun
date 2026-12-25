# <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_CampaignMapsModel"></a> Class CampaignMapsModel

Namespace: [DndMcpAICsharpFun.CompanionUI.Pages.Campaigns](DndMcpAICsharpFun.CompanionUI.Pages.Campaigns.md)  
Assembly: DndMcpAICsharpFun.dll  

The decisions and words of a campaign's Maps tab, kept out of the markup.

```csharp
public sealed class CampaignMapsModel
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[CampaignMapsModel](DndMcpAICsharpFun.CompanionUI.Pages.Campaigns.CampaignMapsModel.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_CampaignMapsModel__ctor_DndMcpAICsharpFun_Features_Campaigns_Access_CampaignAccessInfo_"></a> CampaignMapsModel\(CampaignAccessInfo\)

The decisions and words of a campaign's Maps tab, kept out of the markup.

```csharp
public CampaignMapsModel(CampaignAccessInfo initial)
```

#### Parameters

`initial` [CampaignAccessInfo](DndMcpAICsharpFun.Features.Campaigns.Access.CampaignAccessInfo.md)

## Fields

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_CampaignMapsModel_AddMapText"></a> AddMapText

```csharp
public const string AddMapText = "+ Add map"
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_CampaignMapsModel_ChangeRefusedText"></a> ChangeRefusedText

```csharp
public const string ChangeRefusedText = "That change wasn't saved. The map may be gone, or you can't change it any more."
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_CampaignMapsModel_FullText"></a> FullText

```csharp
public const string FullText = "A campaign holds at most 100 maps. Remove one first."
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_CampaignMapsModel_LibraryEmptyText"></a> LibraryEmptyText

```csharp
public const string LibraryEmptyText = "Your library is empty."
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_CampaignMapsModel_NoMapsText"></a> NoMapsText

```csharp
public const string NoMapsText = "No maps yet."
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_CampaignMapsModel_NoStorageText"></a> NoStorageText

```csharp
public const string NoStorageText = "Maps are not available: the picture storage is not set up."
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_CampaignMapsModel_NotAllowedText"></a> NotAllowedText

```csharp
public const string NotAllowedText = "You can't change this campaign's maps."
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_CampaignMapsModel_NothingShownText"></a> NothingShownText

```csharp
public const string NothingShownText = "The DM has not shown a map yet."
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_CampaignMapsModel_PickerTitle"></a> PickerTitle

```csharp
public const string PickerTitle = "Add from your library"
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_CampaignMapsModel_RemoveConfirmText"></a> RemoveConfirmText

```csharp
public const string RemoveConfirmText = "Remove this map from the campaign? It stays in its owner's library."
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

## Properties

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_CampaignMapsModel_CanWrite"></a> CanWrite

```csharp
public bool CanWrite { get; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_CampaignMapsModel_EmptyText"></a> EmptyText

```csharp
public string EmptyText { get; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_CampaignMapsModel_ReadsHidden"></a> ReadsHidden

The Owner and Co-DMs read hidden maps, in an archived campaign too.

```csharp
public bool ReadsHidden { get; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

## Methods

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_CampaignMapsModel_BeginAccessRead"></a> BeginAccessRead\(\)

```csharp
public long BeginAccessRead()
```

#### Returns

 [long](https://learn.microsoft.com/dotnet/api/system.int64)

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_CampaignMapsModel_ShowSwitch_System_Collections_Generic_IReadOnlyList_DndMcpAICsharpFun_Features_Maps_CampaignMapView__System_Int64_System_Boolean_System_Boolean_"></a> ShowSwitch\(IReadOnlyList<CampaignMapView\>, long, bool, bool\)

What a tick will do, shown before it is saved so that the next read can put a box back: a map on the table is shown,
a hidden one is not on the table, and one map lies there.

```csharp
public static void ShowSwitch(IReadOnlyList<CampaignMapView> maps, long mapId, bool onTableBox, bool value)
```

#### Parameters

`maps` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[CampaignMapView](DndMcpAICsharpFun.Features.Maps.CampaignMapView.md)\>

`mapId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`onTableBox` [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

`value` [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_CampaignMapsModel_TryUpdate_DndMcpAICsharpFun_Features_Campaigns_Access_CampaignAccessInfo_System_Int64_"></a> TryUpdate\(CampaignAccessInfo, long\)

Takes an access answer read after `BeginAccessRead`, unless a newer one came first.

```csharp
public void TryUpdate(CampaignAccessInfo fresh, long ticket)
```

#### Parameters

`fresh` [CampaignAccessInfo](DndMcpAICsharpFun.Features.Campaigns.Access.CampaignAccessInfo.md)

`ticket` [long](https://learn.microsoft.com/dotnet/api/system.int64)

