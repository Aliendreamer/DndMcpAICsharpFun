# <a id="DndMcpAICsharpFun_Infrastructure_Qdrant"></a> Namespace DndMcpAICsharpFun.Infrastructure.Qdrant

### Classes

 [EntityPayloadFields](DndMcpAICsharpFun.Infrastructure.Qdrant.EntityPayloadFields.md)

 [QdrantCollectionInitializer](DndMcpAICsharpFun.Infrastructure.Qdrant.QdrantCollectionInitializer.md)

 [QdrantGrpcChannel](DndMcpAICsharpFun.Infrastructure.Qdrant.QdrantGrpcChannel.md)

Builds the Qdrant client on a `GrpcChannel` that carries gRPC's own retry policy (service config),
not the HTTP resilience handler: gRPC retries need the response trailers, which an HTTP handler does not see.
Host and port as before; plain http, no API key and no call deadline (what <code>new QdrantClient(host, port)</code> does).
Retries are logged by grpc-dotnet itself through the channel's logger factory (category Grpc.Net.Client.*, Debug).

 [QdrantHealthCheck](DndMcpAICsharpFun.Infrastructure.Qdrant.QdrantHealthCheck.md)

 [QdrantOptions](DndMcpAICsharpFun.Infrastructure.Qdrant.QdrantOptions.md)

 [QdrantPayloadFields](DndMcpAICsharpFun.Infrastructure.Qdrant.QdrantPayloadFields.md)

 [QdrantQuantization](DndMcpAICsharpFun.Infrastructure.Qdrant.QdrantQuantization.md)

Pure builders that map `QdrantQuantizationOptions` onto Qdrant gRPC types:
the scalar int8 `QuantizationConfig` for collection setup, and the
rescoring `SearchParams` for queries. Kept side-effect-free so the mapping is
unit-tested independently of the (coverage-excluded) client wiring.

 [QdrantQuantizationOptions](DndMcpAICsharpFun.Infrastructure.Qdrant.QdrantQuantizationOptions.md)

 [QdrantSearchClientAdapter](DndMcpAICsharpFun.Infrastructure.Qdrant.QdrantSearchClientAdapter.md)

 [QdrantSparseState](DndMcpAICsharpFun.Infrastructure.Qdrant.QdrantSparseState.md)

 [QdrantStartupResilience](DndMcpAICsharpFun.Infrastructure.Qdrant.QdrantStartupResilience.md)

The "qdrant-startup" resilience pipeline: Qdrant may still be booting when the host starts.

### Interfaces

 [IQdrantSearchClient](DndMcpAICsharpFun.Infrastructure.Qdrant.IQdrantSearchClient.md)

