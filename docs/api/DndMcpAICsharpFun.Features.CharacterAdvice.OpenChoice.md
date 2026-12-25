# <a id="DndMcpAICsharpFun_Features_CharacterAdvice_OpenChoice"></a> Class OpenChoice

Namespace: [DndMcpAICsharpFun.Features.CharacterAdvice](DndMcpAICsharpFun.Features.CharacterAdvice.md)  
Assembly: DndMcpAICsharpFun.dll  

An open decision the level unlocks, plus its real cited options. For ClassSpecific
(invocations/metamagic/etc.) Options may be empty — the choice is surfaced, not optimized.

```csharp
public sealed record OpenChoice : IEquatable<OpenChoice>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[OpenChoice](DndMcpAICsharpFun.Features.CharacterAdvice.OpenChoice.md)

#### Implements

[IEquatable<OpenChoice\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_CharacterAdvice_OpenChoice__ctor_DndMcpAICsharpFun_Features_CharacterAdvice_OpenChoiceKind_System_String_System_Collections_Generic_IReadOnlyList_DndMcpAICsharpFun_Features_CharacterAdvice_CitedOption__System_String_"></a> OpenChoice\(OpenChoiceKind, string, IReadOnlyList<CitedOption\>, string?\)

An open decision the level unlocks, plus its real cited options. For ClassSpecific
(invocations/metamagic/etc.) Options may be empty — the choice is surfaced, not optimized.

```csharp
public OpenChoice(OpenChoiceKind Kind, string Label, IReadOnlyList<CitedOption> Options, string? Key = null)
```

#### Parameters

`Kind` [OpenChoiceKind](DndMcpAICsharpFun.Features.CharacterAdvice.OpenChoiceKind.md)

`Label` [string](https://learn.microsoft.com/dotnet/api/system.string)

`Options` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[CitedOption](DndMcpAICsharpFun.Features.CharacterAdvice.CitedOption.md)\>

`Key` [string](https://learn.microsoft.com/dotnet/api/system.string)?

## Properties

### <a id="DndMcpAICsharpFun_Features_CharacterAdvice_OpenChoice_Key"></a> Key

```csharp
[JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
public string? Key { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)?

### <a id="DndMcpAICsharpFun_Features_CharacterAdvice_OpenChoice_Kind"></a> Kind

```csharp
public OpenChoiceKind Kind { get; init; }
```

#### Property Value

 [OpenChoiceKind](DndMcpAICsharpFun.Features.CharacterAdvice.OpenChoiceKind.md)

### <a id="DndMcpAICsharpFun_Features_CharacterAdvice_OpenChoice_Label"></a> Label

```csharp
public string Label { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_CharacterAdvice_OpenChoice_Options"></a> Options

```csharp
public IReadOnlyList<CitedOption> Options { get; init; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[CitedOption](DndMcpAICsharpFun.Features.CharacterAdvice.CitedOption.md)\>

