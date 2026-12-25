# <a id="DndMcpAICsharpFun_Features_Campaigns_HistoryPage"></a> Class HistoryPage

Namespace: [DndMcpAICsharpFun.Features.Campaigns](DndMcpAICsharpFun.Features.Campaigns.md)  
Assembly: DndMcpAICsharpFun.dll  

One page of history entries, newest session first; <code class="paramref">HasOlder</code> says another page follows.

```csharp
public sealed record HistoryPage : IEquatable<HistoryPage>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[HistoryPage](DndMcpAICsharpFun.Features.Campaigns.HistoryPage.md)

#### Implements

[IEquatable<HistoryPage\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Campaigns_HistoryPage__ctor_System_Collections_Generic_IReadOnlyList_DndMcpAICsharpFun_Domain_CampaignHistoryEntry__System_Boolean_"></a> HistoryPage\(IReadOnlyList<CampaignHistoryEntry\>, bool\)

One page of history entries, newest session first; <code class="paramref">HasOlder</code> says another page follows.

```csharp
public HistoryPage(IReadOnlyList<CampaignHistoryEntry> Entries, bool HasOlder)
```

#### Parameters

`Entries` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[CampaignHistoryEntry](DndMcpAICsharpFun.Domain.CampaignHistoryEntry.md)\>

`HasOlder` [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

## Properties

### <a id="DndMcpAICsharpFun_Features_Campaigns_HistoryPage_Entries"></a> Entries

```csharp
public IReadOnlyList<CampaignHistoryEntry> Entries { get; init; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[CampaignHistoryEntry](DndMcpAICsharpFun.Domain.CampaignHistoryEntry.md)\>

### <a id="DndMcpAICsharpFun_Features_Campaigns_HistoryPage_HasOlder"></a> HasOlder

```csharp
public bool HasOlder { get; init; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

