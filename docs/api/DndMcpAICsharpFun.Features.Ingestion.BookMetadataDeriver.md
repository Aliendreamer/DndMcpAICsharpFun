# <a id="DndMcpAICsharpFun_Features_Ingestion_BookMetadataDeriver"></a> Class BookMetadataDeriver

Namespace: [DndMcpAICsharpFun.Features.Ingestion](DndMcpAICsharpFun.Features.Ingestion.md)  
Assembly: DndMcpAICsharpFun.dll  

Single source of truth for a book's canonical SourceBook / Edition (shared by the LLM and programmatic pipelines).

```csharp
public static class BookMetadataDeriver
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[BookMetadataDeriver](DndMcpAICsharpFun.Features.Ingestion.BookMetadataDeriver.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.MemberwiseClone\(\)](https://learn.microsoft.com/dotnet/api/system.object.memberwiseclone), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Methods

### <a id="DndMcpAICsharpFun_Features_Ingestion_BookMetadataDeriver_Derive_DndMcpAICsharpFun_Domain_IngestionRecord_DndMcpAICsharpFun_Features_Ingestion_FivetoolsIngestion_BookSourceRegistry_"></a> Derive\(IngestionRecord, BookSourceRegistry\)

```csharp
public static (string SourceBook, string Edition) Derive(IngestionRecord record, BookSourceRegistry registry)
```

#### Parameters

`record` [IngestionRecord](DndMcpAICsharpFun.Domain.IngestionRecord.md)

`registry` [BookSourceRegistry](DndMcpAICsharpFun.Features.Ingestion.FivetoolsIngestion.BookSourceRegistry.md)

#### Returns

 \([string](https://learn.microsoft.com/dotnet/api/system.string) [SourceBook](https://learn.microsoft.com/dotnet/api/system.valuetuple\-system.string,system.string\-.sourcebook), [string](https://learn.microsoft.com/dotnet/api/system.string) [Edition](https://learn.microsoft.com/dotnet/api/system.valuetuple\-system.string,system.string\-.edition)\)

