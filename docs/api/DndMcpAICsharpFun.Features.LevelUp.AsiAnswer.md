# <a id="DndMcpAICsharpFun_Features_LevelUp_AsiAnswer"></a> Class AsiAnswer

Namespace: [DndMcpAICsharpFun.Features.LevelUp](DndMcpAICsharpFun.Features.LevelUp.md)  
Assembly: DndMcpAICsharpFun.dll  

Turns the filled-in fields into the stored answer the level-up engine reads.

```csharp
public static class AsiAnswer
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[AsiAnswer](DndMcpAICsharpFun.Features.LevelUp.AsiAnswer.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.MemberwiseClone\(\)](https://learn.microsoft.com/dotnet/api/system.object.memberwiseclone), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Methods

### <a id="DndMcpAICsharpFun_Features_LevelUp_AsiAnswer_Of_System_String_DndMcpAICsharpFun_Features_LevelUp_AsiFields_System_Collections_Generic_IReadOnlyList_DndMcpAICsharpFun_Features_CharacterAdvice_CitedOption__"></a> Of\(string, AsiFields, IReadOnlyList<CitedOption\>\)

The answer, or null while something is still missing.

```csharp
public static string? Of(string key, AsiFields fields, IReadOnlyList<CitedOption> options)
```

#### Parameters

`key` [string](https://learn.microsoft.com/dotnet/api/system.string)

The choice's key: an Epic Boon is stored without the feat prefix.

`fields` [AsiFields](DndMcpAICsharpFun.Features.LevelUp.AsiFields.md)

`options` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[CitedOption](DndMcpAICsharpFun.Features.CharacterAdvice.CitedOption.md)\>

#### Returns

 [string](https://learn.microsoft.com/dotnet/api/system.string)?

