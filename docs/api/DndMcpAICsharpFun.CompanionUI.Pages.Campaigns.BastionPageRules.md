# <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_BastionPageRules"></a> Class BastionPageRules

Namespace: [DndMcpAICsharpFun.CompanionUI.Pages.Campaigns](DndMcpAICsharpFun.CompanionUI.Pages.Campaigns.md)  
Assembly: DndMcpAICsharpFun.dll  

Who may act on a Bastion, from the Bastion's owner and the campaign it sits in (null: a practice Bastion). Mirrors the permission matrix.

```csharp
public static class BastionPageRules
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[BastionPageRules](DndMcpAICsharpFun.CompanionUI.Pages.Campaigns.BastionPageRules.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.MemberwiseClone\(\)](https://learn.microsoft.com/dotnet/api/system.object.memberwiseclone), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Methods

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_BastionPageRules_CanEditPlan_System_Int64_System_Int64_DndMcpAICsharpFun_Features_Campaigns_Access_CampaignAccessInfo_"></a> CanEditPlan\(long, long, CampaignAccessInfo?\)

Edit and Delete belong to the Bastion's owner, and not while its campaign is archived.

```csharp
public static bool CanEditPlan(long bastionOwnerId, long userId, CampaignAccessInfo? campaign)
```

#### Parameters

`bastionOwnerId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`userId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`campaign` [CampaignAccessInfo](DndMcpAICsharpFun.Features.Campaigns.Access.CampaignAccessInfo.md)?

#### Returns

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_BastionPageRules_CanTakeTurns_System_Int64_System_Int64_DndMcpAICsharpFun_Features_Campaigns_Access_CampaignAccessInfo_"></a> CanTakeTurns\(long, long, CampaignAccessInfo?\)

Take turn, Spend and Give: a practice Bastion's owner; in a live campaign its owner (Owner, Co-DM or Player) or the campaign's Owner or Co-DM.

```csharp
public static bool CanTakeTurns(long bastionOwnerId, long userId, CampaignAccessInfo? campaign)
```

#### Parameters

`bastionOwnerId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`userId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`campaign` [CampaignAccessInfo](DndMcpAICsharpFun.Features.Campaigns.Access.CampaignAccessInfo.md)?

#### Returns

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_BastionPageRules_KeepsDeleteQuestion_System_Boolean_System_Boolean_"></a> KeepsDeleteQuestion\(bool, bool\)

An open "Delete Bastion?" question goes away once the Bastion can no longer be edited (its campaign was archived).

```csharp
public static bool KeepsDeleteQuestion(bool confirming, bool canEditPlan)
```

#### Parameters

`confirming` [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

`canEditPlan` [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

#### Returns

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

