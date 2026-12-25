# <a id="DndMcpAICsharpFun_Domain_Entities_Revision"></a> Class Revision

Namespace: [DndMcpAICsharpFun.Domain.Entities](DndMcpAICsharpFun.Domain.Entities.md)  
Assembly: DndMcpAICsharpFun.dll  

```csharp
public sealed record Revision : IEquatable<Revision>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[Revision](DndMcpAICsharpFun.Domain.Entities.Revision.md)

#### Implements

[IEquatable<Revision\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Domain_Entities_Revision__ctor_System_String_System_String_System_String_"></a> Revision\(string, string, string\)

```csharp
public Revision(string Book, string Edition, string Summary)
```

#### Parameters

`Book` [string](https://learn.microsoft.com/dotnet/api/system.string)

`Edition` [string](https://learn.microsoft.com/dotnet/api/system.string)

`Summary` [string](https://learn.microsoft.com/dotnet/api/system.string)

## Properties

### <a id="DndMcpAICsharpFun_Domain_Entities_Revision_Book"></a> Book

```csharp
public string Book { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Domain_Entities_Revision_Edition"></a> Edition

```csharp
public string Edition { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Domain_Entities_Revision_Summary"></a> Summary

```csharp
public string Summary { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

