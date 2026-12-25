# <a id="DndMcpAICsharpFun_Features_BookPages_IBookFileLocator"></a> Interface IBookFileLocator

Namespace: [DndMcpAICsharpFun.Features.BookPages](DndMcpAICsharpFun.Features.BookPages.md)  
Assembly: DndMcpAICsharpFun.dll  

Finds the on-disk PDF of a known book by its catalog key.

```csharp
public interface IBookFileLocator
```

## Methods

### <a id="DndMcpAICsharpFun_Features_BookPages_IBookFileLocator_FindPdfAsync_System_String_System_Threading_CancellationToken_"></a> FindPdfAsync\(string, CancellationToken\)

Absolute path of an existing PDF for <code class="paramref">key</code>, or null.

```csharp
Task<string?> FindPdfAsync(string key, CancellationToken ct)
```

#### Parameters

`key` [string](https://learn.microsoft.com/dotnet/api/system.string)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)?\>

