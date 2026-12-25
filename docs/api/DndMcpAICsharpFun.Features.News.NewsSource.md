# <a id="DndMcpAICsharpFun_Features_News_NewsSource"></a> Class NewsSource

Namespace: [DndMcpAICsharpFun.Features.News](DndMcpAICsharpFun.Features.News.md)  
Assembly: DndMcpAICsharpFun.dll  

```csharp
public sealed record NewsSource : IEquatable<NewsSource>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[NewsSource](DndMcpAICsharpFun.Features.News.NewsSource.md)

#### Implements

[IEquatable<NewsSource\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_News_NewsSource__ctor_System_String_System_String_System_String_System_String_System_String_"></a> NewsSource\(string, string, string, string, string?\)

```csharp
public NewsSource(string Name, string FeedUrl, string SiteUrl, string Host, string? TitleFilter = null)
```

#### Parameters

`Name` [string](https://learn.microsoft.com/dotnet/api/system.string)

`FeedUrl` [string](https://learn.microsoft.com/dotnet/api/system.string)

`SiteUrl` [string](https://learn.microsoft.com/dotnet/api/system.string)

`Host` [string](https://learn.microsoft.com/dotnet/api/system.string)

Only items linking to this host are kept.

`TitleFilter` [string](https://learn.microsoft.com/dotnet/api/system.string)?

Optional: pipe-separated words; a title must contain one (case-insensitive, after entity decoding).

## Properties

### <a id="DndMcpAICsharpFun_Features_News_NewsSource_Defaults"></a> Defaults

```csharp
public static IReadOnlyList<NewsSource> Defaults { get; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[NewsSource](DndMcpAICsharpFun.Features.News.NewsSource.md)\>

### <a id="DndMcpAICsharpFun_Features_News_NewsSource_FeedUrl"></a> FeedUrl

```csharp
public string FeedUrl { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_News_NewsSource_Host"></a> Host

Only items linking to this host are kept.

```csharp
public string Host { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_News_NewsSource_Name"></a> Name

```csharp
public string Name { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_News_NewsSource_SiteUrl"></a> SiteUrl

```csharp
public string SiteUrl { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_News_NewsSource_TitleFilter"></a> TitleFilter

Optional: pipe-separated words; a title must contain one (case-insensitive, after entity decoding).

```csharp
public string? TitleFilter { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)?

