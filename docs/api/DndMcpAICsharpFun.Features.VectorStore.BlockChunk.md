# <a id="DndMcpAICsharpFun_Features_VectorStore_BlockChunk"></a> Class BlockChunk

Namespace: [DndMcpAICsharpFun.Features.VectorStore](DndMcpAICsharpFun.Features.VectorStore.md)  
Assembly: DndMcpAICsharpFun.dll  

```csharp
public sealed record BlockChunk : IEquatable<BlockChunk>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[BlockChunk](DndMcpAICsharpFun.Features.VectorStore.BlockChunk.md)

#### Implements

[IEquatable<BlockChunk\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_VectorStore_BlockChunk__ctor_System_String_DndMcpAICsharpFun_Features_VectorStore_BlockMetadata_"></a> BlockChunk\(string, BlockMetadata\)

```csharp
public BlockChunk(string Text, BlockMetadata Metadata)
```

#### Parameters

`Text` [string](https://learn.microsoft.com/dotnet/api/system.string)

`Metadata` [BlockMetadata](DndMcpAICsharpFun.Features.VectorStore.BlockMetadata.md)

## Properties

### <a id="DndMcpAICsharpFun_Features_VectorStore_BlockChunk_Metadata"></a> Metadata

```csharp
public BlockMetadata Metadata { get; init; }
```

#### Property Value

 [BlockMetadata](DndMcpAICsharpFun.Features.VectorStore.BlockMetadata.md)

### <a id="DndMcpAICsharpFun_Features_VectorStore_BlockChunk_Text"></a> Text

```csharp
public string Text { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

