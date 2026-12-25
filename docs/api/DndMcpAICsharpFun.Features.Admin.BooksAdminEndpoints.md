# <a id="DndMcpAICsharpFun_Features_Admin_BooksAdminEndpoints"></a> Class BooksAdminEndpoints

Namespace: [DndMcpAICsharpFun.Features.Admin](DndMcpAICsharpFun.Features.Admin.md)  
Assembly: DndMcpAICsharpFun.dll  

```csharp
public static class BooksAdminEndpoints
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[BooksAdminEndpoints](DndMcpAICsharpFun.Features.Admin.BooksAdminEndpoints.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.MemberwiseClone\(\)](https://learn.microsoft.com/dotnet/api/system.object.memberwiseclone), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Fields

### <a id="DndMcpAICsharpFun_Features_Admin_BooksAdminEndpoints_ProgrammaticBooks"></a> ProgrammaticBooks

Ruling R23 — allow-list for programmatic extraction: only books the extractor's parsers have been scored
against (the 2014 core books plus the 13 supplements dry-run in Phase 1). Anything else gets a 400.

```csharp
public static readonly IReadOnlySet<string> ProgrammaticBooks
```

#### Field Value

 [IReadOnlySet](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlyset\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>

## Methods

### <a id="DndMcpAICsharpFun_Features_Admin_BooksAdminEndpoints_MapBooksAdmin_Microsoft_AspNetCore_Routing_RouteGroupBuilder_"></a> MapBooksAdmin\(RouteGroupBuilder\)

```csharp
public static RouteGroupBuilder MapBooksAdmin(this RouteGroupBuilder group)
```

#### Parameters

`group` [RouteGroupBuilder](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.routing.routegroupbuilder)

#### Returns

 [RouteGroupBuilder](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.routing.routegroupbuilder)

