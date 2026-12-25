# <a id="DndMcpAICsharpFun_Extensions_LangfuseExtensions"></a> Class LangfuseExtensions

Namespace: [DndMcpAICsharpFun.Extensions](DndMcpAICsharpFun.Extensions.md)  
Assembly: DndMcpAICsharpFun.dll  

```csharp
public static class LangfuseExtensions
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[LangfuseExtensions](DndMcpAICsharpFun.Extensions.LangfuseExtensions.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.MemberwiseClone\(\)](https://learn.microsoft.com/dotnet/api/system.object.memberwiseclone), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Methods

### <a id="DndMcpAICsharpFun_Extensions_LangfuseExtensions_AddLangfuseApi_Microsoft_Extensions_DependencyInjection_IServiceCollection_Microsoft_Extensions_Configuration_IConfiguration_"></a> AddLangfuseApi\(IServiceCollection, IConfiguration\)

Binds <code>Langfuse</code> and registers `ILangfuseApi`: the real client when both keys are set, else a no-op.
Only the SDK's API client is registered (<code>AddLangfuse</code>), never its exporter or tracing.

```csharp
public static IServiceCollection AddLangfuseApi(this IServiceCollection services, IConfiguration config)
```

#### Parameters

`services` [IServiceCollection](https://learn.microsoft.com/dotnet/api/microsoft.extensions.dependencyinjection.iservicecollection)

`config` [IConfiguration](https://learn.microsoft.com/dotnet/api/microsoft.extensions.configuration.iconfiguration)

#### Returns

 [IServiceCollection](https://learn.microsoft.com/dotnet/api/microsoft.extensions.dependencyinjection.iservicecollection)

