# <a id="DndMcpAICsharpFun_Features_CharacterAdvice_AdvancementCandidate"></a> Class AdvancementCandidate

Namespace: [DndMcpAICsharpFun.Features.CharacterAdvice](DndMcpAICsharpFun.Features.CharacterAdvice.md)  
Assembly: DndMcpAICsharpFun.dll  

One way to advance: an existing class (+1) or a new-class dip (level 1).

```csharp
public sealed record AdvancementCandidate : IEquatable<AdvancementCandidate>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[AdvancementCandidate](DndMcpAICsharpFun.Features.CharacterAdvice.AdvancementCandidate.md)

#### Implements

[IEquatable<AdvancementCandidate\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_CharacterAdvice_AdvancementCandidate__ctor_System_String_System_Boolean_DndMcpAICsharpFun_Features_CharacterAdvice_LevelUpDelta_DndMcpAICsharpFun_Features_CharacterAdvice_DipValidity_"></a> AdvancementCandidate\(string, bool, LevelUpDelta, DipValidity?\)

One way to advance: an existing class (+1) or a new-class dip (level 1).

```csharp
public AdvancementCandidate(string ClassName, bool IsNewClassDip, LevelUpDelta Delta, DipValidity? DipValidity)
```

#### Parameters

`ClassName` [string](https://learn.microsoft.com/dotnet/api/system.string)

`IsNewClassDip` [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

`Delta` [LevelUpDelta](DndMcpAICsharpFun.Features.CharacterAdvice.LevelUpDelta.md)

`DipValidity` [DipValidity](DndMcpAICsharpFun.Features.CharacterAdvice.DipValidity.md)?

## Properties

### <a id="DndMcpAICsharpFun_Features_CharacterAdvice_AdvancementCandidate_ClassName"></a> ClassName

```csharp
public string ClassName { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_CharacterAdvice_AdvancementCandidate_Delta"></a> Delta

```csharp
public LevelUpDelta Delta { get; init; }
```

#### Property Value

 [LevelUpDelta](DndMcpAICsharpFun.Features.CharacterAdvice.LevelUpDelta.md)

### <a id="DndMcpAICsharpFun_Features_CharacterAdvice_AdvancementCandidate_DipValidity"></a> DipValidity

```csharp
public DipValidity? DipValidity { get; init; }
```

#### Property Value

 [DipValidity](DndMcpAICsharpFun.Features.CharacterAdvice.DipValidity.md)?

### <a id="DndMcpAICsharpFun_Features_CharacterAdvice_AdvancementCandidate_IsNewClassDip"></a> IsNewClassDip

```csharp
public bool IsNewClassDip { get; init; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

