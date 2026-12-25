# <a id="DndMcpAICsharpFun_Features_Bastions_EnlargeRow"></a> Class EnlargeRow

Namespace: [DndMcpAICsharpFun.Features.Bastions](DndMcpAICsharpFun.Features.Bastions.md)  
Assembly: DndMcpAICsharpFun.dll  

Enlarging a basic facility from one space to the next.

```csharp
public sealed record EnlargeRow : IEquatable<EnlargeRow>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[EnlargeRow](DndMcpAICsharpFun.Features.Bastions.EnlargeRow.md)

#### Implements

[IEquatable<EnlargeRow\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Bastions_EnlargeRow__ctor_DndMcpAICsharpFun_Features_Bastions_FacilitySpace_DndMcpAICsharpFun_Features_Bastions_FacilitySpace_System_Int32_System_Int32_"></a> EnlargeRow\(FacilitySpace, FacilitySpace, int, int\)

Enlarging a basic facility from one space to the next.

```csharp
public EnlargeRow(FacilitySpace From, FacilitySpace To, int Gp, int Days)
```

#### Parameters

`From` [FacilitySpace](DndMcpAICsharpFun.Features.Bastions.FacilitySpace.md)

`To` [FacilitySpace](DndMcpAICsharpFun.Features.Bastions.FacilitySpace.md)

`Gp` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`Days` [int](https://learn.microsoft.com/dotnet/api/system.int32)

## Properties

### <a id="DndMcpAICsharpFun_Features_Bastions_EnlargeRow_Days"></a> Days

```csharp
public int Days { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Features_Bastions_EnlargeRow_From"></a> From

```csharp
public FacilitySpace From { get; init; }
```

#### Property Value

 [FacilitySpace](DndMcpAICsharpFun.Features.Bastions.FacilitySpace.md)

### <a id="DndMcpAICsharpFun_Features_Bastions_EnlargeRow_Gp"></a> Gp

```csharp
public int Gp { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Features_Bastions_EnlargeRow_To"></a> To

```csharp
public FacilitySpace To { get; init; }
```

#### Property Value

 [FacilitySpace](DndMcpAICsharpFun.Features.Bastions.FacilitySpace.md)

