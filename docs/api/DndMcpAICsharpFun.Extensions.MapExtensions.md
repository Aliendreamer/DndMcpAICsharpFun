# <a id="DndMcpAICsharpFun_Extensions_MapExtensions"></a> Class MapExtensions

Namespace: [DndMcpAICsharpFun.Extensions](DndMcpAICsharpFun.Extensions.md)  
Assembly: DndMcpAICsharpFun.dll  

```csharp
public static class MapExtensions
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[MapExtensions](DndMcpAICsharpFun.Extensions.MapExtensions.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.MemberwiseClone\(\)](https://learn.microsoft.com/dotnet/api/system.object.memberwiseclone), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Methods

### <a id="DndMcpAICsharpFun_Extensions_MapExtensions_AddDndMaps_Microsoft_Extensions_DependencyInjection_IServiceCollection_Microsoft_Extensions_Configuration_IConfiguration_"></a> AddDndMaps\(IServiceCollection, IConfiguration\)

Maps: the users' libraries, the campaigns' links, the pictures in the store, its cleanup, and drawing (section
<code>MapGeneration</code>).

```csharp
public static IServiceCollection AddDndMaps(this IServiceCollection services, IConfiguration config)
```

#### Parameters

`services` [IServiceCollection](https://learn.microsoft.com/dotnet/api/microsoft.extensions.dependencyinjection.iservicecollection)

`config` [IConfiguration](https://learn.microsoft.com/dotnet/api/microsoft.extensions.configuration.iconfiguration)

#### Returns

 [IServiceCollection](https://learn.microsoft.com/dotnet/api/microsoft.extensions.dependencyinjection.iservicecollection)

