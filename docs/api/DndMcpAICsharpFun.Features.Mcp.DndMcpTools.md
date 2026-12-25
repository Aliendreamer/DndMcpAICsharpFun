# <a id="DndMcpAICsharpFun_Features_Mcp_DndMcpTools"></a> Class DndMcpTools

Namespace: [DndMcpAICsharpFun.Features.Mcp](DndMcpAICsharpFun.Features.Mcp.md)  
Assembly: DndMcpAICsharpFun.dll  

```csharp
[McpServerToolType]
public sealed class DndMcpTools
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[DndMcpTools](DndMcpAICsharpFun.Features.Mcp.DndMcpTools.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Mcp_DndMcpTools__ctor_DndMcpAICsharpFun_Features_Retrieval_IRagRetrievalService_DndMcpAICsharpFun_Features_Retrieval_Entities_IEntityRetrievalService_DndMcpAICsharpFun_Features_Retrieval_IFusedRetrievalService_DndMcpAICsharpFun_Features_Retrieval_Entities_NamedEntityLookup_DndMcpAICsharpFun_Features_Mcp_McpRequestEdition_Microsoft_Extensions_Options_IOptions_DndMcpAICsharpFun_Features_Retrieval_RetrievalOptions__"></a> DndMcpTools\(IRagRetrievalService, IEntityRetrievalService, IFusedRetrievalService, NamedEntityLookup?, McpRequestEdition?, IOptions<RetrievalOptions\>?\)

```csharp
public DndMcpTools(IRagRetrievalService ragService, IEntityRetrievalService entityService, IFusedRetrievalService fusedService, NamedEntityLookup? lookup = null, McpRequestEdition? requestEdition = null, IOptions<RetrievalOptions>? retrieval = null)
```

#### Parameters

`ragService` [IRagRetrievalService](DndMcpAICsharpFun.Features.Retrieval.IRagRetrievalService.md)

`entityService` [IEntityRetrievalService](DndMcpAICsharpFun.Features.Retrieval.Entities.IEntityRetrievalService.md)

`fusedService` [IFusedRetrievalService](DndMcpAICsharpFun.Features.Retrieval.IFusedRetrievalService.md)

`lookup` [NamedEntityLookup](DndMcpAICsharpFun.Features.Retrieval.Entities.NamedEntityLookup.md)?

`requestEdition` [McpRequestEdition](DndMcpAICsharpFun.Features.Mcp.McpRequestEdition.md)?

`retrieval` [IOptions](https://learn.microsoft.com/dotnet/api/microsoft.extensions.options.ioptions\-1)<[RetrievalOptions](DndMcpAICsharpFun.Features.Retrieval.RetrievalOptions.md)\>?

## Methods

### <a id="DndMcpAICsharpFun_Features_Mcp_DndMcpTools_get_entity_System_String_System_Nullable_System_Int32__System_String_System_Boolean_System_Threading_CancellationToken_"></a> get\_entity\(string, int?, string?, bool, CancellationToken\)

```csharp
[McpServerTool]
public Task<string> get_entity(string id, int? part = null, string? section = null, bool includeLore = false, CancellationToken ct = default)
```

#### Parameters

`id` [string](https://learn.microsoft.com/dotnet/api/system.string)

`part` [int](https://learn.microsoft.com/dotnet/api/system.int32)?

`section` [string](https://learn.microsoft.com/dotnet/api/system.string)?

`includeLore` [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>

### <a id="DndMcpAICsharpFun_Features_Mcp_DndMcpTools_list_entities_System_String_System_Nullable_System_Double__System_Nullable_System_Double__System_Nullable_System_Int32__System_String_System_String_System_String_System_String_System_Int32_System_Threading_CancellationToken_"></a> list\_entities\(string?, double?, double?, int?, string?, string?, string?, string?, int, CancellationToken\)

```csharp
[McpServerTool]
public Task<string> list_entities(string? type = null, double? crMin = null, double? crMax = null, int? spellLevel = null, string? damageType = null, string? keyword = null, string? sourceBook = null, string? castableByClass = null, int limit = 50, CancellationToken ct = default)
```

#### Parameters

`type` [string](https://learn.microsoft.com/dotnet/api/system.string)?

`crMin` [double](https://learn.microsoft.com/dotnet/api/system.double)?

`crMax` [double](https://learn.microsoft.com/dotnet/api/system.double)?

`spellLevel` [int](https://learn.microsoft.com/dotnet/api/system.int32)?

`damageType` [string](https://learn.microsoft.com/dotnet/api/system.string)?

`keyword` [string](https://learn.microsoft.com/dotnet/api/system.string)?

`sourceBook` [string](https://learn.microsoft.com/dotnet/api/system.string)?

`castableByClass` [string](https://learn.microsoft.com/dotnet/api/system.string)?

`limit` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>

### <a id="DndMcpAICsharpFun_Features_Mcp_DndMcpTools_search_dnd_System_String_System_Int32_System_String_System_Threading_CancellationToken_"></a> search\_dnd\(string, int, string?, CancellationToken\)

```csharp
[McpServerTool]
public Task<string> search_dnd(string query, int topK = 5, string? edition = null, CancellationToken ct = default)
```

#### Parameters

`query` [string](https://learn.microsoft.com/dotnet/api/system.string)

`topK` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`edition` [string](https://learn.microsoft.com/dotnet/api/system.string)?

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>

### <a id="DndMcpAICsharpFun_Features_Mcp_DndMcpTools_search_entities_System_String_System_String_System_String_System_Nullable_System_Double__System_Nullable_System_Int32__System_Int32_System_String_System_String_System_Threading_CancellationToken_"></a> search\_entities\(string, string?, string?, double?, int?, int, string?, string?, CancellationToken\)

```csharp
[McpServerTool]
public Task<string> search_entities(string query, string? type = null, string? keyword = null, double? crMax = null, int? spellLevel = null, int topK = 6, string? sourceBook = null, string? edition = null, CancellationToken ct = default)
```

#### Parameters

`query` [string](https://learn.microsoft.com/dotnet/api/system.string)

`type` [string](https://learn.microsoft.com/dotnet/api/system.string)?

`keyword` [string](https://learn.microsoft.com/dotnet/api/system.string)?

`crMax` [double](https://learn.microsoft.com/dotnet/api/system.double)?

`spellLevel` [int](https://learn.microsoft.com/dotnet/api/system.int32)?

`topK` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`sourceBook` [string](https://learn.microsoft.com/dotnet/api/system.string)?

`edition` [string](https://learn.microsoft.com/dotnet/api/system.string)?

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>

### <a id="DndMcpAICsharpFun_Features_Mcp_DndMcpTools_search_lore_System_String_System_Int32_System_String_System_Threading_CancellationToken_"></a> search\_lore\(string, int, string?, CancellationToken\)

```csharp
[McpServerTool]
public Task<string> search_lore(string query, int topK = 5, string? edition = null, CancellationToken ct = default)
```

#### Parameters

`query` [string](https://learn.microsoft.com/dotnet/api/system.string)

`topK` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`edition` [string](https://learn.microsoft.com/dotnet/api/system.string)?

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>

