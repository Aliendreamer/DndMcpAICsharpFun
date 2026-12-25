# <a id="DndMcpAICsharpFun_Domain_Entities_CanonicalChoiceSet"></a> Class CanonicalChoiceSet

Namespace: [DndMcpAICsharpFun.Domain.Entities](DndMcpAICsharpFun.Domain.Entities.md)  
Assembly: DndMcpAICsharpFun.dll  

A first-class set of mutually-exclusive options (e.g. draconic ancestry).

```csharp
public sealed record CanonicalChoiceSet : IEquatable<CanonicalChoiceSet>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[CanonicalChoiceSet](DndMcpAICsharpFun.Domain.Entities.CanonicalChoiceSet.md)

#### Implements

[IEquatable<CanonicalChoiceSet\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Domain_Entities_CanonicalChoiceSet__ctor_System_String_System_String_System_Collections_Generic_IReadOnlyList_DndMcpAICsharpFun_Domain_Entities_CanonicalChoiceOption__"></a> CanonicalChoiceSet\(string, string, IReadOnlyList<CanonicalChoiceOption\>\)

A first-class set of mutually-exclusive options (e.g. draconic ancestry).

```csharp
public CanonicalChoiceSet(string Id, string Name, IReadOnlyList<CanonicalChoiceOption> Options)
```

#### Parameters

`Id` [string](https://learn.microsoft.com/dotnet/api/system.string)

`Name` [string](https://learn.microsoft.com/dotnet/api/system.string)

`Options` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[CanonicalChoiceOption](DndMcpAICsharpFun.Domain.Entities.CanonicalChoiceOption.md)\>

## Properties

### <a id="DndMcpAICsharpFun_Domain_Entities_CanonicalChoiceSet_Id"></a> Id

```csharp
public string Id { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Domain_Entities_CanonicalChoiceSet_Name"></a> Name

```csharp
public string Name { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Domain_Entities_CanonicalChoiceSet_Options"></a> Options

```csharp
public IReadOnlyList<CanonicalChoiceOption> Options { get; init; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[CanonicalChoiceOption](DndMcpAICsharpFun.Domain.Entities.CanonicalChoiceOption.md)\>

