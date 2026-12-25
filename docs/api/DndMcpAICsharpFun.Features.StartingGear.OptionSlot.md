# <a id="DndMcpAICsharpFun_Features_StartingGear_OptionSlot"></a> Struct OptionSlot

Namespace: [DndMcpAICsharpFun.Features.StartingGear](DndMcpAICsharpFun.Features.StartingGear.md)  
Assembly: DndMcpAICsharpFun.dll  

Which choice of a package: its place in the package's list.

```csharp
public readonly record struct OptionSlot : IEquatable<OptionSlot>
```

#### Implements

[IEquatable<OptionSlot\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_StartingGear_OptionSlot__ctor_DndMcpAICsharpFun_Features_StartingGear_GearPart_System_Int32_"></a> OptionSlot\(GearPart, int\)

Which choice of a package: its place in the package's list.

```csharp
public OptionSlot(GearPart Part, int Choice)
```

#### Parameters

`Part` [GearPart](DndMcpAICsharpFun.Features.StartingGear.GearPart.md)

`Choice` [int](https://learn.microsoft.com/dotnet/api/system.int32)

## Properties

### <a id="DndMcpAICsharpFun_Features_StartingGear_OptionSlot_Choice"></a> Choice

```csharp
public int Choice { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Features_StartingGear_OptionSlot_Part"></a> Part

```csharp
public GearPart Part { get; init; }
```

#### Property Value

 [GearPart](DndMcpAICsharpFun.Features.StartingGear.GearPart.md)

