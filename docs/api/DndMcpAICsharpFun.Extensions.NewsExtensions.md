# <a id="DndMcpAICsharpFun_Extensions_NewsExtensions"></a> Class NewsExtensions

Namespace: [DndMcpAICsharpFun.Extensions](DndMcpAICsharpFun.Extensions.md)  
Assembly: DndMcpAICsharpFun.dll  

```csharp
public static class NewsExtensions
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[NewsExtensions](DndMcpAICsharpFun.Extensions.NewsExtensions.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.MemberwiseClone\(\)](https://learn.microsoft.com/dotnet/api/system.object.memberwiseclone), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Fields

### <a id="DndMcpAICsharpFun_Extensions_NewsExtensions_CacheName"></a> CacheName

```csharp
public const string CacheName = "news"
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

## Methods

### <a id="DndMcpAICsharpFun_Extensions_NewsExtensions_AddNews_Microsoft_Extensions_DependencyInjection_IServiceCollection_Microsoft_Extensions_Configuration_IConfiguration_"></a> AddNews\(IServiceCollection, IConfiguration\)

The news sites (<code>News:Sources</code>, or the five defaults): a resilient client, a three-hour FusionCache named <code>news</code>, and the reader.

```csharp
public static IServiceCollection AddNews(this IServiceCollection services, IConfiguration config)
```

#### Parameters

`services` [IServiceCollection](https://learn.microsoft.com/dotnet/api/microsoft.extensions.dependencyinjection.iservicecollection)

`config` [IConfiguration](https://learn.microsoft.com/dotnet/api/microsoft.extensions.configuration.iconfiguration)

#### Returns

 [IServiceCollection](https://learn.microsoft.com/dotnet/api/microsoft.extensions.dependencyinjection.iservicecollection)

### <a id="DndMcpAICsharpFun_Extensions_NewsExtensions_ResolveSources_Microsoft_Extensions_Configuration_IConfiguration_System_Collections_Generic_ICollection_System_String__"></a> ResolveSources\(IConfiguration, ICollection<string\>\)

<code>News:Sources</code> when it holds valid entries, else the defaults. Entries missing a Name, FeedUrl or Host are
dropped, as are later duplicates by Name (case-insensitive); each drop adds a message to <code class="paramref">warnings</code>.

```csharp
public static IReadOnlyList<NewsSource> ResolveSources(IConfiguration config, ICollection<string> warnings)
```

#### Parameters

`config` [IConfiguration](https://learn.microsoft.com/dotnet/api/microsoft.extensions.configuration.iconfiguration)

`warnings` [ICollection](https://learn.microsoft.com/dotnet/api/system.collections.generic.icollection\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>

#### Returns

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[NewsSource](DndMcpAICsharpFun.Features.News.NewsSource.md)\>

