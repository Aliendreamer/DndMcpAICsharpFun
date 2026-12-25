# <a id="DndMcpAICsharpFun_Infrastructure_Qdrant_QdrantCollectionInitializer"></a> Class QdrantCollectionInitializer

Namespace: [DndMcpAICsharpFun.Infrastructure.Qdrant](DndMcpAICsharpFun.Infrastructure.Qdrant.md)  
Assembly: DndMcpAICsharpFun.dll  

```csharp
[ExcludeFromCodeCoverage]
public sealed class QdrantCollectionInitializer : IHostedService
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[QdrantCollectionInitializer](DndMcpAICsharpFun.Infrastructure.Qdrant.QdrantCollectionInitializer.md)

#### Implements

[IHostedService](https://learn.microsoft.com/dotnet/api/microsoft.extensions.hosting.ihostedservice)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Infrastructure_Qdrant_QdrantCollectionInitializer__ctor_Qdrant_Client_QdrantClient_Microsoft_Extensions_Options_IOptions_DndMcpAICsharpFun_Infrastructure_Qdrant_QdrantOptions__DndMcpAICsharpFun_Infrastructure_Qdrant_QdrantSparseState_Microsoft_Extensions_Logging_ILogger_DndMcpAICsharpFun_Infrastructure_Qdrant_QdrantCollectionInitializer__Polly_Registry_ResiliencePipelineProvider_System_String__"></a> QdrantCollectionInitializer\(QdrantClient, IOptions<QdrantOptions\>, QdrantSparseState, ILogger<QdrantCollectionInitializer\>, ResiliencePipelineProvider<string\>\)

```csharp
public QdrantCollectionInitializer(QdrantClient client, IOptions<QdrantOptions> options, QdrantSparseState sparseState, ILogger<QdrantCollectionInitializer> logger, ResiliencePipelineProvider<string> pipelines)
```

#### Parameters

`client` [QdrantClient](https://github.com/qdrant/qdrant\-dotnet/blob/999e0ab444c4b92f3bd3edb7ce35bd93613b9ee1/src/Qdrant.Client/QdrantClient.cs)

`options` [IOptions](https://learn.microsoft.com/dotnet/api/microsoft.extensions.options.ioptions\-1)<[QdrantOptions](DndMcpAICsharpFun.Infrastructure.Qdrant.QdrantOptions.md)\>

`sparseState` [QdrantSparseState](DndMcpAICsharpFun.Infrastructure.Qdrant.QdrantSparseState.md)

`logger` [ILogger](https://learn.microsoft.com/dotnet/api/microsoft.extensions.logging.ilogger\-1)<[QdrantCollectionInitializer](DndMcpAICsharpFun.Infrastructure.Qdrant.QdrantCollectionInitializer.md)\>

`pipelines` [ResiliencePipelineProvider](https://github.com/App\-vNext/Polly/blob/077cf388fc5a85a7f6cd0fdcb2b68d17a898019e/src/Polly.Core/Registry/ResiliencePipelineProvider.cs)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>

## Methods

### <a id="DndMcpAICsharpFun_Infrastructure_Qdrant_QdrantCollectionInitializer_StartAsync_System_Threading_CancellationToken_"></a> StartAsync\(CancellationToken\)

Triggered when the application host is ready to start the service.

```csharp
public Task StartAsync(CancellationToken cancellationToken)
```

#### Parameters

`cancellationToken` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

Indicates that the start process has been aborted.

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task)

A `Task` that represents the asynchronous Start operation.

### <a id="DndMcpAICsharpFun_Infrastructure_Qdrant_QdrantCollectionInitializer_StopAsync_System_Threading_CancellationToken_"></a> StopAsync\(CancellationToken\)

Triggered when the application host is performing a graceful shutdown.

```csharp
public Task StopAsync(CancellationToken cancellationToken)
```

#### Parameters

`cancellationToken` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

Indicates that the shutdown process should no longer be graceful.

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task)

A `Task` that represents the asynchronous Stop operation.

