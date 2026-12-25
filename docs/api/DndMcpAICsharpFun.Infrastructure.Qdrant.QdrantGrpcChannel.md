# <a id="DndMcpAICsharpFun_Infrastructure_Qdrant_QdrantGrpcChannel"></a> Class QdrantGrpcChannel

Namespace: [DndMcpAICsharpFun.Infrastructure.Qdrant](DndMcpAICsharpFun.Infrastructure.Qdrant.md)  
Assembly: DndMcpAICsharpFun.dll  

Builds the Qdrant client on a `GrpcChannel` that carries gRPC's own retry policy (service config),
not the HTTP resilience handler: gRPC retries need the response trailers, which an HTTP handler does not see.
Host and port as before; plain http, no API key and no call deadline (what <code>new QdrantClient(host, port)</code> does).
Retries are logged by grpc-dotnet itself through the channel's logger factory (category Grpc.Net.Client.*, Debug).

```csharp
public static class QdrantGrpcChannel
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[QdrantGrpcChannel](DndMcpAICsharpFun.Infrastructure.Qdrant.QdrantGrpcChannel.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.MemberwiseClone\(\)](https://learn.microsoft.com/dotnet/api/system.object.memberwiseclone), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Methods

### <a id="DndMcpAICsharpFun_Infrastructure_Qdrant_QdrantGrpcChannel_CreateClient_DndMcpAICsharpFun_Infrastructure_Qdrant_QdrantOptions_Microsoft_Extensions_Logging_ILoggerFactory_"></a> CreateClient\(QdrantOptions, ILoggerFactory\)

```csharp
public static QdrantClient CreateClient(QdrantOptions options, ILoggerFactory loggerFactory)
```

#### Parameters

`options` [QdrantOptions](DndMcpAICsharpFun.Infrastructure.Qdrant.QdrantOptions.md)

`loggerFactory` [ILoggerFactory](https://learn.microsoft.com/dotnet/api/microsoft.extensions.logging.iloggerfactory)

#### Returns

 [QdrantClient](https://github.com/qdrant/qdrant\-dotnet/blob/999e0ab444c4b92f3bd3edb7ce35bd93613b9ee1/src/Qdrant.Client/QdrantClient.cs)

