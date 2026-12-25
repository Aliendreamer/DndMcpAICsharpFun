# <a id="DndMcpAICsharpFun_Features_Bastions_GpDays"></a> Class GpDays

Namespace: [DndMcpAICsharpFun.Features.Bastions](DndMcpAICsharpFun.Features.Bastions.md)  
Assembly: DndMcpAICsharpFun.dll  

Gold and days of one build.

```csharp
public sealed record GpDays : IEquatable<GpDays>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[GpDays](DndMcpAICsharpFun.Features.Bastions.GpDays.md)

#### Implements

[IEquatable<GpDays\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Bastions_GpDays__ctor_System_Int32_System_Int32_"></a> GpDays\(int, int\)

Gold and days of one build.

```csharp
public GpDays(int Gp, int Days)
```

#### Parameters

`Gp` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`Days` [int](https://learn.microsoft.com/dotnet/api/system.int32)

## Properties

### <a id="DndMcpAICsharpFun_Features_Bastions_GpDays_Days"></a> Days

```csharp
public int Days { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Features_Bastions_GpDays_Gp"></a> Gp

```csharp
public int Gp { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

