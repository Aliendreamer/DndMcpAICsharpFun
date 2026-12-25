# <a id="DndMcpAICsharpFun_Features_Mcp_McpApiKeyRepository"></a> Class McpApiKeyRepository

Namespace: [DndMcpAICsharpFun.Features.Mcp](DndMcpAICsharpFun.Features.Mcp.md)  
Assembly: DndMcpAICsharpFun.dll  

Stores personal MCP API keys; the plaintext is returned once at creation and never persisted.

```csharp
public sealed class McpApiKeyRepository
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[McpApiKeyRepository](DndMcpAICsharpFun.Features.Mcp.McpApiKeyRepository.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Mcp_McpApiKeyRepository__ctor_Microsoft_EntityFrameworkCore_IDbContextFactory_DndMcpAICsharpFun_Infrastructure_Persistence_AppDbContext__System_TimeProvider_DndMcpAICsharpFun_Infrastructure_Persistence_DbSession_DbSessionContext_"></a> McpApiKeyRepository\(IDbContextFactory<AppDbContext\>, TimeProvider, DbSessionContext\)

Stores personal MCP API keys; the plaintext is returned once at creation and never persisted.

```csharp
public McpApiKeyRepository(IDbContextFactory<AppDbContext> dbf, TimeProvider time, DbSessionContext session)
```

#### Parameters

`dbf` [IDbContextFactory](https://learn.microsoft.com/dotnet/api/microsoft.entityframeworkcore.idbcontextfactory\-1)<[AppDbContext](DndMcpAICsharpFun.Infrastructure.Persistence.AppDbContext.md)\>

`time` [TimeProvider](https://learn.microsoft.com/dotnet/api/system.timeprovider)

`session` [DbSessionContext](DndMcpAICsharpFun.Infrastructure.Persistence.DbSession.DbSessionContext.md)

## Fields

### <a id="DndMcpAICsharpFun_Features_Mcp_McpApiKeyRepository_KeyPrefix"></a> KeyPrefix

```csharp
public const string KeyPrefix = "dndmcp_"
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_Mcp_McpApiKeyRepository_TouchInterval"></a> TouchInterval

```csharp
public static readonly TimeSpan TouchInterval
```

#### Field Value

 [TimeSpan](https://learn.microsoft.com/dotnet/api/system.timespan)

## Methods

### <a id="DndMcpAICsharpFun_Features_Mcp_McpApiKeyRepository_CreateAsync_System_Int64_System_String_"></a> CreateAsync\(long, string\)

```csharp
public Task<(McpApiKey Key, string Plaintext)> CreateAsync(long userId, string name)
```

#### Parameters

`userId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`name` [string](https://learn.microsoft.com/dotnet/api/system.string)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<\([McpApiKey](DndMcpAICsharpFun.Domain.McpApiKey.md) [Key](https://learn.microsoft.com/dotnet/api/system.valuetuple\-dndmcpaicsharpfun.domain.mcpapikey,system.string\-.key), [string](https://learn.microsoft.com/dotnet/api/system.string) [Plaintext](https://learn.microsoft.com/dotnet/api/system.valuetuple\-dndmcpaicsharpfun.domain.mcpapikey,system.string\-.plaintext)\)\>

### <a id="DndMcpAICsharpFun_Features_Mcp_McpApiKeyRepository_FindActiveByPlaintextAsync_System_String_"></a> FindActiveByPlaintextAsync\(string\)

```csharp
public Task<McpApiKey?> FindActiveByPlaintextAsync(string plaintext)
```

#### Parameters

`plaintext` [string](https://learn.microsoft.com/dotnet/api/system.string)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[McpApiKey](DndMcpAICsharpFun.Domain.McpApiKey.md)?\>

### <a id="DndMcpAICsharpFun_Features_Mcp_McpApiKeyRepository_Hash_System_String_"></a> Hash\(string\)

```csharp
public static string Hash(string plaintext)
```

#### Parameters

`plaintext` [string](https://learn.microsoft.com/dotnet/api/system.string)

#### Returns

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_Mcp_McpApiKeyRepository_ListAsync_System_Int64_"></a> ListAsync\(long\)

```csharp
public Task<IReadOnlyList<McpApiKey>> ListAsync(long userId)
```

#### Parameters

`userId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[McpApiKey](DndMcpAICsharpFun.Domain.McpApiKey.md)\>\>

### <a id="DndMcpAICsharpFun_Features_Mcp_McpApiKeyRepository_RevokeAsync_System_Int64_System_Int64_"></a> RevokeAsync\(long, long\)

```csharp
public Task<bool> RevokeAsync(long keyId, long userId)
```

#### Parameters

`keyId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`userId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[bool](https://learn.microsoft.com/dotnet/api/system.boolean)\>

### <a id="DndMcpAICsharpFun_Features_Mcp_McpApiKeyRepository_TouchAsync_System_Int64_"></a> TouchAsync\(long\)

```csharp
public Task TouchAsync(long keyId)
```

#### Parameters

`keyId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task)

