# <a id="DndMcpAICsharpFun_Features_Library_IReadingPositionRepository"></a> Interface IReadingPositionRepository

Namespace: [DndMcpAICsharpFun.Features.Library](DndMcpAICsharpFun.Features.Library.md)  
Assembly: DndMcpAICsharpFun.dll  

```csharp
public interface IReadingPositionRepository
```

## Methods

### <a id="DndMcpAICsharpFun_Features_Library_IReadingPositionRepository_GetAsync_System_Int64_System_String_System_Threading_CancellationToken_"></a> GetAsync\(long, string, CancellationToken\)

The PDF page the user last read in the book, or null when none is saved.

```csharp
Task<int?> GetAsync(long userId, string bookKey, CancellationToken ct)
```

#### Parameters

`userId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`bookKey` [string](https://learn.microsoft.com/dotnet/api/system.string)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[int](https://learn.microsoft.com/dotnet/api/system.int32)?\>

### <a id="DndMcpAICsharpFun_Features_Library_IReadingPositionRepository_SaveAsync_System_Int64_System_String_System_Int32_System_Threading_CancellationToken_"></a> SaveAsync\(long, string, int, CancellationToken\)

Remembers the page; replaces any earlier one for the same user and book.

```csharp
Task SaveAsync(long userId, string bookKey, int pdfPage, CancellationToken ct)
```

#### Parameters

`userId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`bookKey` [string](https://learn.microsoft.com/dotnet/api/system.string)

`pdfPage` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task)

