# <a id="DndMcpAICsharpFun_Features_LevelUp_OpenGrantPools"></a> Class OpenGrantPools

Namespace: [DndMcpAICsharpFun.Features.LevelUp](DndMcpAICsharpFun.Features.LevelUp.md)  
Assembly: DndMcpAICsharpFun.dll  

The names an open Tool or Language grant is picked from, chosen by its `OpenGrantPool`.

```csharp
public static class OpenGrantPools
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[OpenGrantPools](DndMcpAICsharpFun.Features.LevelUp.OpenGrantPools.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.MemberwiseClone\(\)](https://learn.microsoft.com/dotnet/api/system.object.memberwiseclone), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Methods

### <a id="DndMcpAICsharpFun_Features_LevelUp_OpenGrantPools_Languages_DndMcpAICsharpFun_Features_LevelUp_OpenGrantPool_System_Collections_Generic_IReadOnlyList_System_String__System_Collections_Generic_IReadOnlyList_System_String__"></a> Languages\(OpenGrantPool, IReadOnlyList<string\>, IReadOnlyList<string\>\)

The standard languages when the pool says so and the file marks any; otherwise every language.

```csharp
public static IReadOnlyList<string> Languages(OpenGrantPool pool, IReadOnlyList<string> all, IReadOnlyList<string> standard)
```

#### Parameters

`pool` [OpenGrantPool](DndMcpAICsharpFun.Features.LevelUp.OpenGrantPool.md)

`all` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>

`standard` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>

#### Returns

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>

### <a id="DndMcpAICsharpFun_Features_LevelUp_OpenGrantPools_Tools_DndMcpAICsharpFun_Features_LevelUp_OpenGrantPool_System_Collections_Generic_IEnumerable_DndMcpAICsharpFun_Features_Equipment_CatalogItem__"></a> Tools\(OpenGrantPool, IEnumerable<CatalogItem\>\)

Tool names of the catalog items that fit the pool; any tool takes every tool.

```csharp
public static IReadOnlyList<string> Tools(OpenGrantPool pool, IEnumerable<CatalogItem> items)
```

#### Parameters

`pool` [OpenGrantPool](DndMcpAICsharpFun.Features.LevelUp.OpenGrantPool.md)

`items` [IEnumerable](https://learn.microsoft.com/dotnet/api/system.collections.generic.ienumerable\-1)<[CatalogItem](DndMcpAICsharpFun.Features.Equipment.CatalogItem.md)\>

#### Returns

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>

