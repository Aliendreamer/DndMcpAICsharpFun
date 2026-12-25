# <a id="DndMcpAICsharpFun_Features_News_NewsItem"></a> Class NewsItem

Namespace: [DndMcpAICsharpFun.Features.News](DndMcpAICsharpFun.Features.News.md)  
Assembly: DndMcpAICsharpFun.dll  

```csharp
public sealed record NewsItem : IEquatable<NewsItem>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[NewsItem](DndMcpAICsharpFun.Features.News.NewsItem.md)

#### Implements

[IEquatable<NewsItem\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_News_NewsItem__ctor_System_String_System_Uri_System_Nullable_System_DateTimeOffset__System_String_DndMcpAICsharpFun_Features_News_NewsTag_"></a> NewsItem\(string, Uri, DateTimeOffset?, string, NewsTag\)

```csharp
public NewsItem(string Title, Uri Link, DateTimeOffset? Published, string Summary, NewsTag Tag)
```

#### Parameters

`Title` [string](https://learn.microsoft.com/dotnet/api/system.string)

`Link` [Uri](https://learn.microsoft.com/dotnet/api/system.uri)

`Published` [DateTimeOffset](https://learn.microsoft.com/dotnet/api/system.datetimeoffset)?

`Summary` [string](https://learn.microsoft.com/dotnet/api/system.string)

Plain text, at most 240 characters.

`Tag` [NewsTag](DndMcpAICsharpFun.Features.News.NewsTag.md)

## Properties

### <a id="DndMcpAICsharpFun_Features_News_NewsItem_Link"></a> Link

```csharp
public Uri Link { get; init; }
```

#### Property Value

 [Uri](https://learn.microsoft.com/dotnet/api/system.uri)

### <a id="DndMcpAICsharpFun_Features_News_NewsItem_Published"></a> Published

```csharp
public DateTimeOffset? Published { get; init; }
```

#### Property Value

 [DateTimeOffset](https://learn.microsoft.com/dotnet/api/system.datetimeoffset)?

### <a id="DndMcpAICsharpFun_Features_News_NewsItem_Summary"></a> Summary

Plain text, at most 240 characters.

```csharp
public string Summary { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_News_NewsItem_Tag"></a> Tag

```csharp
public NewsTag Tag { get; init; }
```

#### Property Value

 [NewsTag](DndMcpAICsharpFun.Features.News.NewsTag.md)

### <a id="DndMcpAICsharpFun_Features_News_NewsItem_Title"></a> Title

```csharp
public string Title { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

