# <a id="DndMcpAICsharpFun_CompanionUI_Pages_BuildRowPicks"></a> Class BuildRowPicks

Namespace: [DndMcpAICsharpFun.CompanionUI.Pages](DndMcpAICsharpFun.CompanionUI.Pages.md)  
Assembly: DndMcpAICsharpFun.dll  

Turns the comma-separated "allowed picks" text of a build row into a list and back.

```csharp
public static class BuildRowPicks
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[BuildRowPicks](DndMcpAICsharpFun.CompanionUI.Pages.BuildRowPicks.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.MemberwiseClone\(\)](https://learn.microsoft.com/dotnet/api/system.object.memberwiseclone), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Methods

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_BuildRowPicks_FormatPicks_System_Collections_Generic_IReadOnlyList_System_String__"></a> FormatPicks\(IReadOnlyList<string\>?\)

```csharp
public static string FormatPicks(IReadOnlyList<string>? picks)
```

#### Parameters

`picks` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>?

#### Returns

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_CompanionUI_Pages_BuildRowPicks_ParsePicks_System_String_"></a> ParsePicks\(string?\)

Names in order, trimmed, blanks dropped; null when nothing is left.

```csharp
public static IReadOnlyList<string>? ParsePicks(string? text)
```

#### Parameters

`text` [string](https://learn.microsoft.com/dotnet/api/system.string)?

#### Returns

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>?

