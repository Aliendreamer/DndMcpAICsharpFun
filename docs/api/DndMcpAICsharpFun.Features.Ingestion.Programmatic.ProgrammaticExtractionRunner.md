# <a id="DndMcpAICsharpFun_Features_Ingestion_Programmatic_ProgrammaticExtractionRunner"></a> Class ProgrammaticExtractionRunner

Namespace: [DndMcpAICsharpFun.Features.Ingestion.Programmatic](DndMcpAICsharpFun.Features.Ingestion.Programmatic.md)  
Assembly: DndMcpAICsharpFun.dll  

Drives the Python extractor for one book and replaces the book's canonical data with its output.
Nothing on disk or in Qdrant changes until the extractor has produced a complete, merged result.

```csharp
public sealed class ProgrammaticExtractionRunner : IProgrammaticExtractionRunner
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[ProgrammaticExtractionRunner](DndMcpAICsharpFun.Features.Ingestion.Programmatic.ProgrammaticExtractionRunner.md)

#### Implements

[IProgrammaticExtractionRunner](DndMcpAICsharpFun.Features.Ingestion.Programmatic.IProgrammaticExtractionRunner.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Ingestion_Programmatic_ProgrammaticExtractionRunner__ctor_DndMcpAICsharpFun_Features_Ingestion_Tracking_IIngestionTracker_DndMcpAICsharpFun_Features_Ingestion_Programmatic_IBookExtractorClient_DndMcpAICsharpFun_Features_Ingestion_Programmatic_OverridesStore_DndMcpAICsharpFun_Features_Ingestion_Entities_IEntityIngestionOrchestrator_DndMcpAICsharpFun_Features_Ingestion_FivetoolsIngestion_BookSourceRegistry_Microsoft_Extensions_Options_IOptions_DndMcpAICsharpFun_Features_Ingestion_Entities_EntityIngestionOptions__Microsoft_Extensions_Options_IOptions_DndMcpAICsharpFun_Infrastructure_Ingestion_IngestionOptions__Microsoft_Extensions_Options_IOptions_DndMcpAICsharpFun_Features_Ingestion_Programmatic_BookExtractorOptions__DndMcpAICsharpFun_Features_Ingestion_EntityExtraction_CanonicalJsonWriter_DndMcpAICsharpFun_Features_Entities_CanonicalJsonLoader_DndMcpAICsharpFun_Features_Ingestion_FivetoolsIngestion_EntityFieldFillService_DndMcpAICsharpFun_Features_VectorStore_Entities_IEntityVectorStore_DndMcpAICsharpFun_Features_Ingestion_Programmatic_CanonicalBookLocks_Microsoft_Extensions_Logging_ILogger_DndMcpAICsharpFun_Features_Ingestion_Programmatic_ProgrammaticExtractionRunner__System_Action_System_String__"></a> ProgrammaticExtractionRunner\(IIngestionTracker, IBookExtractorClient, OverridesStore, IEntityIngestionOrchestrator, BookSourceRegistry, IOptions<EntityIngestionOptions\>, IOptions<IngestionOptions\>, IOptions<BookExtractorOptions\>, CanonicalJsonWriter, CanonicalJsonLoader, EntityFieldFillService, IEntityVectorStore, CanonicalBookLocks, ILogger<ProgrammaticExtractionRunner\>, Action<string\>?\)

Drives the Python extractor for one book and replaces the book's canonical data with its output.
Nothing on disk or in Qdrant changes until the extractor has produced a complete, merged result.

```csharp
public ProgrammaticExtractionRunner(IIngestionTracker tracker, IBookExtractorClient client, OverridesStore overridesStore, IEntityIngestionOrchestrator ingestion, BookSourceRegistry registry, IOptions<EntityIngestionOptions> entityOptions, IOptions<IngestionOptions> ingestionOptions, IOptions<BookExtractorOptions> extractorOptions, CanonicalJsonWriter writer, CanonicalJsonLoader loader, EntityFieldFillService fieldFill, IEntityVectorStore entityStore, CanonicalBookLocks locks, ILogger<ProgrammaticExtractionRunner> logger, Action<string>? deleteFile = null)
```

#### Parameters

`tracker` [IIngestionTracker](DndMcpAICsharpFun.Features.Ingestion.Tracking.IIngestionTracker.md)

`client` [IBookExtractorClient](DndMcpAICsharpFun.Features.Ingestion.Programmatic.IBookExtractorClient.md)

`overridesStore` [OverridesStore](DndMcpAICsharpFun.Features.Ingestion.Programmatic.OverridesStore.md)

`ingestion` [IEntityIngestionOrchestrator](DndMcpAICsharpFun.Features.Ingestion.Entities.IEntityIngestionOrchestrator.md)

`registry` [BookSourceRegistry](DndMcpAICsharpFun.Features.Ingestion.FivetoolsIngestion.BookSourceRegistry.md)

`entityOptions` [IOptions](https://learn.microsoft.com/dotnet/api/microsoft.extensions.options.ioptions\-1)<[EntityIngestionOptions](DndMcpAICsharpFun.Features.Ingestion.Entities.EntityIngestionOptions.md)\>

`ingestionOptions` [IOptions](https://learn.microsoft.com/dotnet/api/microsoft.extensions.options.ioptions\-1)<[IngestionOptions](DndMcpAICsharpFun.Infrastructure.Ingestion.IngestionOptions.md)\>

`extractorOptions` [IOptions](https://learn.microsoft.com/dotnet/api/microsoft.extensions.options.ioptions\-1)<[BookExtractorOptions](DndMcpAICsharpFun.Features.Ingestion.Programmatic.BookExtractorOptions.md)\>

`writer` [CanonicalJsonWriter](DndMcpAICsharpFun.Features.Ingestion.EntityExtraction.CanonicalJsonWriter.md)

`loader` [CanonicalJsonLoader](DndMcpAICsharpFun.Features.Entities.CanonicalJsonLoader.md)

`fieldFill` [EntityFieldFillService](DndMcpAICsharpFun.Features.Ingestion.FivetoolsIngestion.EntityFieldFillService.md)

`entityStore` [IEntityVectorStore](DndMcpAICsharpFun.Features.VectorStore.Entities.IEntityVectorStore.md)

`locks` [CanonicalBookLocks](DndMcpAICsharpFun.Features.Ingestion.Programmatic.CanonicalBookLocks.md)

`logger` [ILogger](https://learn.microsoft.com/dotnet/api/microsoft.extensions.logging.ilogger\-1)<[ProgrammaticExtractionRunner](DndMcpAICsharpFun.Features.Ingestion.Programmatic.ProgrammaticExtractionRunner.md)\>

`deleteFile` [Action](https://learn.microsoft.com/dotnet/api/system.action\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>?

## Fields

### <a id="DndMcpAICsharpFun_Features_Ingestion_Programmatic_ProgrammaticExtractionRunner_ChecksMissing"></a> ChecksMissing

Failed check added when the extractor returned an entity with no checks.

```csharp
public const string ChecksMissing = "checks-missing"
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

## Methods

### <a id="DndMcpAICsharpFun_Features_Ingestion_Programmatic_ProgrammaticExtractionRunner_RunAsync_System_Int32_System_Threading_CancellationToken_System_IProgress_DndMcpAICsharpFun_Features_Ingestion_BookJobProgress__"></a> RunAsync\(int, CancellationToken, IProgress<BookJobProgress\>?\)

```csharp
public Task<ProgrammaticRunResult> RunAsync(int bookId, CancellationToken ct, IProgress<BookJobProgress>? progress = null)
```

#### Parameters

`bookId` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

`progress` [IProgress](https://learn.microsoft.com/dotnet/api/system.iprogress\-1)<[BookJobProgress](DndMcpAICsharpFun.Features.Ingestion.BookJobProgress.md)\>?

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[ProgrammaticRunResult](DndMcpAICsharpFun.Features.Ingestion.Programmatic.ProgrammaticRunResult.md)\>

