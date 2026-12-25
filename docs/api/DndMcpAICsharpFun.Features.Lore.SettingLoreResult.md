# <a id="DndMcpAICsharpFun_Features_Lore_SettingLoreResult"></a> Class SettingLoreResult

Namespace: [DndMcpAICsharpFun.Features.Lore](DndMcpAICsharpFun.Features.Lore.md)  
Assembly: DndMcpAICsharpFun.dll  

```csharp
public sealed record SettingLoreResult : IEquatable<SettingLoreResult>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[SettingLoreResult](DndMcpAICsharpFun.Features.Lore.SettingLoreResult.md)

#### Implements

[IEquatable<SettingLoreResult\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Lore_SettingLoreResult__ctor_System_String_System_Collections_Generic_IReadOnlyList_System_String__System_Collections_Generic_IReadOnlyList_DndMcpAICsharpFun_Features_Lore_CitedPassage__"></a> SettingLoreResult\(string?, IReadOnlyList<string\>, IReadOnlyList<CitedPassage\>\)

```csharp
public SettingLoreResult(string? Setting, IReadOnlyList<string> ScopedBooks, IReadOnlyList<CitedPassage> Passages)
```

#### Parameters

`Setting` [string](https://learn.microsoft.com/dotnet/api/system.string)?

`ScopedBooks` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>

`Passages` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[CitedPassage](DndMcpAICsharpFun.Features.Lore.CitedPassage.md)\>

## Properties

### <a id="DndMcpAICsharpFun_Features_Lore_SettingLoreResult_Passages"></a> Passages

```csharp
public IReadOnlyList<CitedPassage> Passages { get; init; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[CitedPassage](DndMcpAICsharpFun.Features.Lore.CitedPassage.md)\>

### <a id="DndMcpAICsharpFun_Features_Lore_SettingLoreResult_ScopedBooks"></a> ScopedBooks

```csharp
public IReadOnlyList<string> ScopedBooks { get; init; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>

### <a id="DndMcpAICsharpFun_Features_Lore_SettingLoreResult_Setting"></a> Setting

```csharp
public string? Setting { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)?

