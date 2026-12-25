# <a id="DndMcpAICsharpFun_Features_Admin_CanonicalValidationService"></a> Class CanonicalValidationService

Namespace: [DndMcpAICsharpFun.Features.Admin](DndMcpAICsharpFun.Features.Admin.md)  
Assembly: DndMcpAICsharpFun.dll  

```csharp
public sealed class CanonicalValidationService
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[CanonicalValidationService](DndMcpAICsharpFun.Features.Admin.CanonicalValidationService.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Admin_CanonicalValidationService__ctor_DndMcpAICsharpFun_Features_Entities_CanonicalJsonLoader_DndMcpAICsharpFun_Features_Entities_EntityReferenceResolver_Microsoft_Extensions_Options_IOptions_DndMcpAICsharpFun_Features_Ingestion_EntityExtraction_EntityExtractionOptions__Microsoft_Extensions_Logging_ILogger_DndMcpAICsharpFun_Features_Admin_CanonicalValidationService__DndMcpAICsharpFun_Features_Ingestion_FivetoolsIngestion_FivetoolsCoverageService_"></a> CanonicalValidationService\(CanonicalJsonLoader, EntityReferenceResolver, IOptions<EntityExtractionOptions\>, ILogger<CanonicalValidationService\>, FivetoolsCoverageService\)

```csharp
public CanonicalValidationService(CanonicalJsonLoader loader, EntityReferenceResolver resolver, IOptions<EntityExtractionOptions> options, ILogger<CanonicalValidationService> logger, FivetoolsCoverageService coverageService)
```

#### Parameters

`loader` [CanonicalJsonLoader](DndMcpAICsharpFun.Features.Entities.CanonicalJsonLoader.md)

`resolver` [EntityReferenceResolver](DndMcpAICsharpFun.Features.Entities.EntityReferenceResolver.md)

`options` [IOptions](https://learn.microsoft.com/dotnet/api/microsoft.extensions.options.ioptions\-1)<[EntityExtractionOptions](DndMcpAICsharpFun.Features.Ingestion.EntityExtraction.EntityExtractionOptions.md)\>

`logger` [ILogger](https://learn.microsoft.com/dotnet/api/microsoft.extensions.logging.ilogger\-1)<[CanonicalValidationService](DndMcpAICsharpFun.Features.Admin.CanonicalValidationService.md)\>

`coverageService` [FivetoolsCoverageService](DndMcpAICsharpFun.Features.Ingestion.FivetoolsIngestion.FivetoolsCoverageService.md)

## Methods

### <a id="DndMcpAICsharpFun_Features_Admin_CanonicalValidationService_ValidateAsync_System_Threading_CancellationToken_"></a> ValidateAsync\(CancellationToken\)

```csharp
public Task<CanonicalValidationReport> ValidateAsync(CancellationToken ct)
```

#### Parameters

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[CanonicalValidationReport](DndMcpAICsharpFun.Features.Admin.CanonicalValidationReport.md)\>

