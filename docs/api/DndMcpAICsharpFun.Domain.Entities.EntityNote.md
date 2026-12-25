# <a id="DndMcpAICsharpFun_Domain_Entities_EntityNote"></a> Class EntityNote

Namespace: [DndMcpAICsharpFun.Domain.Entities](DndMcpAICsharpFun.Domain.Entities.md)  
Assembly: DndMcpAICsharpFun.dll  

A writer's margin note printed on the entity's page (a Bigby or Diancastra aside, a Mordenkainen note), kept
beside the entity rather than in its `CanonicalText`. <code class="paramref">By</code> is the
signature line ("Diancastra"), null when the note is unsigned.

```csharp
public sealed record EntityNote : IEquatable<EntityNote>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[EntityNote](DndMcpAICsharpFun.Domain.Entities.EntityNote.md)

#### Implements

[IEquatable<EntityNote\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Domain_Entities_EntityNote__ctor_System_String_System_String_System_Int32_"></a> EntityNote\(string?, string, int\)

A writer's margin note printed on the entity's page (a Bigby or Diancastra aside, a Mordenkainen note), kept
beside the entity rather than in its `CanonicalText`. <code class="paramref">By</code> is the
signature line ("Diancastra"), null when the note is unsigned.

```csharp
public EntityNote(string? By, string Text, int Page)
```

#### Parameters

`By` [string](https://learn.microsoft.com/dotnet/api/system.string)?

`Text` [string](https://learn.microsoft.com/dotnet/api/system.string)

`Page` [int](https://learn.microsoft.com/dotnet/api/system.int32)

## Properties

### <a id="DndMcpAICsharpFun_Domain_Entities_EntityNote_By"></a> By

```csharp
public string? By { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)?

### <a id="DndMcpAICsharpFun_Domain_Entities_EntityNote_Page"></a> Page

```csharp
public int Page { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Domain_Entities_EntityNote_Text"></a> Text

```csharp
public string Text { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

