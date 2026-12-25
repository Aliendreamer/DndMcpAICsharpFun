# <a id="DndMcpAICsharpFun_Features_Admin_Review_ReviewReindexQueue"></a> Class ReviewReindexQueue

Namespace: [DndMcpAICsharpFun.Features.Admin.Review](DndMcpAICsharpFun.Features.Admin.Review.md)  
Assembly: DndMcpAICsharpFun.dll  

Review saves and approvals write the canonical file and return at once; re-indexing the entity into
dnd_entities (an embedding call that waits on Ollama loading its model, ~7 s) runs here in the background.

```csharp
public sealed class ReviewReindexQueue
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[ReviewReindexQueue](DndMcpAICsharpFun.Features.Admin.Review.ReviewReindexQueue.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Methods

### <a id="DndMcpAICsharpFun_Features_Admin_Review_ReviewReindexQueue_Enqueue_DndMcpAICsharpFun_Features_Admin_Review_ReviewReindexJob_"></a> Enqueue\(ReviewReindexJob\)

```csharp
public void Enqueue(ReviewReindexJob job)
```

#### Parameters

`job` [ReviewReindexJob](DndMcpAICsharpFun.Features.Admin.Review.ReviewReindexJob.md)

