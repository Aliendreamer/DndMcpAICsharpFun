# <a id="DndMcpAICsharpFun_Domain_Entities_Fields_ObjectHp"></a> Class ObjectHp

Namespace: [DndMcpAICsharpFun.Domain.Entities.Fields](DndMcpAICsharpFun.Domain.Entities.Fields.md)  
Assembly: DndMcpAICsharpFun.dll  

Hit points for an `Object` (mirrors MonsterHp but is Object-owned).

```csharp
public sealed record ObjectHp : IEquatable<ObjectHp>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[ObjectHp](DndMcpAICsharpFun.Domain.Entities.Fields.ObjectHp.md)

#### Implements

[IEquatable<ObjectHp\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Domain_Entities_Fields_ObjectHp__ctor_System_Int32_System_String_"></a> ObjectHp\(int, string?\)

Hit points for an `Object` (mirrors MonsterHp but is Object-owned).

```csharp
public ObjectHp(int Average, string? Formula = null)
```

#### Parameters

`Average` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`Formula` [string](https://learn.microsoft.com/dotnet/api/system.string)?

## Properties

### <a id="DndMcpAICsharpFun_Domain_Entities_Fields_ObjectHp_Average"></a> Average

```csharp
public int Average { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Domain_Entities_Fields_ObjectHp_Formula"></a> Formula

```csharp
public string? Formula { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)?

