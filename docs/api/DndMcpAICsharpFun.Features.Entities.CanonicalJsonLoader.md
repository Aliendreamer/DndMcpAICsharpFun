# <a id="DndMcpAICsharpFun_Features_Entities_CanonicalJsonLoader"></a> Class CanonicalJsonLoader

Namespace: [DndMcpAICsharpFun.Features.Entities](DndMcpAICsharpFun.Features.Entities.md)  
Assembly: DndMcpAICsharpFun.dll  

```csharp
public sealed class CanonicalJsonLoader
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[CanonicalJsonLoader](DndMcpAICsharpFun.Features.Entities.CanonicalJsonLoader.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Methods

### <a id="DndMcpAICsharpFun_Features_Entities_CanonicalJsonLoader_DeserialiseFields__1_DndMcpAICsharpFun_Domain_Entities_EntityEnvelope_"></a> DeserialiseFields<TFields\>\(EntityEnvelope\)

```csharp
public TFields DeserialiseFields<TFields>(EntityEnvelope envelope)
```

#### Parameters

`envelope` [EntityEnvelope](DndMcpAICsharpFun.Domain.Entities.EntityEnvelope.md)

#### Returns

 TFields

#### Type Parameters

`TFields` 

### <a id="DndMcpAICsharpFun_Features_Entities_CanonicalJsonLoader_Invalidate_System_String_"></a> Invalidate\(string\)

Evicts the cache entry for <code class="paramref">path</code>, if any, forcing the next
`LoadAsync` call for that path to re-read from disk. Call this after writing to
<code class="paramref">path</code> — read-after-write consistency must not depend on the filesystem's
mtime granularity (see class remarks).

```csharp
public static void Invalidate(string path)
```

#### Parameters

`path` [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_Entities_CanonicalJsonLoader_LoadAsync_System_String_System_Threading_CancellationToken_"></a> LoadAsync\(string, CancellationToken\)

```csharp
public Task<CanonicalJsonFile> LoadAsync(string path, CancellationToken ct)
```

#### Parameters

`path` [string](https://learn.microsoft.com/dotnet/api/system.string)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[CanonicalJsonFile](DndMcpAICsharpFun.Domain.Entities.CanonicalJsonFile.md)\>

