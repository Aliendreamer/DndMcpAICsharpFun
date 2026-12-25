# <a id="DndMcpAICsharpFun_Infrastructure_Http_DndResilience"></a> Class DndResilience

Namespace: [DndMcpAICsharpFun.Infrastructure.Http](DndMcpAICsharpFun.Infrastructure.Http.md)  
Assembly: DndMcpAICsharpFun.dll  

The one retry and circuit-breaker setup for outgoing HTTP. Not <code>AddStandardResilienceHandler</code>: that adds a
30 s overall timeout, and Ollama calls run for minutes.

```csharp
public static class DndResilience
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[DndResilience](DndMcpAICsharpFun.Infrastructure.Http.DndResilience.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.MemberwiseClone\(\)](https://learn.microsoft.com/dotnet/api/system.object.memberwiseclone), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Methods

### <a id="DndMcpAICsharpFun_Infrastructure_Http_DndResilience_AddDndResilience_Microsoft_Extensions_DependencyInjection_IHttpClientBuilder_System_Nullable_System_TimeSpan__"></a> AddDndResilience\(IHttpClientBuilder, TimeSpan?\)

Adds retry (outermost), circuit breaker and, when <code class="paramref">perTryTimeout</code> is set, a timeout per try
(innermost). <code>HttpClient.Timeout</code> becomes infinite, so the per-try timeout is the only one.
Transient means connection errors, 5xx, 408 and 429; caller cancellation is neither retried nor counted.

```csharp
public static IHttpClientBuilder AddDndResilience(this IHttpClientBuilder builder, TimeSpan? perTryTimeout)
```

#### Parameters

`builder` [IHttpClientBuilder](https://learn.microsoft.com/dotnet/api/microsoft.extensions.dependencyinjection.ihttpclientbuilder)

`perTryTimeout` [TimeSpan](https://learn.microsoft.com/dotnet/api/system.timespan)?

#### Returns

 [IHttpClientBuilder](https://learn.microsoft.com/dotnet/api/microsoft.extensions.dependencyinjection.ihttpclientbuilder)

### <a id="DndMcpAICsharpFun_Infrastructure_Http_DndResilience_AddDndResilienceWithTimeout_Microsoft_Extensions_DependencyInjection_IHttpClientBuilder_System_Func_System_IServiceProvider_System_Nullable_System_TimeSpan___"></a> AddDndResilienceWithTimeout\(IHttpClientBuilder, Func<IServiceProvider, TimeSpan?\>\)

Same as above, but the per-try timeout is read from the service provider when the pipeline is built
(for a timeout that lives in an options class, such as <code>BookExtractorOptions.Timeout</code>).

```csharp
public static IHttpClientBuilder AddDndResilienceWithTimeout(this IHttpClientBuilder builder, Func<IServiceProvider, TimeSpan?> perTryTimeout)
```

#### Parameters

`builder` [IHttpClientBuilder](https://learn.microsoft.com/dotnet/api/microsoft.extensions.dependencyinjection.ihttpclientbuilder)

`perTryTimeout` [Func](https://learn.microsoft.com/dotnet/api/system.func\-2)<[IServiceProvider](https://learn.microsoft.com/dotnet/api/system.iserviceprovider), [TimeSpan](https://learn.microsoft.com/dotnet/api/system.timespan)?\>

#### Returns

 [IHttpClientBuilder](https://learn.microsoft.com/dotnet/api/microsoft.extensions.dependencyinjection.ihttpclientbuilder)

