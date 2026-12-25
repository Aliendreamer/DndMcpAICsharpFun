# <a id="DndMcpAICsharpFun_Features_CharacterAdvice_SpellAccess"></a> Class SpellAccess

Namespace: [DndMcpAICsharpFun.Features.CharacterAdvice](DndMcpAICsharpFun.Features.CharacterAdvice.md)  
Assembly: DndMcpAICsharpFun.dll  

SpellList null and HighestLevel 0 = learns no spells.

```csharp
public sealed record SpellAccess : IEquatable<SpellAccess>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[SpellAccess](DndMcpAICsharpFun.Features.CharacterAdvice.SpellAccess.md)

#### Implements

[IEquatable<SpellAccess\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_CharacterAdvice_SpellAccess__ctor_System_String_System_Int32_"></a> SpellAccess\(string?, int\)

SpellList null and HighestLevel 0 = learns no spells.

```csharp
public SpellAccess(string? SpellList, int HighestLevel)
```

#### Parameters

`SpellList` [string](https://learn.microsoft.com/dotnet/api/system.string)?

`HighestLevel` [int](https://learn.microsoft.com/dotnet/api/system.int32)

## Properties

### <a id="DndMcpAICsharpFun_Features_CharacterAdvice_SpellAccess_HighestLevel"></a> HighestLevel

```csharp
public int HighestLevel { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Features_CharacterAdvice_SpellAccess_SpellList"></a> SpellList

```csharp
public string? SpellList { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)?

## Methods

### <a id="DndMcpAICsharpFun_Features_CharacterAdvice_SpellAccess_For_DndMcpAICsharpFun_Domain_ClassLevel_DndMcpAICsharpFun_Domain_DndVersion_"></a> For\(ClassLevel, DndVersion\)

Which class's spell list this class level learns from, and the highest spell level that class
level alone can learn: Warlock by pact slot level, third casters by their own slots with the Wizard list,
other casters by their own slots, non-casters none.

```csharp
public static SpellAccess For(ClassLevel c, DndVersion edition)
```

#### Parameters

`c` [ClassLevel](DndMcpAICsharpFun.Domain.ClassLevel.md)

`edition` [DndVersion](DndMcpAICsharpFun.Domain.DndVersion.md)

#### Returns

 [SpellAccess](DndMcpAICsharpFun.Features.CharacterAdvice.SpellAccess.md)

