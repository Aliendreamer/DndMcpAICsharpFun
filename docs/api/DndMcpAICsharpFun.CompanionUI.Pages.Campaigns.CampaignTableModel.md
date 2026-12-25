# <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_CampaignTableModel"></a> Class CampaignTableModel

Namespace: [DndMcpAICsharpFun.CompanionUI.Pages.Campaigns](DndMcpAICsharpFun.CompanionUI.Pages.Campaigns.md)  
Assembly: DndMcpAICsharpFun.dll  

Which panels of the game table a role gets: Owner and Co-DM everything, a Player the dice and the log, a Viewer the log (R12).

```csharp
public sealed class CampaignTableModel
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[CampaignTableModel](DndMcpAICsharpFun.CompanionUI.Pages.Campaigns.CampaignTableModel.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_CampaignTableModel__ctor_DndMcpAICsharpFun_Features_Campaigns_Access_CampaignAccessInfo_"></a> CampaignTableModel\(CampaignAccessInfo\)

Which panels of the game table a role gets: Owner and Co-DM everything, a Player the dice and the log, a Viewer the log (R12).

```csharp
public CampaignTableModel(CampaignAccessInfo initial)
```

#### Parameters

`initial` [CampaignAccessInfo](DndMcpAICsharpFun.Features.Campaigns.Access.CampaignAccessInfo.md)

## Fields

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_CampaignTableModel_DiceTab"></a> DiceTab

```csharp
public const string DiceTab = "Dice"
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_CampaignTableModel_FightTab"></a> FightTab

```csharp
public const string FightTab = "Fight"
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_CampaignTableModel_HeroTab"></a> HeroTab

```csharp
public const string HeroTab = "Hero"
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_CampaignTableModel_LogTab"></a> LogTab

```csharp
public const string LogTab = "Log"
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_CampaignTableModel_MainTabs"></a> MainTabs

```csharp
public static readonly string[] MainTabs
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)\[\]

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_CampaignTableModel_MapTab"></a> MapTab

```csharp
public const string MapTab = "Map"
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

## Properties

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_CampaignTableModel_Access"></a> Access

The reader's rights as last read, for the panels that ask more than the role.

```csharp
public CampaignAccessInfo Access { get; }
```

#### Property Value

 [CampaignAccessInfo](DndMcpAICsharpFun.Features.Campaigns.Access.CampaignAccessInfo.md)

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_CampaignTableModel_ArchivedNotice"></a> ArchivedNotice

```csharp
public bool ArchivedNotice { get; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_CampaignTableModel_CanChangeLog"></a> CanChangeLog

```csharp
public bool CanChangeLog { get; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_CampaignTableModel_CanRoll"></a> CanRoll

Only the Owner, Co-DMs and Players have the picker; rolling writes a log entry.

```csharp
public bool CanRoll { get; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_CampaignTableModel_CanWriteMaps"></a> CanWriteMaps

```csharp
public bool CanWriteMaps { get; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_CampaignTableModel_CanWriteSessions"></a> CanWriteSessions

The Owner and Co-DMs of a live campaign end the session from the head line.

```csharp
public bool CanWriteSessions { get; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_CampaignTableModel_DefaultTab"></a> DefaultTab

The fight where there is one; an archived campaign opens on its log.

```csharp
public string DefaultTab { get; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_CampaignTableModel_HasFightArea"></a> HasFightArea

Either fight panel is on the page, so the main area has its Fight and Map tabs.

```csharp
public bool HasFightArea { get; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_CampaignTableModel_Role"></a> Role

```csharp
public CampaignRole? Role { get; }
```

#### Property Value

 [CampaignRole](DndMcpAICsharpFun.Domain.CampaignRole.md)?

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_CampaignTableModel_ShowDice"></a> ShowDice

Everyone who can see a live campaign watches the dice box (viewers too); an archived campaign has no Dice tab.

```csharp
public bool ShowDice { get; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_CampaignTableModel_ShowFight"></a> ShowFight

The fight tools write; a frozen (archived) campaign shows only the map and the log.

```csharp
public bool ShowFight { get; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_CampaignTableModel_ShowHero"></a> ShowHero

Whoever rolls has heroes to spend from: their own, or every hero for who runs the campaign.

```csharp
public bool ShowHero { get; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_CampaignTableModel_ShowLog"></a> ShowLog

```csharp
public bool ShowLog { get; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_CampaignTableModel_ShowMap"></a> ShowMap

```csharp
public bool ShowMap { get; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_CampaignTableModel_ShowPlayerFight"></a> ShowPlayerFight

The masked fight for everyone else who can see a live campaign: players, viewers, public visitors.

```csharp
public bool ShowPlayerFight { get; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_CampaignTableModel_Tabs"></a> Tabs

```csharp
public string[] Tabs { get; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)\[\]

## Methods

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_CampaignTableModel_BeginAccessRead"></a> BeginAccessRead\(\)

```csharp
public long BeginAccessRead()
```

#### Returns

 [long](https://learn.microsoft.com/dotnet/api/system.int64)

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_CampaignTableModel_TryUpdate_DndMcpAICsharpFun_Features_Campaigns_Access_CampaignAccessInfo_System_Int64_"></a> TryUpdate\(CampaignAccessInfo, long\)

Swaps in an answer read after `BeginAccessRead`; false (nothing changed) when a newer one came first.

```csharp
public bool TryUpdate(CampaignAccessInfo fresh, long ticket)
```

#### Parameters

`fresh` [CampaignAccessInfo](DndMcpAICsharpFun.Features.Campaigns.Access.CampaignAccessInfo.md)

`ticket` [long](https://learn.microsoft.com/dotnet/api/system.int64)

#### Returns

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_CampaignTableModel_Update_DndMcpAICsharpFun_Features_Campaigns_Access_CampaignAccessInfo_"></a> Update\(CampaignAccessInfo\)

Swaps in a freshly read access answer (a role change, an archived campaign): the panels follow at once.

```csharp
public void Update(CampaignAccessInfo fresh)
```

#### Parameters

`fresh` [CampaignAccessInfo](DndMcpAICsharpFun.Features.Campaigns.Access.CampaignAccessInfo.md)

