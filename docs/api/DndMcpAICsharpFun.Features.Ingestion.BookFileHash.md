# <a id="DndMcpAICsharpFun_Features_Ingestion_BookFileHash"></a> Class BookFileHash

Namespace: [DndMcpAICsharpFun.Features.Ingestion](DndMcpAICsharpFun.Features.Ingestion.md)  
Assembly: DndMcpAICsharpFun.dll  

The hash a book's file is known by (<code>IngestionRecord.FileHash</code>): SHA-256 in lower-case hex.

```csharp
public static class BookFileHash
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[BookFileHash](DndMcpAICsharpFun.Features.Ingestion.BookFileHash.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.MemberwiseClone\(\)](https://learn.microsoft.com/dotnet/api/system.object.memberwiseclone), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Methods

### <a id="DndMcpAICsharpFun_Features_Ingestion_BookFileHash_OfAsync_System_String_System_Threading_CancellationToken_"></a> OfAsync\(string, CancellationToken\)

```csharp
public static Task<string> OfAsync(string filePath, CancellationToken ct)
```

#### Parameters

`filePath` [string](https://learn.microsoft.com/dotnet/api/system.string)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>

