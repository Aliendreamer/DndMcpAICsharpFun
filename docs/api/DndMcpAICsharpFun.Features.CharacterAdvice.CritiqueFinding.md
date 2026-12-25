# <a id="DndMcpAICsharpFun_Features_CharacterAdvice_CritiqueFinding"></a> Class CritiqueFinding

Namespace: [DndMcpAICsharpFun.Features.CharacterAdvice](DndMcpAICsharpFun.Features.CharacterAdvice.md)  
Assembly: DndMcpAICsharpFun.dll  

One grounded observation about the build, anchored to a concrete sheet fact and, where
relevant, a real cited rule (Cite). The assistant frames these into a critique — it does not judge.

```csharp
public sealed record CritiqueFinding : IEquatable<CritiqueFinding>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[CritiqueFinding](DndMcpAICsharpFun.Features.CharacterAdvice.CritiqueFinding.md)

#### Implements

[IEquatable<CritiqueFinding\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_CharacterAdvice_CritiqueFinding__ctor_DndMcpAICsharpFun_Features_CharacterAdvice_CritiqueKind_System_String_DndMcpAICsharpFun_Features_CharacterAdvice_CitedOption_"></a> CritiqueFinding\(CritiqueKind, string, CitedOption?\)

One grounded observation about the build, anchored to a concrete sheet fact and, where
relevant, a real cited rule (Cite). The assistant frames these into a critique — it does not judge.

```csharp
public CritiqueFinding(CritiqueKind Kind, string Observation, CitedOption? Cite)
```

#### Parameters

`Kind` [CritiqueKind](DndMcpAICsharpFun.Features.CharacterAdvice.CritiqueKind.md)

`Observation` [string](https://learn.microsoft.com/dotnet/api/system.string)

`Cite` [CitedOption](DndMcpAICsharpFun.Features.CharacterAdvice.CitedOption.md)?

## Properties

### <a id="DndMcpAICsharpFun_Features_CharacterAdvice_CritiqueFinding_Cite"></a> Cite

```csharp
public CitedOption? Cite { get; init; }
```

#### Property Value

 [CitedOption](DndMcpAICsharpFun.Features.CharacterAdvice.CitedOption.md)?

### <a id="DndMcpAICsharpFun_Features_CharacterAdvice_CritiqueFinding_Kind"></a> Kind

```csharp
public CritiqueKind Kind { get; init; }
```

#### Property Value

 [CritiqueKind](DndMcpAICsharpFun.Features.CharacterAdvice.CritiqueKind.md)

### <a id="DndMcpAICsharpFun_Features_CharacterAdvice_CritiqueFinding_Observation"></a> Observation

```csharp
public string Observation { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

