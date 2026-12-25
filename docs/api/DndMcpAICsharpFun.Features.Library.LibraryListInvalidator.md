# <a id="DndMcpAICsharpFun_Features_Library_LibraryListInvalidator"></a> Class LibraryListInvalidator

Namespace: [DndMcpAICsharpFun.Features.Library](DndMcpAICsharpFun.Features.Library.md)  
Assembly: DndMcpAICsharpFun.dll  

Drops the Library page's cached book list so a registered, deleted or re-ingested book shows at once.
It also clears the list whenever a book job ends (a record changed).

```csharp
public sealed class LibraryListInvalidator : IBookListInvalidator
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[LibraryListInvalidator](DndMcpAICsharpFun.Features.Library.LibraryListInvalidator.md)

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

### <a id="DndMcpAICsharpFun_Features_Library_LibraryListInvalidator__ctor_ZiggyCreatures_Caching_Fusion_IFusionCacheProvider_DndMcpAICsharpFun_Features_Admin_Books_BookJobTracker_"></a> LibraryListInvalidator\(IFusionCacheProvider, BookJobTracker\)

```csharp
public LibraryListInvalidator(IFusionCacheProvider provider, BookJobTracker jobs)
```

#### Parameters

`provider` IFusionCacheProvider

`jobs` [BookJobTracker](DndMcpAICsharpFun.Features.Admin.Books.BookJobTracker.md)

## Methods

### <a id="DndMcpAICsharpFun_Features_Library_LibraryListInvalidator_Invalidate"></a> Invalidate\(\)

```csharp
public void Invalidate()
```

