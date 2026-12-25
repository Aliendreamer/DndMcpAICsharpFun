# <a id="DndMcpAICsharpFun_Features_Ingestion_FivetoolsIngestion_ProjectTablesRunner"></a> Class ProjectTablesRunner

Namespace: [DndMcpAICsharpFun.Features.Ingestion.FivetoolsIngestion](DndMcpAICsharpFun.Features.Ingestion.FivetoolsIngestion.md)  
Assembly: DndMcpAICsharpFun.dll  

Loads a book's canonical JSON, replaces its <code>tables[]</code> wholesale from the local 5etools
data (official books only — identified by a non-empty `SourceBook`),
composing the generic 5etools table projection with the normalized resolution artifacts from
`DraconicAncestryResolutionProjector` (which cedes its owned table ids from the generic
projection and authors the corresponding <code>choiceSets[]</code>), writes it back, then reloads it as a
round-trip proof (the loader throws on duplicate table ids or unresolved choiceset table references).
Homebrew books (no source key) are left untouched.

```csharp
public static class ProjectTablesRunner
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[ProjectTablesRunner](DndMcpAICsharpFun.Features.Ingestion.FivetoolsIngestion.ProjectTablesRunner.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.MemberwiseClone\(\)](https://learn.microsoft.com/dotnet/api/system.object.memberwiseclone), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Methods

### <a id="DndMcpAICsharpFun_Features_Ingestion_FivetoolsIngestion_ProjectTablesRunner_RunOneAsync_System_String_System_String_DndMcpAICsharpFun_Features_Entities_CanonicalJsonLoader_DndMcpAICsharpFun_Features_Ingestion_EntityExtraction_CanonicalJsonWriter_System_Threading_CancellationToken_"></a> RunOneAsync\(string, string, CanonicalJsonLoader, CanonicalJsonWriter, CancellationToken\)

```csharp
public static Task<ProjectResult> RunOneAsync(string canonicalPath, string fivetoolsDir, CanonicalJsonLoader loader, CanonicalJsonWriter writer, CancellationToken ct)
```

#### Parameters

`canonicalPath` [string](https://learn.microsoft.com/dotnet/api/system.string)

`fivetoolsDir` [string](https://learn.microsoft.com/dotnet/api/system.string)

`loader` [CanonicalJsonLoader](DndMcpAICsharpFun.Features.Entities.CanonicalJsonLoader.md)

`writer` [CanonicalJsonWriter](DndMcpAICsharpFun.Features.Ingestion.EntityExtraction.CanonicalJsonWriter.md)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[ProjectResult](DndMcpAICsharpFun.Features.Ingestion.FivetoolsIngestion.ProjectResult.md)\>

