# <a id="DndMcpAICsharpFun_Features_News_SourceNews"></a> Class SourceNews

Namespace: [DndMcpAICsharpFun.Features.News](DndMcpAICsharpFun.Features.News.md)  
Assembly: DndMcpAICsharpFun.dll  

```csharp
public sealed record SourceNews : IEquatable<SourceNews>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[SourceNews](DndMcpAICsharpFun.Features.News.SourceNews.md)

#### Implements

[IEquatable<SourceNews\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_News_SourceNews__ctor_DndMcpAICsharpFun_Features_News_NewsSource_System_Collections_Generic_IReadOnlyList_DndMcpAICsharpFun_Features_News_NewsItem__System_Boolean_"></a> SourceNews\(NewsSource, IReadOnlyList<NewsItem\>, bool\)

```csharp
public SourceNews(NewsSource Source, IReadOnlyList<NewsItem> Items, bool Stale)
```

#### Parameters

`Source` [NewsSource](DndMcpAICsharpFun.Features.News.NewsSource.md)

`Items` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[NewsItem](DndMcpAICsharpFun.Features.News.NewsItem.md)\>

`Stale` [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

True when the last read failed, so the items are an older list (or empty).

## Properties

### <a id="DndMcpAICsharpFun_Features_News_SourceNews_Items"></a> Items

```csharp
public IReadOnlyList<NewsItem> Items { get; init; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[NewsItem](DndMcpAICsharpFun.Features.News.NewsItem.md)\>

### <a id="DndMcpAICsharpFun_Features_News_SourceNews_Source"></a> Source

```csharp
public NewsSource Source { get; init; }
```

#### Property Value

 [NewsSource](DndMcpAICsharpFun.Features.News.NewsSource.md)

### <a id="DndMcpAICsharpFun_Features_News_SourceNews_Stale"></a> Stale

True when the last read failed, so the items are an older list (or empty).

```csharp
public bool Stale { get; init; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

