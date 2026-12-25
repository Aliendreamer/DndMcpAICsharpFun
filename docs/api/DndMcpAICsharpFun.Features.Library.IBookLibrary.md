# <a id="DndMcpAICsharpFun_Features_Library_IBookLibrary"></a> Interface IBookLibrary

Namespace: [DndMcpAICsharpFun.Features.Library](DndMcpAICsharpFun.Features.Library.md)  
Assembly: DndMcpAICsharpFun.dll  

```csharp
public interface IBookLibrary
```

## Methods

### <a id="DndMcpAICsharpFun_Features_Library_IBookLibrary_ChaptersAsync_System_String_System_Threading_CancellationToken_"></a> ChaptersAsync\(string, CancellationToken\)

```csharp
Task<IReadOnlyList<BookChapter>> ChaptersAsync(string key, CancellationToken ct)
```

#### Parameters

`key` [string](https://learn.microsoft.com/dotnet/api/system.string)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[BookChapter](DndMcpAICsharpFun.Features.Library.BookChapter.md)\>\>

### <a id="DndMcpAICsharpFun_Features_Library_IBookLibrary_EntriesAsync_System_String_System_Threading_CancellationToken_"></a> EntriesAsync\(string, CancellationToken\)

The book's accepted entities by name, each with its stored PDF page.

```csharp
Task<IReadOnlyList<BookEntry>> EntriesAsync(string key, CancellationToken ct)
```

#### Parameters

`key` [string](https://learn.microsoft.com/dotnet/api/system.string)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[BookEntry](DndMcpAICsharpFun.Features.Library.BookEntry.md)\>\>

### <a id="DndMcpAICsharpFun_Features_Library_IBookLibrary_FindAsync_System_String_System_Threading_CancellationToken_"></a> FindAsync\(string, CancellationToken\)

```csharp
Task<LibraryBook?> FindAsync(string key, CancellationToken ct)
```

#### Parameters

`key` [string](https://learn.microsoft.com/dotnet/api/system.string)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[LibraryBook](DndMcpAICsharpFun.Features.Library.LibraryBook.md)?\>

### <a id="DndMcpAICsharpFun_Features_Library_IBookLibrary_ListAsync_System_Threading_CancellationToken_"></a> ListAsync\(CancellationToken\)

```csharp
Task<IReadOnlyList<LibraryBook>> ListAsync(CancellationToken ct)
```

#### Parameters

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[LibraryBook](DndMcpAICsharpFun.Features.Library.LibraryBook.md)\>\>

### <a id="DndMcpAICsharpFun_Features_Library_IBookLibrary_PageCountAsync_System_String_System_Threading_CancellationToken_"></a> PageCountAsync\(string, CancellationToken\)

The PDF's page count; null when the book is not stored or the extractor cannot say.

```csharp
Task<int?> PageCountAsync(string key, CancellationToken ct)
```

#### Parameters

`key` [string](https://learn.microsoft.com/dotnet/api/system.string)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[int](https://learn.microsoft.com/dotnet/api/system.int32)?\>

