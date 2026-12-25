# <a id="DndMcpAICsharpFun_Features_CharacterAdvice_LevelUpOptionsInvalidator"></a> Class LevelUpOptionsInvalidator

Namespace: [DndMcpAICsharpFun.Features.CharacterAdvice](DndMcpAICsharpFun.Features.CharacterAdvice.md)  
Assembly: DndMcpAICsharpFun.dll  

Drops the caches read from entities when a book is registered or deleted, when a book job ends and when entities
are written (review saves, imports, duplicate compaction).

```csharp
public sealed class LevelUpOptionsInvalidator : IBookListInvalidator
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[LevelUpOptionsInvalidator](DndMcpAICsharpFun.Features.CharacterAdvice.LevelUpOptionsInvalidator.md)

#### Implements

[IBookListInvalidator](DndMcpAICsharpFun.Features.Ingestion.Tracking.IBookListInvalidator.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_CharacterAdvice_LevelUpOptionsInvalidator__ctor_ZiggyCreatures_Caching_Fusion_IFusionCacheProvider_DndMcpAICsharpFun_Features_Admin_Books_BookJobTracker_DndMcpAICsharpFun_Features_LevelUp_ClassDataWarmup_"></a> LevelUpOptionsInvalidator\(IFusionCacheProvider, BookJobTracker, ClassDataWarmup?\)

```csharp
public LevelUpOptionsInvalidator(IFusionCacheProvider provider, BookJobTracker jobs, ClassDataWarmup? warmup = null)
```

#### Parameters

`provider` IFusionCacheProvider

`jobs` [BookJobTracker](DndMcpAICsharpFun.Features.Admin.Books.BookJobTracker.md)

`warmup` [ClassDataWarmup](DndMcpAICsharpFun.Features.LevelUp.ClassDataWarmup.md)?

## Methods

### <a id="DndMcpAICsharpFun_Features_CharacterAdvice_LevelUpOptionsInvalidator_Invalidate"></a> Invalidate\(\)

Also empties the whole "levelup" cache (class data, subclasses, option lists): it is only a read cache, and
the hero level-up and creation pages must see a changed or new book too. The Bastion and weapon (dice) caches read
entities as well, so they go too. The class data is then loaded again in the background, so the next hero is not
built from a cold cache.

```csharp
public void Invalidate()
```

