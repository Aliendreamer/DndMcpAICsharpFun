# <a id="DndMcpAICsharpFun_Features_CharacterAdvice_CitedOption"></a> Class CitedOption

Namespace: [DndMcpAICsharpFun.Features.CharacterAdvice](DndMcpAICsharpFun.Features.CharacterAdvice.md)  
Assembly: DndMcpAICsharpFun.dll  

A real entity offered as a choice — always carries provenance so nothing is invented.

```csharp
public sealed record CitedOption : IEquatable<CitedOption>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[CitedOption](DndMcpAICsharpFun.Features.CharacterAdvice.CitedOption.md)

#### Implements

[IEquatable<CitedOption\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_CharacterAdvice_CitedOption__ctor_System_String_System_String_System_String_System_String_System_Boolean_System_Collections_Generic_IReadOnlyList_DndMcpAICsharpFun_Features_CharacterAdvice_FeatAbility__"></a> CitedOption\(string, string, string, string?, bool, IReadOnlyList<FeatAbility\>?\)

A real entity offered as a choice — always carries provenance so nothing is invented.

```csharp
public CitedOption(string Id, string Name, string Source, string? Prerequisite = null, bool Repeatable = false, IReadOnlyList<FeatAbility>? Abilities = null)
```

#### Parameters

`Id` [string](https://learn.microsoft.com/dotnet/api/system.string)

`Name` [string](https://learn.microsoft.com/dotnet/api/system.string)

`Source` [string](https://learn.microsoft.com/dotnet/api/system.string)

`Prerequisite` [string](https://learn.microsoft.com/dotnet/api/system.string)?

The prerequisite text a feat states (for example "Strength 13 or higher"); null when none.

`Repeatable` [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

The feat can be taken more than once (the canonical <code>repeatable</code> field).

`Abilities` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[FeatAbility](DndMcpAICsharpFun.Features.CharacterAdvice.FeatAbility.md)\>?

The feat's ability alternatives (the non-hidden entries of the canonical <code>ability</code>
field; the player takes exactly one); null when it gives none.

## Properties

### <a id="DndMcpAICsharpFun_Features_CharacterAdvice_CitedOption_Abilities"></a> Abilities

The feat's ability alternatives (the non-hidden entries of the canonical <code>ability</code>
field; the player takes exactly one); null when it gives none.

```csharp
public IReadOnlyList<FeatAbility>? Abilities { get; init; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[FeatAbility](DndMcpAICsharpFun.Features.CharacterAdvice.FeatAbility.md)\>?

### <a id="DndMcpAICsharpFun_Features_CharacterAdvice_CitedOption_Id"></a> Id

```csharp
public string Id { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_CharacterAdvice_CitedOption_Name"></a> Name

```csharp
public string Name { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_CharacterAdvice_CitedOption_Prerequisite"></a> Prerequisite

The prerequisite text a feat states (for example "Strength 13 or higher"); null when none.

```csharp
public string? Prerequisite { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)?

### <a id="DndMcpAICsharpFun_Features_CharacterAdvice_CitedOption_Repeatable"></a> Repeatable

The feat can be taken more than once (the canonical <code>repeatable</code> field).

```csharp
public bool Repeatable { get; init; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_Features_CharacterAdvice_CitedOption_Source"></a> Source

```csharp
public string Source { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

