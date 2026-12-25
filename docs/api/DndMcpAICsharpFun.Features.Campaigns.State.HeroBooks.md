# <a id="DndMcpAICsharpFun_Features_Campaigns_State_HeroBooks"></a> Class HeroBooks

Namespace: [DndMcpAICsharpFun.Features.Campaigns.State](DndMcpAICsharpFun.Features.Campaigns.State.md)  
Assembly: DndMcpAICsharpFun.dll  

What the books say about one hero's limits, asked before its row is locked.

```csharp
public sealed record HeroBooks : IEquatable<HeroBooks>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[HeroBooks](DndMcpAICsharpFun.Features.Campaigns.State.HeroBooks.md)

#### Implements

[IEquatable<HeroBooks\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Campaigns_State_HeroBooks__ctor_System_Collections_Generic_IReadOnlyDictionary_System_String_System_Nullable_System_Int32___System_Collections_Generic_IReadOnlyList_DndMcpAICsharpFun_Features_Resolution_FeatureUse__DndMcpAICsharpFun_Domain_DndVersion_"></a> HeroBooks\(IReadOnlyDictionary<string, int?\>, IReadOnlyList<FeatureUse\>, DndVersion\)

What the books say about one hero's limits, asked before its row is locked.

```csharp
public HeroBooks(IReadOnlyDictionary<string, int?> HitDice, IReadOnlyList<FeatureUse> Uses, DndVersion Edition)
```

#### Parameters

`HitDice` [IReadOnlyDictionary](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary\-2)<[string](https://learn.microsoft.com/dotnet/api/system.string), [int](https://learn.microsoft.com/dotnet/api/system.int32)?\>

`Uses` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[FeatureUse](DndMcpAICsharpFun.Features.Resolution.FeatureUse.md)\>

`Edition` [DndVersion](DndMcpAICsharpFun.Domain.DndVersion.md)

## Properties

### <a id="DndMcpAICsharpFun_Features_Campaigns_State_HeroBooks_Edition"></a> Edition

```csharp
public DndVersion Edition { get; init; }
```

#### Property Value

 [DndVersion](DndMcpAICsharpFun.Domain.DndVersion.md)

### <a id="DndMcpAICsharpFun_Features_Campaigns_State_HeroBooks_HitDice"></a> HitDice

```csharp
public IReadOnlyDictionary<string, int?> HitDice { get; init; }
```

#### Property Value

 [IReadOnlyDictionary](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary\-2)<[string](https://learn.microsoft.com/dotnet/api/system.string), [int](https://learn.microsoft.com/dotnet/api/system.int32)?\>

### <a id="DndMcpAICsharpFun_Features_Campaigns_State_HeroBooks_Uses"></a> Uses

```csharp
public IReadOnlyList<FeatureUse> Uses { get; init; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[FeatureUse](DndMcpAICsharpFun.Features.Resolution.FeatureUse.md)\>

