# <a id="DndMcpAICsharpFun_Features_Campaigns_CampaignScopeDisplay"></a> Class CampaignScopeDisplay

Namespace: [DndMcpAICsharpFun.Features.Campaigns](DndMcpAICsharpFun.Features.Campaigns.md)  
Assembly: DndMcpAICsharpFun.dll  

Display formatting for a `CampaignScope`. It lives here, beside the resolver, because
BOTH campaign forms render the same summary — the create form and the detail page — and a copy in
each razor file would drift. Pure string formatting: the scope itself is decided by
`CampaignScopeResolver` and never re-derived here.

```csharp
public static class CampaignScopeDisplay
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[CampaignScopeDisplay](DndMcpAICsharpFun.Features.Campaigns.CampaignScopeDisplay.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.MemberwiseClone\(\)](https://learn.microsoft.com/dotnet/api/system.object.memberwiseclone), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Methods

### <a id="DndMcpAICsharpFun_Features_Campaigns_CampaignScopeDisplay_Lore_DndMcpAICsharpFun_Features_Campaigns_CampaignScope_"></a> Lore\(CampaignScope\)

The lore scope as a count, pluralised. Lore is deliberately a COUNT and mechanics a
LIST: the rulebooks are the ones a DM must be able to name (they decide adjudications), while
lore breadth is the only thing the summary needs to convey.

```csharp
public static string Lore(CampaignScope scope)
```

#### Parameters

`scope` [CampaignScope](DndMcpAICsharpFun.Features.Campaigns.CampaignScope.md)

#### Returns

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_Campaigns_CampaignScopeDisplay_Mechanics_DndMcpAICsharpFun_Features_Campaigns_CampaignScope_"></a> Mechanics\(CampaignScope\)

The mechanics scope as display names, capped at `MaxNamed` with a
"+N more" tail. An EMPTY scope renders as "none" rather than an empty string: honest-empty is
a real state (a DM who unchecked every rulebook for the edition) and the caller pairs it with
a warning, so it must read as a value, not as a missing one.

```csharp
public static string Mechanics(CampaignScope scope)
```

#### Parameters

`scope` [CampaignScope](DndMcpAICsharpFun.Features.Campaigns.CampaignScope.md)

#### Returns

 [string](https://learn.microsoft.com/dotnet/api/system.string)

