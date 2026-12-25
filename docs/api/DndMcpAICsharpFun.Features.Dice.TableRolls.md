# <a id="DndMcpAICsharpFun_Features_Dice_TableRolls"></a> Class TableRolls

Namespace: [DndMcpAICsharpFun.Features.Dice](DndMcpAICsharpFun.Features.Dice.md)  
Assembly: DndMcpAICsharpFun.dll  

The table's rolls as the reader may see them; <code class="paramref">RerollAllowedFor</code> holds the entries with an unused allowance.

```csharp
public sealed record TableRolls : IEquatable<TableRolls>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[TableRolls](DndMcpAICsharpFun.Features.Dice.TableRolls.md)

#### Implements

[IEquatable<TableRolls\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Dice_TableRolls__ctor_System_Collections_Generic_IReadOnlyList_DndMcpAICsharpFun_Domain_CampaignLogEntry__System_Collections_Generic_IReadOnlySet_System_Int64__System_Collections_Generic_IReadOnlySet_System_Int64__"></a> TableRolls\(IReadOnlyList<CampaignLogEntry\>, IReadOnlySet<long\>, IReadOnlySet<long\>\)

The table's rolls as the reader may see them; <code class="paramref">RerollAllowedFor</code> holds the entries with an unused allowance.

```csharp
public TableRolls(IReadOnlyList<CampaignLogEntry> History, IReadOnlySet<long> RerollAllowedFor, IReadOnlySet<long> AllowableIds)
```

#### Parameters

`History` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[CampaignLogEntry](DndMcpAICsharpFun.Domain.CampaignLogEntry.md)\>

`RerollAllowedFor` [IReadOnlySet](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlyset\-1)<[long](https://learn.microsoft.com/dotnet/api/system.int64)\>

`AllowableIds` [IReadOnlySet](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlyset\-1)<[long](https://learn.microsoft.com/dotnet/api/system.int64)\>

## Properties

### <a id="DndMcpAICsharpFun_Features_Dice_TableRolls_AllowableIds"></a> AllowableIds

```csharp
public IReadOnlySet<long> AllowableIds { get; init; }
```

#### Property Value

 [IReadOnlySet](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlyset\-1)<[long](https://learn.microsoft.com/dotnet/api/system.int64)\>

### <a id="DndMcpAICsharpFun_Features_Dice_TableRolls_History"></a> History

```csharp
public IReadOnlyList<CampaignLogEntry> History { get; init; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[CampaignLogEntry](DndMcpAICsharpFun.Domain.CampaignLogEntry.md)\>

### <a id="DndMcpAICsharpFun_Features_Dice_TableRolls_RerollAllowedFor"></a> RerollAllowedFor

```csharp
public IReadOnlySet<long> RerollAllowedFor { get; init; }
```

#### Property Value

 [IReadOnlySet](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlyset\-1)<[long](https://learn.microsoft.com/dotnet/api/system.int64)\>

