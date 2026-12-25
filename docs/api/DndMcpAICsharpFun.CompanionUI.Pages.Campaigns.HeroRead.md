# <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_HeroRead"></a> Class HeroRead

Namespace: [DndMcpAICsharpFun.CompanionUI.Pages.Campaigns](DndMcpAICsharpFun.CompanionUI.Pages.Campaigns.md)  
Assembly: DndMcpAICsharpFun.dll  

Everything the hero page shows about a hero. <code class="paramref">Access</code> and <code class="paramref">CampaignName</code> are null for a
practice hero, and for a campaign hero whose campaign the reader can't open.

```csharp
public sealed record HeroRead : IEquatable<HeroRead>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[HeroRead](DndMcpAICsharpFun.CompanionUI.Pages.Campaigns.HeroRead.md)

#### Implements

[IEquatable<HeroRead\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_HeroRead__ctor_DndMcpAICsharpFun_Domain_Hero_DndMcpAICsharpFun_Domain_DndVersion_DndMcpAICsharpFun_Features_Campaigns_Access_CampaignAccessInfo_System_Collections_Generic_IReadOnlyList_DndMcpAICsharpFun_Domain_HeroSnapshotMeta__DndMcpAICsharpFun_Features_PopularBuilds_HeroBuildStatus_System_Collections_Generic_IReadOnlyList_DndMcpAICsharpFun_Features_Bastions_BastionLink__System_String_"></a> HeroRead\(Hero, DndVersion, CampaignAccessInfo?, IReadOnlyList<HeroSnapshotMeta\>, HeroBuildStatus?, IReadOnlyList<BastionLink\>, string?\)

Everything the hero page shows about a hero. <code class="paramref">Access</code> and <code class="paramref">CampaignName</code> are null for a
practice hero, and for a campaign hero whose campaign the reader can't open.

```csharp
public HeroRead(Hero Hero, DndVersion Edition, CampaignAccessInfo? Access, IReadOnlyList<HeroSnapshotMeta> Snapshots, HeroBuildStatus? Build, IReadOnlyList<BastionLink> Bastions, string? CampaignName)
```

#### Parameters

`Hero` [Hero](DndMcpAICsharpFun.Domain.Hero.md)

`Edition` [DndVersion](DndMcpAICsharpFun.Domain.DndVersion.md)

`Access` [CampaignAccessInfo](DndMcpAICsharpFun.Features.Campaigns.Access.CampaignAccessInfo.md)?

`Snapshots` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[HeroSnapshotMeta](DndMcpAICsharpFun.Domain.HeroSnapshotMeta.md)\>

`Build` [HeroBuildStatus](DndMcpAICsharpFun.Features.PopularBuilds.HeroBuildStatus.md)?

`Bastions` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[BastionLink](DndMcpAICsharpFun.Features.Bastions.BastionLink.md)\>

`CampaignName` [string](https://learn.microsoft.com/dotnet/api/system.string)?

## Properties

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_HeroRead_Access"></a> Access

```csharp
public CampaignAccessInfo? Access { get; init; }
```

#### Property Value

 [CampaignAccessInfo](DndMcpAICsharpFun.Features.Campaigns.Access.CampaignAccessInfo.md)?

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_HeroRead_Bastions"></a> Bastions

```csharp
public IReadOnlyList<BastionLink> Bastions { get; init; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[BastionLink](DndMcpAICsharpFun.Features.Bastions.BastionLink.md)\>

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_HeroRead_Build"></a> Build

```csharp
public HeroBuildStatus? Build { get; init; }
```

#### Property Value

 [HeroBuildStatus](DndMcpAICsharpFun.Features.PopularBuilds.HeroBuildStatus.md)?

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_HeroRead_CampaignName"></a> CampaignName

```csharp
public string? CampaignName { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)?

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_HeroRead_Edition"></a> Edition

```csharp
public DndVersion Edition { get; init; }
```

#### Property Value

 [DndVersion](DndMcpAICsharpFun.Domain.DndVersion.md)

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_HeroRead_Hero"></a> Hero

```csharp
public Hero Hero { get; init; }
```

#### Property Value

 [Hero](DndMcpAICsharpFun.Domain.Hero.md)

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_Campaigns_HeroRead_Snapshots"></a> Snapshots

```csharp
public IReadOnlyList<HeroSnapshotMeta> Snapshots { get; init; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[HeroSnapshotMeta](DndMcpAICsharpFun.Domain.HeroSnapshotMeta.md)\>

