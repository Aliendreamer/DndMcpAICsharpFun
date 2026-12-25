# <a id="DndMcpAICsharpFun_Features_CharacterAdvice_EntityOptionProvider_FeatEntry"></a> Class EntityOptionProvider.FeatEntry

Namespace: [DndMcpAICsharpFun.Features.CharacterAdvice](DndMcpAICsharpFun.Features.CharacterAdvice.md)  
Assembly: DndMcpAICsharpFun.dll  

One feat of the edition with its structured category ("O" origin, "G" general, "FS" fighting style, "EB"
epic boon; null when the book gives none).

```csharp
public sealed record EntityOptionProvider.FeatEntry : IEquatable<EntityOptionProvider.FeatEntry>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[EntityOptionProvider.FeatEntry](DndMcpAICsharpFun.Features.CharacterAdvice.EntityOptionProvider.FeatEntry.md)

#### Implements

[IEquatable<EntityOptionProvider.FeatEntry\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_CharacterAdvice_EntityOptionProvider_FeatEntry__ctor_DndMcpAICsharpFun_Features_CharacterAdvice_CitedOption_System_String_"></a> FeatEntry\(CitedOption, string?\)

One feat of the edition with its structured category ("O" origin, "G" general, "FS" fighting style, "EB"
epic boon; null when the book gives none).

```csharp
public FeatEntry(CitedOption Option, string? Category)
```

#### Parameters

`Option` [CitedOption](DndMcpAICsharpFun.Features.CharacterAdvice.CitedOption.md)

`Category` [string](https://learn.microsoft.com/dotnet/api/system.string)?

## Properties

### <a id="DndMcpAICsharpFun_Features_CharacterAdvice_EntityOptionProvider_FeatEntry_Category"></a> Category

```csharp
public string? Category { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)?

### <a id="DndMcpAICsharpFun_Features_CharacterAdvice_EntityOptionProvider_FeatEntry_Option"></a> Option

```csharp
public CitedOption Option { get; init; }
```

#### Property Value

 [CitedOption](DndMcpAICsharpFun.Features.CharacterAdvice.CitedOption.md)

