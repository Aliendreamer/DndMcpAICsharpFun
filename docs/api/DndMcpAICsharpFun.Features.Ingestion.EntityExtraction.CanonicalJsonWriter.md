# <a id="DndMcpAICsharpFun_Features_Ingestion_EntityExtraction_CanonicalJsonWriter"></a> Class CanonicalJsonWriter

Namespace: [DndMcpAICsharpFun.Features.Ingestion.EntityExtraction](DndMcpAICsharpFun.Features.Ingestion.EntityExtraction.md)  
Assembly: DndMcpAICsharpFun.dll  

```csharp
public sealed class CanonicalJsonWriter
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[CanonicalJsonWriter](DndMcpAICsharpFun.Features.Ingestion.EntityExtraction.CanonicalJsonWriter.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Methods

### <a id="DndMcpAICsharpFun_Features_Ingestion_EntityExtraction_CanonicalJsonWriter_PatchEntityAsync_System_String_System_String_System_String_System_Nullable_System_Text_Json_JsonElement__DndMcpAICsharpFun_Features_Entities_CanonicalJsonLoader_System_Threading_CancellationToken_"></a> PatchEntityAsync\(string, string, string?, JsonElement?, CanonicalJsonLoader, CancellationToken\)

Loads the canonical file at <code class="paramref">path</code>, mutates the entity with
<code class="paramref">entityId</code> (clear <code>NeedsReview</code>; optionally set
<code class="paramref">name</code> and shallow-merge <code class="paramref">fieldsToMerge</code> keys),
then writes the file back atomically.  Uses a per-path lock to serialise concurrent
writes on the same book.

```csharp
public ValueTask<bool> PatchEntityAsync(string path, string entityId, string? name, JsonElement? fieldsToMerge, CanonicalJsonLoader loader, CancellationToken ct)
```

#### Parameters

`path` [string](https://learn.microsoft.com/dotnet/api/system.string)

Absolute or relative path to the canonical JSON file.

`entityId` [string](https://learn.microsoft.com/dotnet/api/system.string)

The entity <code>id</code> to mutate.

`name` [string](https://learn.microsoft.com/dotnet/api/system.string)?

When non-null, replaces the entity name (id is kept stable — v1 limitation).

`fieldsToMerge` [JsonElement](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement)?

When non-null, the top-level keys of this `JsonElement` are
shallow-merged into the entity's existing <code>fields</code> object (provided keys win).

`loader` [CanonicalJsonLoader](DndMcpAICsharpFun.Features.Entities.CanonicalJsonLoader.md)

The `CanonicalJsonLoader` used to load (and validate) the file before mutation.

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

Cancellation token.

#### Returns

 [ValueTask](https://learn.microsoft.com/dotnet/api/system.threading.tasks.valuetask\-1)<[bool](https://learn.microsoft.com/dotnet/api/system.boolean)\>

<code>true</code> when the entity was found and written; <code>false</code> when the id is absent
from the file (caller should treat this as not-found).

### <a id="DndMcpAICsharpFun_Features_Ingestion_EntityExtraction_CanonicalJsonWriter_WriteAsync_System_String_DndMcpAICsharpFun_Domain_Entities_CanonicalJsonFile_System_Threading_CancellationToken_"></a> WriteAsync\(string, CanonicalJsonFile, CancellationToken\)

```csharp
public ValueTask WriteAsync(string path, CanonicalJsonFile file, CancellationToken ct)
```

#### Parameters

`path` [string](https://learn.microsoft.com/dotnet/api/system.string)

`file` [CanonicalJsonFile](DndMcpAICsharpFun.Domain.Entities.CanonicalJsonFile.md)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [ValueTask](https://learn.microsoft.com/dotnet/api/system.threading.tasks.valuetask)

