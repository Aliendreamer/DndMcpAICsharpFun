# <a id="DndMcpAICsharpFun_Features_Campaigns_CampaignScope"></a> Class CampaignScope

Namespace: [DndMcpAICsharpFun.Features.Campaigns](DndMcpAICsharpFun.Features.Campaigns.md)  
Assembly: DndMcpAICsharpFun.dll  

The books a campaign can draw on, split by what edition means for each kind of content.

```csharp
public sealed record CampaignScope : IEquatable<CampaignScope>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[CampaignScope](DndMcpAICsharpFun.Features.Campaigns.CampaignScope.md)

#### Implements

[IEquatable<CampaignScope\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Campaigns_CampaignScope__ctor_DndMcpAICsharpFun_Domain_DndVersion_System_Collections_Generic_IReadOnlySet_System_String__System_Collections_Generic_IReadOnlySet_System_String__"></a> CampaignScope\(DndVersion, IReadOnlySet<string\>, IReadOnlySet<string\>\)

The books a campaign can draw on, split by what edition means for each kind of content.

```csharp
public CampaignScope(DndVersion Edition, IReadOnlySet<string> MechanicsScope, IReadOnlySet<string> LoreScope)
```

#### Parameters

`Edition` [DndVersion](DndMcpAICsharpFun.Domain.DndVersion.md)

The campaign's rules canon — the authority on a mechanics conflict.

`MechanicsScope` [IReadOnlySet](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlyset\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>

Allowed books restricted to the campaign's edition. Classes, spells,
feats, monsters, items: content whose meaning CHANGES between canons.

`LoreScope` [IReadOnlySet](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlyset\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>

Allowed books irrespective of edition. Settings, factions, places, deities:
content that is equally true under either canon.

## Properties

### <a id="DndMcpAICsharpFun_Features_Campaigns_CampaignScope_Edition"></a> Edition

The campaign's rules canon — the authority on a mechanics conflict.

```csharp
public DndVersion Edition { get; init; }
```

#### Property Value

 [DndVersion](DndMcpAICsharpFun.Domain.DndVersion.md)

### <a id="DndMcpAICsharpFun_Features_Campaigns_CampaignScope_LoreScope"></a> LoreScope

Allowed books irrespective of edition. Settings, factions, places, deities:
content that is equally true under either canon.

```csharp
public IReadOnlySet<string> LoreScope { get; init; }
```

#### Property Value

 [IReadOnlySet](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlyset\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>

### <a id="DndMcpAICsharpFun_Features_Campaigns_CampaignScope_MechanicsScope"></a> MechanicsScope

Allowed books restricted to the campaign's edition. Classes, spells,
feats, monsters, items: content whose meaning CHANGES between canons.

```csharp
public IReadOnlySet<string> MechanicsScope { get; init; }
```

#### Property Value

 [IReadOnlySet](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlyset\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>

