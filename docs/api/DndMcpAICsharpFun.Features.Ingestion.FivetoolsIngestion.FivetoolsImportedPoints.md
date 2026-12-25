# <a id="DndMcpAICsharpFun_Features_Ingestion_FivetoolsIngestion_FivetoolsImportedPoints"></a> Class FivetoolsImportedPoints

Namespace: [DndMcpAICsharpFun.Features.Ingestion.FivetoolsIngestion](DndMcpAICsharpFun.Features.Ingestion.FivetoolsIngestion.md)  
Assembly: DndMcpAICsharpFun.dll  

Points written by <code>POST /admin/5etools/import</code> carry the file hash <code>5etools:&lt;SOURCEKEY&gt;</code>.
Once a book is extracted programmatically those points are stale 5etools data and must go.

```csharp
public static class FivetoolsImportedPoints
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[FivetoolsImportedPoints](DndMcpAICsharpFun.Features.Ingestion.FivetoolsIngestion.FivetoolsImportedPoints.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.MemberwiseClone\(\)](https://learn.microsoft.com/dotnet/api/system.object.memberwiseclone), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Methods

### <a id="DndMcpAICsharpFun_Features_Ingestion_FivetoolsIngestion_FivetoolsImportedPoints_FileHash_System_String_"></a> FileHash\(string\)

```csharp
public static string FileHash(string sourceKey)
```

#### Parameters

`sourceKey` [string](https://learn.microsoft.com/dotnet/api/system.string)

#### Returns

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_Ingestion_FivetoolsIngestion_FivetoolsImportedPoints_PurgeAsync_DndMcpAICsharpFun_Features_VectorStore_Entities_IEntityVectorStore_System_String_System_Threading_CancellationToken_"></a> PurgeAsync\(IEntityVectorStore, string, CancellationToken\)

Deletes every <code>dnd_entities</code> point a 5etools import wrote for <code class="paramref">sourceKey</code>.

```csharp
public static Task PurgeAsync(IEntityVectorStore store, string sourceKey, CancellationToken ct)
```

#### Parameters

`store` [IEntityVectorStore](DndMcpAICsharpFun.Features.VectorStore.Entities.IEntityVectorStore.md)

`sourceKey` [string](https://learn.microsoft.com/dotnet/api/system.string)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task)

