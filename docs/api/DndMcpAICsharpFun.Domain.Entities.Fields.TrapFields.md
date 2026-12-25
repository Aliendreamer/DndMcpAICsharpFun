# <a id="DndMcpAICsharpFun_Domain_Entities_Fields_TrapFields"></a> Class TrapFields

Namespace: [DndMcpAICsharpFun.Domain.Entities.Fields](DndMcpAICsharpFun.Domain.Entities.Fields.md)  
Assembly: DndMcpAICsharpFun.dll  

```csharp
public sealed record TrapFields : IEquatable<TrapFields>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[TrapFields](DndMcpAICsharpFun.Domain.Entities.Fields.TrapFields.md)

#### Implements

[IEquatable<TrapFields\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Domain_Entities_Fields_TrapFields__ctor_System_String_System_Nullable_System_Int32__System_Nullable_System_Int32__System_String_"></a> TrapFields\(string, int?, int?, string\)

```csharp
public TrapFields(string Difficulty, int? DetectDc, int? DisarmDc, string Description)
```

#### Parameters

`Difficulty` [string](https://learn.microsoft.com/dotnet/api/system.string)

`DetectDc` [int](https://learn.microsoft.com/dotnet/api/system.int32)?

`DisarmDc` [int](https://learn.microsoft.com/dotnet/api/system.int32)?

`Description` [string](https://learn.microsoft.com/dotnet/api/system.string)

## Properties

### <a id="DndMcpAICsharpFun_Domain_Entities_Fields_TrapFields_Description"></a> Description

```csharp
public string Description { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Domain_Entities_Fields_TrapFields_DetectDc"></a> DetectDc

```csharp
public int? DetectDc { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)?

### <a id="DndMcpAICsharpFun_Domain_Entities_Fields_TrapFields_Difficulty"></a> Difficulty

```csharp
public string Difficulty { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Domain_Entities_Fields_TrapFields_DisarmDc"></a> DisarmDc

```csharp
public int? DisarmDc { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)?

