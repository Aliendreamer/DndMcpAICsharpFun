# <a id="DndMcpAICsharpFun_Features_Retrieval_Entities_SpellSlotDice"></a> Class SpellSlotDice

Namespace: [DndMcpAICsharpFun.Features.Retrieval.Entities](DndMcpAICsharpFun.Features.Retrieval.Entities.md)  
Assembly: DndMcpAICsharpFun.dll  

A spell whose damage or healing grows by a die per slot level reaches the chat with each slot's dice worked out:
the 8B chat model reads "the damage increases by 3d6 for each slot level above 6th" over "10d6 + 40" and answers
a 7th-level Disintegrate with 9d6 more. The line is appended to the served text; the stored text is unchanged.

```csharp
public static class SpellSlotDice
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[SpellSlotDice](DndMcpAICsharpFun.Features.Retrieval.Entities.SpellSlotDice.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.MemberwiseClone\(\)](https://learn.microsoft.com/dotnet/api/system.object.memberwiseclone), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Methods

### <a id="DndMcpAICsharpFun_Features_Retrieval_Entities_SpellSlotDice_Append_System_String_System_String_"></a> Append\(string, string\)

The served <code class="paramref">text</code> (the whole spell or a piece of it) with a "… by slot level" line worked out
from the spell's <code class="paramref">full</code> text; unchanged when the increase or its base roll is not clear.

```csharp
public static string Append(string text, string full)
```

#### Parameters

`text` [string](https://learn.microsoft.com/dotnet/api/system.string)

`full` [string](https://learn.microsoft.com/dotnet/api/system.string)

#### Returns

 [string](https://learn.microsoft.com/dotnet/api/system.string)

