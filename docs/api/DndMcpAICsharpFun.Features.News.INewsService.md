# <a id="DndMcpAICsharpFun_Features_News_INewsService"></a> Interface INewsService

Namespace: [DndMcpAICsharpFun.Features.News](DndMcpAICsharpFun.Features.News.md)  
Assembly: DndMcpAICsharpFun.dll  

```csharp
public interface INewsService
```

## Methods

### <a id="DndMcpAICsharpFun_Features_News_INewsService_GetAllAsync_System_Threading_CancellationToken_"></a> GetAllAsync\(CancellationToken\)

One `SourceNews` per source, in source order; a failing source never throws.

```csharp
Task<IReadOnlyList<SourceNews>> GetAllAsync(CancellationToken ct)
```

#### Parameters

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[SourceNews](DndMcpAICsharpFun.Features.News.SourceNews.md)\>\>

