# <a id="DndMcpAICsharpFun_Features_Bastions_Prerequisite"></a> Class Prerequisite

Namespace: [DndMcpAICsharpFun.Features.Bastions](DndMcpAICsharpFun.Features.Bastions.md)  
Assembly: DndMcpAICsharpFun.dll  

A prerequisite of a facility. For a focus prerequisite <code>Foci</code> are the accepted foci and <code>AnyFocus</code>
accepts any focus; <code>Label</code> is the book's wording (may be empty).

```csharp
public sealed record Prerequisite : IEquatable<Prerequisite>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[Prerequisite](DndMcpAICsharpFun.Features.Bastions.Prerequisite.md)

#### Implements

[IEquatable<Prerequisite\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Bastions_Prerequisite__ctor_DndMcpAICsharpFun_Features_Bastions_PrerequisiteKind_System_Collections_Generic_IReadOnlyList_DndMcpAICsharpFun_Features_Bastions_FocusKind__System_Boolean_System_String_"></a> Prerequisite\(PrerequisiteKind, IReadOnlyList<FocusKind\>, bool, string\)

A prerequisite of a facility. For a focus prerequisite <code>Foci</code> are the accepted foci and <code>AnyFocus</code>
accepts any focus; <code>Label</code> is the book's wording (may be empty).

```csharp
public Prerequisite(PrerequisiteKind Kind, IReadOnlyList<FocusKind> Foci, bool AnyFocus, string Label)
```

#### Parameters

`Kind` [PrerequisiteKind](DndMcpAICsharpFun.Features.Bastions.PrerequisiteKind.md)

`Foci` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[FocusKind](DndMcpAICsharpFun.Features.Bastions.FocusKind.md)\>

`AnyFocus` [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

`Label` [string](https://learn.microsoft.com/dotnet/api/system.string)

## Properties

### <a id="DndMcpAICsharpFun_Features_Bastions_Prerequisite_AnyFocus"></a> AnyFocus

```csharp
public bool AnyFocus { get; init; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_Features_Bastions_Prerequisite_Foci"></a> Foci

```csharp
public IReadOnlyList<FocusKind> Foci { get; init; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[FocusKind](DndMcpAICsharpFun.Features.Bastions.FocusKind.md)\>

### <a id="DndMcpAICsharpFun_Features_Bastions_Prerequisite_Kind"></a> Kind

```csharp
public PrerequisiteKind Kind { get; init; }
```

#### Property Value

 [PrerequisiteKind](DndMcpAICsharpFun.Features.Bastions.PrerequisiteKind.md)

### <a id="DndMcpAICsharpFun_Features_Bastions_Prerequisite_Label"></a> Label

```csharp
public string Label { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

