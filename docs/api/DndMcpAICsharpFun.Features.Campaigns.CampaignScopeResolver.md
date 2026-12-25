# <a id="DndMcpAICsharpFun_Features_Campaigns_CampaignScopeResolver"></a> Class CampaignScopeResolver

Namespace: [DndMcpAICsharpFun.Features.Campaigns](DndMcpAICsharpFun.Features.Campaigns.md)  
Assembly: DndMcpAICsharpFun.dll  

The single place a campaign becomes a retrieval scope, so no consumer re-derives the rule.

<p>
The core distinction is that <b>lore is edition-portable and mechanics are not</b>. Scoping
everything by edition would cost a 2024 campaign 2,943 entities and every setting book — thirteen
of the corpus's sixteen books are supplements and settings that will never get a 2024 equivalent,
so a 2024 Eberron table would be told "not in your edition" about its own setting. The boundary is
therefore per CONTENT TYPE, not per book.
</p>
<p>
Pure function over stored campaign state: no database, no language model. The edition is a question
the campaign already answers, and must never be delegated to a model.
</p>

```csharp
public static class CampaignScopeResolver
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[CampaignScopeResolver](DndMcpAICsharpFun.Features.Campaigns.CampaignScopeResolver.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.MemberwiseClone\(\)](https://learn.microsoft.com/dotnet/api/system.object.memberwiseclone), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Methods

### <a id="DndMcpAICsharpFun_Features_Campaigns_CampaignScopeResolver_CoreBooksFor_DndMcpAICsharpFun_Domain_DndVersion_"></a> CoreBooksFor\(DndVersion\)

The default allowlist for a NEW campaign: its edition's core rulebooks only, derived
from `BookCatalog` so it cannot drift from the catalog. Supplements are opt-in.
Deliberately NOT applied to existing campaigns — see the migration.

```csharp
public static IReadOnlyList<string> CoreBooksFor(DndVersion edition)
```

#### Parameters

`edition` [DndVersion](DndMcpAICsharpFun.Domain.DndVersion.md)

#### Returns

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>

### <a id="DndMcpAICsharpFun_Features_Campaigns_CampaignScopeResolver_Resolve_DndMcpAICsharpFun_Domain_Campaign_"></a> Resolve\(Campaign\)

```csharp
public static CampaignScope Resolve(Campaign campaign)
```

#### Parameters

`campaign` [Campaign](DndMcpAICsharpFun.Domain.Campaign.md)

#### Returns

 [CampaignScope](DndMcpAICsharpFun.Features.Campaigns.CampaignScope.md)

