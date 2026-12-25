# <a id="DndMcpAICsharpFun_Features_CharacterAdvice_DipValidity"></a> Class DipValidity

Namespace: [DndMcpAICsharpFun.Features.CharacterAdvice](DndMcpAICsharpFun.Features.CharacterAdvice.md)  
Assembly: DndMcpAICsharpFun.dll  

```csharp
public sealed record DipValidity : IEquatable<DipValidity>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[DipValidity](DndMcpAICsharpFun.Features.CharacterAdvice.DipValidity.md)

#### Implements

[IEquatable<DipValidity\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_CharacterAdvice_DipValidity__ctor_System_Boolean_System_String_"></a> DipValidity\(bool, string\)

```csharp
public DipValidity(bool Allowed, string Reason)
```

#### Parameters

`Allowed` [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

`Reason` [string](https://learn.microsoft.com/dotnet/api/system.string)

## Properties

### <a id="DndMcpAICsharpFun_Features_CharacterAdvice_DipValidity_Allowed"></a> Allowed

```csharp
public bool Allowed { get; init; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_Features_CharacterAdvice_DipValidity_Reason"></a> Reason

```csharp
public string Reason { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

