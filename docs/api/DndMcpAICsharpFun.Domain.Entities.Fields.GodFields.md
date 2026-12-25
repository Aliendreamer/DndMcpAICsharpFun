# <a id="DndMcpAICsharpFun_Domain_Entities_Fields_GodFields"></a> Class GodFields

Namespace: [DndMcpAICsharpFun.Domain.Entities.Fields](DndMcpAICsharpFun.Domain.Entities.Fields.md)  
Assembly: DndMcpAICsharpFun.dll  

```csharp
public sealed record GodFields : IEquatable<GodFields>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[GodFields](DndMcpAICsharpFun.Domain.Entities.Fields.GodFields.md)

#### Implements

[IEquatable<GodFields\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Domain_Entities_Fields_GodFields__ctor_System_String_System_Collections_Generic_IReadOnlyList_System_String__System_String_System_String_System_String_System_String_"></a> GodFields\(string, IReadOnlyList<string\>, string?, string?, string?, string\)

```csharp
public GodFields(string Alignment, IReadOnlyList<string> Domains, string? Symbol, string? Pantheon, string? Plane, string Description)
```

#### Parameters

`Alignment` [string](https://learn.microsoft.com/dotnet/api/system.string)

`Domains` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>

`Symbol` [string](https://learn.microsoft.com/dotnet/api/system.string)?

`Pantheon` [string](https://learn.microsoft.com/dotnet/api/system.string)?

`Plane` [string](https://learn.microsoft.com/dotnet/api/system.string)?

`Description` [string](https://learn.microsoft.com/dotnet/api/system.string)

## Properties

### <a id="DndMcpAICsharpFun_Domain_Entities_Fields_GodFields_Alignment"></a> Alignment

```csharp
public string Alignment { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Domain_Entities_Fields_GodFields_Description"></a> Description

```csharp
public string Description { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Domain_Entities_Fields_GodFields_Domains"></a> Domains

```csharp
public IReadOnlyList<string> Domains { get; init; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>

### <a id="DndMcpAICsharpFun_Domain_Entities_Fields_GodFields_Pantheon"></a> Pantheon

```csharp
public string? Pantheon { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)?

### <a id="DndMcpAICsharpFun_Domain_Entities_Fields_GodFields_Plane"></a> Plane

```csharp
public string? Plane { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)?

### <a id="DndMcpAICsharpFun_Domain_Entities_Fields_GodFields_Symbol"></a> Symbol

```csharp
public string? Symbol { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)?

