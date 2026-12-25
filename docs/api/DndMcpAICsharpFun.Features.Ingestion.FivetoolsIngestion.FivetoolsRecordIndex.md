# <a id="DndMcpAICsharpFun_Features_Ingestion_FivetoolsIngestion_FivetoolsRecordIndex"></a> Class FivetoolsRecordIndex

Namespace: [DndMcpAICsharpFun.Features.Ingestion.FivetoolsIngestion](DndMcpAICsharpFun.Features.Ingestion.FivetoolsIngestion.md)  
Assembly: DndMcpAICsharpFun.dll  

Builds a read-only in-memory index of id → `EntityEnvelope` from the local
5etools source files.  This is used at entity-ingest time to enrich canonical LLM-extracted
entities with clean 5etools structured data (SRD flags, scalars, keywords, clean names) via
<code>EntityMerger</code> — it does NOT touch Qdrant.

If the 5etools directory is absent the index is empty and callers should proceed unenriched.

```csharp
public static class FivetoolsRecordIndex
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[FivetoolsRecordIndex](DndMcpAICsharpFun.Features.Ingestion.FivetoolsIngestion.FivetoolsRecordIndex.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.MemberwiseClone\(\)](https://learn.microsoft.com/dotnet/api/system.object.memberwiseclone), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Methods

### <a id="DndMcpAICsharpFun_Features_Ingestion_FivetoolsIngestion_FivetoolsRecordIndex_BuildAsync_System_String_System_Collections_Generic_IReadOnlyCollection_System_String__System_Threading_CancellationToken_"></a> BuildAsync\(string?, IReadOnlyCollection<string\>?, CancellationToken\)

Builds the index from the given <code class="paramref">fivetoolsBaseDir</code> (defaults to "5etools").

```csharp
public static Task<IReadOnlyDictionary<string, EntityEnvelope>> BuildAsync(string? fivetoolsBaseDir = null, IReadOnlyCollection<string>? sourceKeyFilter = null, CancellationToken ct = default)
```

#### Parameters

`fivetoolsBaseDir` [string](https://learn.microsoft.com/dotnet/api/system.string)?

Root directory of the local 5etools data checkout.

`sourceKeyFilter` [IReadOnlyCollection](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlycollection\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>?

Optional set of 5etools source keys (e.g. "PHB", "TCE") to restrict which records are
loaded.  An entity record is included only when its source key matches one of the filter
values (case-insensitive).  Pass <a href="https://learn.microsoft.com/dotnet/csharp/language-reference/keywords/null">null</a> to include all sources.

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

Cancellation token.

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[IReadOnlyDictionary](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary\-2)<[string](https://learn.microsoft.com/dotnet/api/system.string), [EntityEnvelope](DndMcpAICsharpFun.Domain.Entities.EntityEnvelope.md)\>\>

