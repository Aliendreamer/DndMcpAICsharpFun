# <a id="DndMcpAICsharpFun_CompanionUI_Live_HeroLiveAccess"></a> Class HeroLiveAccess

Namespace: [DndMcpAICsharpFun.CompanionUI.Live](DndMcpAICsharpFun.CompanionUI.Live.md)  
Assembly: DndMcpAICsharpFun.dll  

What a hero page does when the campaign's access changed. An own hero that went back to practice (the owner lost the
campaign or became a Viewer) is still the owner's to edit: with an editor open it stays and says so, otherwise it goes to
its practice page. A hero that did not go back follows the normal rules.

```csharp
public static class HeroLiveAccess
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[HeroLiveAccess](DndMcpAICsharpFun.CompanionUI.Live.HeroLiveAccess.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.MemberwiseClone\(\)](https://learn.microsoft.com/dotnet/api/system.object.memberwiseclone), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Fields

### <a id="DndMcpAICsharpFun_CompanionUI_Live_HeroLiveAccess_LeftCampaignText"></a> LeftCampaignText

```csharp
public const string LeftCampaignText = "This hero left the campaign and is a practice hero again. Your edits are still here."
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

## Methods

### <a id="DndMcpAICsharpFun_CompanionUI_Live_HeroLiveAccess_Decide_DndMcpAICsharpFun_Features_Campaigns_Access_CampaignAccessInfo_DndMcpAICsharpFun_CompanionUI_Live_LiveChange_System_Boolean_System_Boolean_System_Boolean_System_String_"></a> Decide\(CampaignAccessInfo?, LiveChange, bool, bool, bool, string\)

```csharp
public static HeroAccessDecision Decide(CampaignAccessInfo? access, LiveChange change, bool own, bool returnedToPractice, bool editorOpen, string practiceHref)
```

#### Parameters

`access` [CampaignAccessInfo](DndMcpAICsharpFun.Features.Campaigns.Access.CampaignAccessInfo.md)?

`change` [LiveChange](DndMcpAICsharpFun.CompanionUI.Live.LiveChange.md)

`own` [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

`returnedToPractice` [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

`editorOpen` [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

`practiceHref` [string](https://learn.microsoft.com/dotnet/api/system.string)

#### Returns

 [HeroAccessDecision](DndMcpAICsharpFun.CompanionUI.Live.HeroAccessDecision.md)

