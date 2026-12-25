# <a id="DndMcpAICsharpFun_Domain_Entities_Fields_VehicleMountFields"></a> Class VehicleMountFields

Namespace: [DndMcpAICsharpFun.Domain.Entities.Fields](DndMcpAICsharpFun.Domain.Entities.Fields.md)  
Assembly: DndMcpAICsharpFun.dll  

```csharp
public sealed record VehicleMountFields : IEquatable<VehicleMountFields>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[VehicleMountFields](DndMcpAICsharpFun.Domain.Entities.Fields.VehicleMountFields.md)

#### Implements

[IEquatable<VehicleMountFields\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Domain_Entities_Fields_VehicleMountFields__ctor_System_String_System_Nullable_System_Int32__System_Nullable_System_Int32__System_String_"></a> VehicleMountFields\(string, int?, int?, string\)

```csharp
public VehicleMountFields(string Kind, int? Speed, int? CapacityLb, string Description)
```

#### Parameters

`Kind` [string](https://learn.microsoft.com/dotnet/api/system.string)

`Speed` [int](https://learn.microsoft.com/dotnet/api/system.int32)?

`CapacityLb` [int](https://learn.microsoft.com/dotnet/api/system.int32)?

`Description` [string](https://learn.microsoft.com/dotnet/api/system.string)

## Properties

### <a id="DndMcpAICsharpFun_Domain_Entities_Fields_VehicleMountFields_CapacityLb"></a> CapacityLb

```csharp
public int? CapacityLb { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)?

### <a id="DndMcpAICsharpFun_Domain_Entities_Fields_VehicleMountFields_Description"></a> Description

```csharp
public string Description { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Domain_Entities_Fields_VehicleMountFields_Kind"></a> Kind

```csharp
public string Kind { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Domain_Entities_Fields_VehicleMountFields_Speed"></a> Speed

```csharp
public int? Speed { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)?

