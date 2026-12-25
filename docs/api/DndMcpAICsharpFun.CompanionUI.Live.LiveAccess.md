# <a id="DndMcpAICsharpFun_CompanionUI_Live_LiveAccess"></a> Class LiveAccess

Namespace: [DndMcpAICsharpFun.CompanionUI.Live](DndMcpAICsharpFun.CompanionUI.Live.md)  
Assembly: DndMcpAICsharpFun.dll  

Decides whether a page of a campaign must close after a live change, from the access read again.

```csharp
public static class LiveAccess
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[LiveAccess](DndMcpAICsharpFun.CompanionUI.Live.LiveAccess.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.MemberwiseClone\(\)](https://learn.microsoft.com/dotnet/api/system.object.memberwiseclone), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Fields

### <a id="DndMcpAICsharpFun_CompanionUI_Live_LiveAccess_ClosedHref"></a> ClosedHref

```csharp
public const string ClosedHref = "/campaigns?notice=closed"
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_CompanionUI_Live_LiveAccess_DeletedHref"></a> DeletedHref

```csharp
public const string DeletedHref = "/campaigns?notice=deleted"
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

## Methods

### <a id="DndMcpAICsharpFun_CompanionUI_Live_LiveAccess_LeaveTarget_DndMcpAICsharpFun_Features_Campaigns_Access_CampaignAccessInfo_DndMcpAICsharpFun_CompanionUI_Live_LiveChange_"></a> LeaveTarget\(CampaignAccessInfo?, LiveChange\)

Where a campaign page goes now, or null to stay. A deleted campaign goes to the deleted notice; a campaign the user
can no longer see (no access row, or neither a role nor the admin right) goes to the closed notice. An admin who
may see every campaign has `CanSee` and so is never sent away.

```csharp
public static string? LeaveTarget(CampaignAccessInfo? access, LiveChange change)
```

#### Parameters

`access` [CampaignAccessInfo](DndMcpAICsharpFun.Features.Campaigns.Access.CampaignAccessInfo.md)?

`change` [LiveChange](DndMcpAICsharpFun.CompanionUI.Live.LiveChange.md)

#### Returns

 [string](https://learn.microsoft.com/dotnet/api/system.string)?

### <a id="DndMcpAICsharpFun_CompanionUI_Live_LiveAccess_LeaveTargetForRow_DndMcpAICsharpFun_Features_Campaigns_Access_CampaignAccessInfo_DndMcpAICsharpFun_CompanionUI_Live_LiveChange_System_Boolean_System_String_"></a> LeaveTargetForRow\(CampaignAccessInfo?, LiveChange, bool, string\)

The same for a hero or Bastion page. A row of the user's own does not belong to the campaign: when the campaign
closes it went back to practice, so its page goes to the practice address, not to the campaign list.

```csharp
public static string? LeaveTargetForRow(CampaignAccessInfo? access, LiveChange change, bool ownRow, string practiceHref)
```

#### Parameters

`access` [CampaignAccessInfo](DndMcpAICsharpFun.Features.Campaigns.Access.CampaignAccessInfo.md)?

`change` [LiveChange](DndMcpAICsharpFun.CompanionUI.Live.LiveChange.md)

`ownRow` [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

`practiceHref` [string](https://learn.microsoft.com/dotnet/api/system.string)

#### Returns

 [string](https://learn.microsoft.com/dotnet/api/system.string)?

