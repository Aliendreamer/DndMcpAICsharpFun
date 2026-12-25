# <a id="DndMcpAICsharpFun_Domain_Entities_Fields_AttackRange"></a> Class AttackRange

Namespace: [DndMcpAICsharpFun.Domain.Entities.Fields](DndMcpAICsharpFun.Domain.Entities.Fields.md)  
Assembly: DndMcpAICsharpFun.dll  

```csharp
public sealed record AttackRange : IEquatable<AttackRange>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[AttackRange](DndMcpAICsharpFun.Domain.Entities.Fields.AttackRange.md)

#### Implements

[IEquatable<AttackRange\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Domain_Entities_Fields_AttackRange__ctor_System_Int32_System_Nullable_System_Int32__"></a> AttackRange\(int, int?\)

```csharp
public AttackRange(int Normal, int? Long)
```

#### Parameters

`Normal` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`Long` [int](https://learn.microsoft.com/dotnet/api/system.int32)?

## Properties

### <a id="DndMcpAICsharpFun_Domain_Entities_Fields_AttackRange_Long"></a> Long

```csharp
public int? Long { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)?

### <a id="DndMcpAICsharpFun_Domain_Entities_Fields_AttackRange_Normal"></a> Normal

```csharp
public int Normal { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

