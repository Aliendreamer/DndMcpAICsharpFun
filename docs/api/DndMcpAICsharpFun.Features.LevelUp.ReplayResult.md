# <a id="DndMcpAICsharpFun_Features_LevelUp_ReplayResult"></a> Class ReplayResult

Namespace: [DndMcpAICsharpFun.Features.LevelUp](DndMcpAICsharpFun.Features.LevelUp.md)  
Assembly: DndMcpAICsharpFun.dll  

The sheet rebuilt from its level history, plus what could not be applied.

```csharp
public sealed record ReplayResult : IEquatable<ReplayResult>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[ReplayResult](DndMcpAICsharpFun.Features.LevelUp.ReplayResult.md)

#### Implements

[IEquatable<ReplayResult\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_LevelUp_ReplayResult__ctor_DndMcpAICsharpFun_Domain_CharacterSheet_System_Collections_Generic_IReadOnlyList_DndMcpAICsharpFun_Features_LevelUp_DroppedChoice__System_Collections_Generic_IReadOnlyList_DndMcpAICsharpFun_Features_LevelUp_PendingChoice__System_Collections_Generic_IReadOnlyList_System_String__"></a> ReplayResult\(CharacterSheet, IReadOnlyList<DroppedChoice\>, IReadOnlyList<PendingChoice\>, IReadOnlyList<string\>\)

The sheet rebuilt from its level history, plus what could not be applied.

```csharp
public ReplayResult(CharacterSheet Sheet, IReadOnlyList<DroppedChoice> Dropped, IReadOnlyList<PendingChoice> Pending, IReadOnlyList<string> Warnings)
```

#### Parameters

`Sheet` [CharacterSheet](DndMcpAICsharpFun.Domain.CharacterSheet.md)

`Dropped` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[DroppedChoice](DndMcpAICsharpFun.Features.LevelUp.DroppedChoice.md)\>

`Pending` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[PendingChoice](DndMcpAICsharpFun.Features.LevelUp.PendingChoice.md)\>

`Warnings` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>

## Properties

### <a id="DndMcpAICsharpFun_Features_LevelUp_ReplayResult_Dropped"></a> Dropped

```csharp
public IReadOnlyList<DroppedChoice> Dropped { get; init; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[DroppedChoice](DndMcpAICsharpFun.Features.LevelUp.DroppedChoice.md)\>

### <a id="DndMcpAICsharpFun_Features_LevelUp_ReplayResult_MissingClasses"></a> MissingClasses

Classes of recorded steps that are not on file: their levels are missing from the sheet, so it must
not be saved.

```csharp
public IReadOnlyList<string> MissingClasses { get; init; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>

### <a id="DndMcpAICsharpFun_Features_LevelUp_ReplayResult_Pending"></a> Pending

```csharp
public IReadOnlyList<PendingChoice> Pending { get; init; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[PendingChoice](DndMcpAICsharpFun.Features.LevelUp.PendingChoice.md)\>

### <a id="DndMcpAICsharpFun_Features_LevelUp_ReplayResult_Sheet"></a> Sheet

```csharp
public CharacterSheet Sheet { get; init; }
```

#### Property Value

 [CharacterSheet](DndMcpAICsharpFun.Domain.CharacterSheet.md)

### <a id="DndMcpAICsharpFun_Features_LevelUp_ReplayResult_Warnings"></a> Warnings

```csharp
public IReadOnlyList<string> Warnings { get; init; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>

