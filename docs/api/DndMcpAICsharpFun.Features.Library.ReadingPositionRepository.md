# <a id="DndMcpAICsharpFun_Features_Library_ReadingPositionRepository"></a> Class ReadingPositionRepository

Namespace: [DndMcpAICsharpFun.Features.Library](DndMcpAICsharpFun.Features.Library.md)  
Assembly: DndMcpAICsharpFun.dll  

```csharp
public sealed class ReadingPositionRepository : IReadingPositionRepository
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[ReadingPositionRepository](DndMcpAICsharpFun.Features.Library.ReadingPositionRepository.md)

#### Implements

[IReadingPositionRepository](DndMcpAICsharpFun.Features.Library.IReadingPositionRepository.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Library_ReadingPositionRepository__ctor_Microsoft_EntityFrameworkCore_IDbContextFactory_DndMcpAICsharpFun_Infrastructure_Persistence_AppDbContext__System_TimeProvider_"></a> ReadingPositionRepository\(IDbContextFactory<AppDbContext\>, TimeProvider\)

```csharp
public ReadingPositionRepository(IDbContextFactory<AppDbContext> dbf, TimeProvider time)
```

#### Parameters

`dbf` [IDbContextFactory](https://learn.microsoft.com/dotnet/api/microsoft.entityframeworkcore.idbcontextfactory\-1)<[AppDbContext](DndMcpAICsharpFun.Infrastructure.Persistence.AppDbContext.md)\>

`time` [TimeProvider](https://learn.microsoft.com/dotnet/api/system.timeprovider)

## Methods

### <a id="DndMcpAICsharpFun_Features_Library_ReadingPositionRepository_GetAsync_System_Int64_System_String_System_Threading_CancellationToken_"></a> GetAsync\(long, string, CancellationToken\)

The PDF page the user last read in the book, or null when none is saved.

```csharp
public Task<int?> GetAsync(long userId, string bookKey, CancellationToken ct)
```

#### Parameters

`userId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`bookKey` [string](https://learn.microsoft.com/dotnet/api/system.string)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[int](https://learn.microsoft.com/dotnet/api/system.int32)?\>

### <a id="DndMcpAICsharpFun_Features_Library_ReadingPositionRepository_SaveAsync_System_Int64_System_String_System_Int32_System_Threading_CancellationToken_"></a> SaveAsync\(long, string, int, CancellationToken\)

Remembers the page; replaces any earlier one for the same user and book.

```csharp
public Task SaveAsync(long userId, string bookKey, int pdfPage, CancellationToken ct)
```

#### Parameters

`userId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`bookKey` [string](https://learn.microsoft.com/dotnet/api/system.string)

`pdfPage` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task)

