# <a id="DndMcpAICsharpFun_Domain_IngestionRecord"></a> Class IngestionRecord

Namespace: [DndMcpAICsharpFun.Domain](DndMcpAICsharpFun.Domain.md)  
Assembly: DndMcpAICsharpFun.dll  

```csharp
public sealed class IngestionRecord
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[IngestionRecord](DndMcpAICsharpFun.Domain.IngestionRecord.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Properties

### <a id="DndMcpAICsharpFun_Domain_IngestionRecord_BookType"></a> BookType

```csharp
public BookType BookType { get; set; }
```

#### Property Value

 [BookType](DndMcpAICsharpFun.Domain.BookType.md)

### <a id="DndMcpAICsharpFun_Domain_IngestionRecord_ChunkCount"></a> ChunkCount

```csharp
public int? ChunkCount { get; set; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)?

### <a id="DndMcpAICsharpFun_Domain_IngestionRecord_CreatedAt"></a> CreatedAt

```csharp
public DateTime CreatedAt { get; set; }
```

#### Property Value

 [DateTime](https://learn.microsoft.com/dotnet/api/system.datetime)

### <a id="DndMcpAICsharpFun_Domain_IngestionRecord_DisplayName"></a> DisplayName

```csharp
public string DisplayName { get; set; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Domain_IngestionRecord_EntityCount"></a> EntityCount

```csharp
public int? EntityCount { get; set; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)?

### <a id="DndMcpAICsharpFun_Domain_IngestionRecord_Error"></a> Error

```csharp
public string? Error { get; set; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)?

### <a id="DndMcpAICsharpFun_Domain_IngestionRecord_FileHash"></a> FileHash

```csharp
public string FileHash { get; set; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Domain_IngestionRecord_FileName"></a> FileName

```csharp
public string FileName { get; set; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Domain_IngestionRecord_FilePath"></a> FilePath

```csharp
public string FilePath { get; set; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Domain_IngestionRecord_FivetoolsSourceKey"></a> FivetoolsSourceKey

```csharp
public string? FivetoolsSourceKey { get; set; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)?

### <a id="DndMcpAICsharpFun_Domain_IngestionRecord_Id"></a> Id

```csharp
public int Id { get; set; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Domain_IngestionRecord_IngestedAt"></a> IngestedAt

```csharp
public DateTime? IngestedAt { get; set; }
```

#### Property Value

 [DateTime](https://learn.microsoft.com/dotnet/api/system.datetime)?

### <a id="DndMcpAICsharpFun_Domain_IngestionRecord_IsReadable"></a> IsReadable

Whether readers see this book: not a duplicate, and not one whose only load failed. A loaded book stays visible when a
later reload fails, because the reload leaves what was there.

```csharp
[JsonIgnore]
public bool IsReadable { get; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_Domain_IngestionRecord_LastAction"></a> LastAction

The last admin action that ended on this book, and when/how it ended.

```csharp
public BookAction? LastAction { get; set; }
```

#### Property Value

 [BookAction](DndMcpAICsharpFun.Domain.BookAction.md)?

### <a id="DndMcpAICsharpFun_Domain_IngestionRecord_LastActionAt"></a> LastActionAt

```csharp
public DateTime? LastActionAt { get; set; }
```

#### Property Value

 [DateTime](https://learn.microsoft.com/dotnet/api/system.datetime)?

### <a id="DndMcpAICsharpFun_Domain_IngestionRecord_LastActionMessage"></a> LastActionMessage

```csharp
public string? LastActionMessage { get; set; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)?

### <a id="DndMcpAICsharpFun_Domain_IngestionRecord_LastActionOk"></a> LastActionOk

```csharp
public bool? LastActionOk { get; set; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)?

### <a id="DndMcpAICsharpFun_Domain_IngestionRecord_Status"></a> Status

```csharp
public IngestionStatus Status { get; set; }
```

#### Property Value

 [IngestionStatus](DndMcpAICsharpFun.Domain.IngestionStatus.md)

### <a id="DndMcpAICsharpFun_Domain_IngestionRecord_Version"></a> Version

```csharp
public string Version { get; set; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Domain_IngestionRecord_WaitingAction"></a> WaitingAction

Work queued for this book and not yet started. A value found at startup was lost with the queue.

```csharp
[JsonIgnore]
public BookAction? WaitingAction { get; set; }
```

#### Property Value

 [BookAction](DndMcpAICsharpFun.Domain.BookAction.md)?

