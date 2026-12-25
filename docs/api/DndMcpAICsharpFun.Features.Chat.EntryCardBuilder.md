# <a id="DndMcpAICsharpFun_Features_Chat_EntryCardBuilder"></a> Class EntryCardBuilder

Namespace: [DndMcpAICsharpFun.Features.Chat](DndMcpAICsharpFun.Features.Chat.md)  
Assembly: DndMcpAICsharpFun.dll  

Turns a stored entry into the values a chat card shows. Every value comes from the stored fields; a missing,
empty or unexpectedly shaped one is left out, never guessed. The type-specific parts are in the partial files.

```csharp
public static class EntryCardBuilder
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[EntryCardBuilder](DndMcpAICsharpFun.Features.Chat.EntryCardBuilder.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.MemberwiseClone\(\)](https://learn.microsoft.com/dotnet/api/system.object.memberwiseclone), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Methods

### <a id="DndMcpAICsharpFun_Features_Chat_EntryCardBuilder_Build_DndMcpAICsharpFun_Domain_Entities_EntityEnvelope_"></a> Build\(EntityEnvelope\)

The card for an entry, or null when its type has no card or the entry has nothing to show.

```csharp
public static EntryCard? Build(EntityEnvelope e)
```

#### Parameters

`e` [EntityEnvelope](DndMcpAICsharpFun.Domain.Entities.EntityEnvelope.md)

#### Returns

 [EntryCard](DndMcpAICsharpFun.Features.Chat.EntryCard.md)?

