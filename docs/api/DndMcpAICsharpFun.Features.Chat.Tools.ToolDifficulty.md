# <a id="DndMcpAICsharpFun_Features_Chat_Tools_ToolDifficulty"></a> Class ToolDifficulty

Namespace: [DndMcpAICsharpFun.Features.Chat.Tools](DndMcpAICsharpFun.Features.Chat.Tools.md)  
Assembly: DndMcpAICsharpFun.dll  

```csharp
public static class ToolDifficulty
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[ToolDifficulty](DndMcpAICsharpFun.Features.Chat.Tools.ToolDifficulty.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.MemberwiseClone\(\)](https://learn.microsoft.com/dotnet/api/system.object.memberwiseclone), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Methods

### <a id="DndMcpAICsharpFun_Features_Chat_Tools_ToolDifficulty_Parse_System_String_"></a> Parse\(string?\)

Parses a caller-supplied difficulty string (case-insensitive) into a `Difficulty`.
Defaults to `Medium` for anything unrecognized, since build_encounter
requires some target and "Medium" is the least surprising default.

```csharp
public static Difficulty Parse(string? text)
```

#### Parameters

`text` [string](https://learn.microsoft.com/dotnet/api/system.string)?

#### Returns

 [Difficulty](DndMcpAICsharpFun.Features.Encounters.Difficulty.md)

