# <a id="DndMcpAICsharpFun_Features_Chat_EditionPinnedTools"></a> Class EditionPinnedTools

Namespace: [DndMcpAICsharpFun.Features.Chat](DndMcpAICsharpFun.Features.Chat.md)  
Assembly: DndMcpAICsharpFun.dll  

Wraps the three search tools so every call carries the chat's edition, whatever the model passed: the chat
decides the edition, not the model.

```csharp
public static class EditionPinnedTools
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[EditionPinnedTools](DndMcpAICsharpFun.Features.Chat.EditionPinnedTools.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.MemberwiseClone\(\)](https://learn.microsoft.com/dotnet/api/system.object.memberwiseclone), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Methods

### <a id="DndMcpAICsharpFun_Features_Chat_EditionPinnedTools_Pin_System_Collections_Generic_IReadOnlyList_Microsoft_Extensions_AI_AITool__DndMcpAICsharpFun_Domain_DndVersion_"></a> Pin\(IReadOnlyList<AITool\>, DndVersion\)

```csharp
public static IReadOnlyList<AITool> Pin(IReadOnlyList<AITool> tools, DndVersion edition)
```

#### Parameters

`tools` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<AITool\>

`edition` [DndVersion](DndMcpAICsharpFun.Domain.DndVersion.md)

#### Returns

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<AITool\>

