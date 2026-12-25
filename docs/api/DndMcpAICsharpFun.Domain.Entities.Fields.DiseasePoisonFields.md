# <a id="DndMcpAICsharpFun_Domain_Entities_Fields_DiseasePoisonFields"></a> Class DiseasePoisonFields

Namespace: [DndMcpAICsharpFun.Domain.Entities.Fields](DndMcpAICsharpFun.Domain.Entities.Fields.md)  
Assembly: DndMcpAICsharpFun.dll  

```csharp
public sealed record DiseasePoisonFields : IEquatable<DiseasePoisonFields>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[DiseasePoisonFields](DndMcpAICsharpFun.Domain.Entities.Fields.DiseasePoisonFields.md)

#### Implements

[IEquatable<DiseasePoisonFields\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Domain_Entities_Fields_DiseasePoisonFields__ctor_System_String_System_String_System_String_"></a> DiseasePoisonFields\(string, string, string\)

```csharp
public DiseasePoisonFields(string Kind, string SaveDc, string Description)
```

#### Parameters

`Kind` [string](https://learn.microsoft.com/dotnet/api/system.string)

`SaveDc` [string](https://learn.microsoft.com/dotnet/api/system.string)

`Description` [string](https://learn.microsoft.com/dotnet/api/system.string)

## Properties

### <a id="DndMcpAICsharpFun_Domain_Entities_Fields_DiseasePoisonFields_Description"></a> Description

```csharp
public string Description { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Domain_Entities_Fields_DiseasePoisonFields_Kind"></a> Kind

```csharp
public string Kind { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Domain_Entities_Fields_DiseasePoisonFields_SaveDc"></a> SaveDc

```csharp
public string SaveDc { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

