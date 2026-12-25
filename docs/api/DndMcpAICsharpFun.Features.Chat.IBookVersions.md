# <a id="DndMcpAICsharpFun_Features_Chat_IBookVersions"></a> Interface IBookVersions

Namespace: [DndMcpAICsharpFun.Features.Chat](DndMcpAICsharpFun.Features.Chat.md)  
Assembly: DndMcpAICsharpFun.dll  

The books that hold a named thing in versions that differ.

```csharp
public interface IBookVersions
```

## Methods

### <a id="DndMcpAICsharpFun_Features_Chat_IBookVersions_FindAsync_System_String_System_Threading_CancellationToken_"></a> FindAsync\(string, CancellationToken\)

One version per book for the first named thing the question names that several books print
differently; empty when there is none.

```csharp
Task<IReadOnlyList<EntityVersion>> FindAsync(string question, CancellationToken ct)
```

#### Parameters

`question` [string](https://learn.microsoft.com/dotnet/api/system.string)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[EntityVersion](DndMcpAICsharpFun.Features.Chat.EntityVersion.md)\>\>

