# <a id="DndMcpAICsharpFun_Features_Admin_BookRegistrationService"></a> Class BookRegistrationService

Namespace: [DndMcpAICsharpFun.Features.Admin](DndMcpAICsharpFun.Features.Admin.md)  
Assembly: DndMcpAICsharpFun.dll  

```csharp
public sealed class BookRegistrationService
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[BookRegistrationService](DndMcpAICsharpFun.Features.Admin.BookRegistrationService.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Admin_BookRegistrationService__ctor_DndMcpAICsharpFun_Features_Ingestion_Tracking_IIngestionTracker_DndMcpAICsharpFun_Features_Ingestion_FivetoolsIngestion_BookSourceRegistry_Microsoft_Extensions_Options_IOptions_DndMcpAICsharpFun_Infrastructure_Ingestion_IngestionOptions__Microsoft_Extensions_Logging_ILogger_DndMcpAICsharpFun_Features_Admin_BookRegistrationService__"></a> BookRegistrationService\(IIngestionTracker, BookSourceRegistry, IOptions<IngestionOptions\>, ILogger<BookRegistrationService\>\)

```csharp
public BookRegistrationService(IIngestionTracker tracker, BookSourceRegistry registry, IOptions<IngestionOptions> ingestionOptions, ILogger<BookRegistrationService> logger)
```

#### Parameters

`tracker` [IIngestionTracker](DndMcpAICsharpFun.Features.Ingestion.Tracking.IIngestionTracker.md)

`registry` [BookSourceRegistry](DndMcpAICsharpFun.Features.Ingestion.FivetoolsIngestion.BookSourceRegistry.md)

`ingestionOptions` [IOptions](https://learn.microsoft.com/dotnet/api/microsoft.extensions.options.ioptions\-1)<[IngestionOptions](DndMcpAICsharpFun.Infrastructure.Ingestion.IngestionOptions.md)\>

`logger` [ILogger](https://learn.microsoft.com/dotnet/api/microsoft.extensions.logging.ilogger\-1)<[BookRegistrationService](DndMcpAICsharpFun.Features.Admin.BookRegistrationService.md)\>

## Methods

### <a id="DndMcpAICsharpFun_Features_Admin_BookRegistrationService_RegisterAsync_System_String_System_IO_Stream_System_Threading_CancellationToken_"></a> RegisterAsync\(string?, Stream, CancellationToken\)

```csharp
public Task<BookRegistrationResult> RegisterAsync(string? contentType, Stream body, CancellationToken ct)
```

#### Parameters

`contentType` [string](https://learn.microsoft.com/dotnet/api/system.string)?

`body` [Stream](https://learn.microsoft.com/dotnet/api/system.io.stream)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[BookRegistrationResult](DndMcpAICsharpFun.Features.Admin.BookRegistrationResult.md)\>

### <a id="DndMcpAICsharpFun_Features_Admin_BookRegistrationService_RegisterFileAsync_System_IO_Stream_System_String_System_String_System_String_System_String_System_String_System_Threading_CancellationToken_"></a> RegisterFileAsync\(Stream, string, string?, string?, string?, string?, CancellationToken\)

Registers an already-open PDF stream (the Blazor admin upload) with the same file-name sanitising, validation
and record creation as the multipart route.

```csharp
public Task<BookRegistrationResult> RegisterFileAsync(Stream pdf, string fileName, string? displayName, string? version, string? bookTypeRaw, string? fivetoolsSourceKey, CancellationToken ct)
```

#### Parameters

`pdf` [Stream](https://learn.microsoft.com/dotnet/api/system.io.stream)

`fileName` [string](https://learn.microsoft.com/dotnet/api/system.string)

`displayName` [string](https://learn.microsoft.com/dotnet/api/system.string)?

`version` [string](https://learn.microsoft.com/dotnet/api/system.string)?

`bookTypeRaw` [string](https://learn.microsoft.com/dotnet/api/system.string)?

`fivetoolsSourceKey` [string](https://learn.microsoft.com/dotnet/api/system.string)?

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[BookRegistrationResult](DndMcpAICsharpFun.Features.Admin.BookRegistrationResult.md)\>

