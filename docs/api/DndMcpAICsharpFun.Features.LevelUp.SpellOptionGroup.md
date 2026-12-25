# <a id="DndMcpAICsharpFun_Features_LevelUp_SpellOptionGroup"></a> Class SpellOptionGroup

Namespace: [DndMcpAICsharpFun.Features.LevelUp](DndMcpAICsharpFun.Features.LevelUp.md)  
Assembly: DndMcpAICsharpFun.dll  

The spells a hero's classes can take, under a heading ("Cantrips", "Level 1", ...).

```csharp
public sealed record SpellOptionGroup : IEquatable<SpellOptionGroup>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[SpellOptionGroup](DndMcpAICsharpFun.Features.LevelUp.SpellOptionGroup.md)

#### Implements

[IEquatable<SpellOptionGroup\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_LevelUp_SpellOptionGroup__ctor_System_String_System_Collections_Generic_IReadOnlyList_System_String__"></a> SpellOptionGroup\(string, IReadOnlyList<string\>\)

The spells a hero's classes can take, under a heading ("Cantrips", "Level 1", ...).

```csharp
public SpellOptionGroup(string Heading, IReadOnlyList<string> Names)
```

#### Parameters

`Heading` [string](https://learn.microsoft.com/dotnet/api/system.string)

`Names` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>

## Properties

### <a id="DndMcpAICsharpFun_Features_LevelUp_SpellOptionGroup_Heading"></a> Heading

```csharp
public string Heading { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_LevelUp_SpellOptionGroup_Names"></a> Names

```csharp
public IReadOnlyList<string> Names { get; init; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>

