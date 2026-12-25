# <a id="DndMcpAICsharpFun_Features_StartingGear_PickSlot"></a> Struct PickSlot

Namespace: [DndMcpAICsharpFun.Features.StartingGear](DndMcpAICsharpFun.Features.StartingGear.md)  
Assembly: DndMcpAICsharpFun.dll  

Which open pick of an option: the choice, the option's key, and the pick's place in the option.

```csharp
public readonly record struct PickSlot : IEquatable<PickSlot>
```

#### Implements

[IEquatable<PickSlot\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_StartingGear_PickSlot__ctor_DndMcpAICsharpFun_Features_StartingGear_GearPart_System_Int32_System_String_System_Int32_"></a> PickSlot\(GearPart, int, string?, int\)

Which open pick of an option: the choice, the option's key, and the pick's place in the option.

```csharp
public PickSlot(GearPart Part, int Choice, string? Option, int Pick)
```

#### Parameters

`Part` [GearPart](DndMcpAICsharpFun.Features.StartingGear.GearPart.md)

`Choice` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`Option` [string](https://learn.microsoft.com/dotnet/api/system.string)?

`Pick` [int](https://learn.microsoft.com/dotnet/api/system.int32)

## Properties

### <a id="DndMcpAICsharpFun_Features_StartingGear_PickSlot_Choice"></a> Choice

```csharp
public int Choice { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Features_StartingGear_PickSlot_Option"></a> Option

```csharp
public string? Option { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)?

### <a id="DndMcpAICsharpFun_Features_StartingGear_PickSlot_Part"></a> Part

```csharp
public GearPart Part { get; init; }
```

#### Property Value

 [GearPart](DndMcpAICsharpFun.Features.StartingGear.GearPart.md)

### <a id="DndMcpAICsharpFun_Features_StartingGear_PickSlot_Pick"></a> Pick

```csharp
public int Pick { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

