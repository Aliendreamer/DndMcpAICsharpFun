# <a id="DndMcpAICsharpFun_Domain_FeatureSpent"></a> Class FeatureSpent

Namespace: [DndMcpAICsharpFun.Domain](DndMcpAICsharpFun.Domain.md)  
Assembly: DndMcpAICsharpFun.dll  

What is used of one counter of the books. `WaitRests` long rests or a wait in days
(`WaitDays`) keep it empty after a special use.

```csharp
public sealed record FeatureSpent : IEquatable<FeatureSpent>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[FeatureSpent](DndMcpAICsharpFun.Domain.FeatureSpent.md)

#### Implements

[IEquatable<FeatureSpent\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Domain_FeatureSpent__ctor_System_Int32_System_Int32_System_Boolean_"></a> FeatureSpent\(int, int, bool\)

What is used of one counter of the books. `WaitRests` long rests or a wait in days
(`WaitDays`) keep it empty after a special use.

```csharp
public FeatureSpent(int Used, int WaitRests = 0, bool WaitDays = false)
```

#### Parameters

`Used` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`WaitRests` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`WaitDays` [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

## Properties

### <a id="DndMcpAICsharpFun_Domain_FeatureSpent_Used"></a> Used

```csharp
public int Used { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Domain_FeatureSpent_WaitDays"></a> WaitDays

```csharp
public bool WaitDays { get; init; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_Domain_FeatureSpent_WaitRests"></a> WaitRests

```csharp
public int WaitRests { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

