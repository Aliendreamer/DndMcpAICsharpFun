# <a id="DndMcpAICsharpFun_Features_Encounters_Treasure_HeroShare"></a> Class HeroShare

Namespace: [DndMcpAICsharpFun.Features.Encounters.Treasure](DndMcpAICsharpFun.Features.Encounters.Treasure.md)  
Assembly: DndMcpAICsharpFun.dll  

What one hero gets: coins, and items by their position in the reward's items.

```csharp
public sealed record HeroShare : IEquatable<HeroShare>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[HeroShare](DndMcpAICsharpFun.Features.Encounters.Treasure.HeroShare.md)

#### Implements

[IEquatable<HeroShare\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Encounters_Treasure_HeroShare__ctor_System_Int64_DndMcpAICsharpFun_Domain_Coins_System_Collections_Generic_IReadOnlyList_System_Int32__System_Collections_Generic_IReadOnlyList_System_Int32__"></a> HeroShare\(long, Coins, IReadOnlyList<int\>, IReadOnlyList<int\>?\)

What one hero gets: coins, and items by their position in the reward's items.

```csharp
public HeroShare(long HeroId, Coins Coins, IReadOnlyList<int> Items, IReadOnlyList<int>? SecretItems = null)
```

#### Parameters

`HeroId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`Coins` [Coins](DndMcpAICsharpFun.Domain.Coins.md)

`Items` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[int](https://learn.microsoft.com/dotnet/api/system.int32)\>

`SecretItems` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[int](https://learn.microsoft.com/dotnet/api/system.int32)\>?

Those of <code class="paramref">Items</code> that only the hero's owner and the DMs see.

## Properties

### <a id="DndMcpAICsharpFun_Features_Encounters_Treasure_HeroShare_Coins"></a> Coins

```csharp
public Coins Coins { get; init; }
```

#### Property Value

 [Coins](DndMcpAICsharpFun.Domain.Coins.md)

### <a id="DndMcpAICsharpFun_Features_Encounters_Treasure_HeroShare_HeroId"></a> HeroId

```csharp
public long HeroId { get; init; }
```

#### Property Value

 [long](https://learn.microsoft.com/dotnet/api/system.int64)

### <a id="DndMcpAICsharpFun_Features_Encounters_Treasure_HeroShare_Items"></a> Items

```csharp
public IReadOnlyList<int> Items { get; init; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[int](https://learn.microsoft.com/dotnet/api/system.int32)\>

### <a id="DndMcpAICsharpFun_Features_Encounters_Treasure_HeroShare_SecretItems"></a> SecretItems

Those of <code class="paramref">Items</code> that only the hero's owner and the DMs see.

```csharp
public IReadOnlyList<int>? SecretItems { get; init; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[int](https://learn.microsoft.com/dotnet/api/system.int32)\>?

