# <a id="DndMcpAICsharpFun_Features_News_NewsFeedParser"></a> Class NewsFeedParser

Namespace: [DndMcpAICsharpFun.Features.News](DndMcpAICsharpFun.Features.News.md)  
Assembly: DndMcpAICsharpFun.dll  

Reads an RSS 2.0 or Atom feed into a short list of safe, plain-text items for one source.

```csharp
public static class NewsFeedParser
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[NewsFeedParser](DndMcpAICsharpFun.Features.News.NewsFeedParser.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.MemberwiseClone\(\)](https://learn.microsoft.com/dotnet/api/system.object.memberwiseclone), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Fields

### <a id="DndMcpAICsharpFun_Features_News_NewsFeedParser_MaxItems"></a> MaxItems

```csharp
public const int MaxItems = 20
```

#### Field Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Features_News_NewsFeedParser_MaxSummaryLength"></a> MaxSummaryLength

```csharp
public const int MaxSummaryLength = 240
```

#### Field Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

## Methods

### <a id="DndMcpAICsharpFun_Features_News_NewsFeedParser_Parse_System_String_DndMcpAICsharpFun_Features_News_NewsSource_"></a> Parse\(string, NewsSource\)

Newest first, at most 20. Malformed XML gives an empty list; items without a title, without a link on the
source's host, or failing the source's title filter are dropped.

```csharp
public static IReadOnlyList<NewsItem> Parse(string xml, NewsSource source)
```

#### Parameters

`xml` [string](https://learn.microsoft.com/dotnet/api/system.string)

`source` [NewsSource](DndMcpAICsharpFun.Features.News.NewsSource.md)

#### Returns

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[NewsItem](DndMcpAICsharpFun.Features.News.NewsItem.md)\>

### <a id="DndMcpAICsharpFun_Features_News_NewsFeedParser_TagFor_System_String_System_String_"></a> TagFor\(string, string\)

```csharp
public static NewsTag TagFor(string title, string summary)
```

#### Parameters

`title` [string](https://learn.microsoft.com/dotnet/api/system.string)

`summary` [string](https://learn.microsoft.com/dotnet/api/system.string)

#### Returns

 [NewsTag](DndMcpAICsharpFun.Features.News.NewsTag.md)

