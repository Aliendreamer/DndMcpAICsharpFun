# <a id="DndMcpAICsharpFun_Features_Admin_IEvalUserResolver"></a> Interface IEvalUserResolver

Namespace: [DndMcpAICsharpFun.Features.Admin](DndMcpAICsharpFun.Features.Admin.md)  
Assembly: DndMcpAICsharpFun.dll  

Resolves the seeded <code>eval</code> user's id (null when absent).

```csharp
public interface IEvalUserResolver
```

## Methods

### <a id="DndMcpAICsharpFun_Features_Admin_IEvalUserResolver_ResolveTestUserAsync_System_Threading_CancellationToken_"></a> ResolveTestUserAsync\(CancellationToken\)

```csharp
Task<long?> ResolveTestUserAsync(CancellationToken ct)
```

#### Parameters

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[long](https://learn.microsoft.com/dotnet/api/system.int64)?\>

