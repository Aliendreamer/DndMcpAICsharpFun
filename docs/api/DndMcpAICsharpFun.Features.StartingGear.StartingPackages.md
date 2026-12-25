# <a id="DndMcpAICsharpFun_Features_StartingGear_StartingPackages"></a> Class StartingPackages

Namespace: [DndMcpAICsharpFun.Features.StartingGear](DndMcpAICsharpFun.Features.StartingGear.md)  
Assembly: DndMcpAICsharpFun.dll  

What the books give a hero of this class and background; null for a part they give nothing for.

```csharp
public sealed record StartingPackages : IEquatable<StartingPackages>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[StartingPackages](DndMcpAICsharpFun.Features.StartingGear.StartingPackages.md)

#### Implements

[IEquatable<StartingPackages\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_StartingGear_StartingPackages__ctor_DndMcpAICsharpFun_Domain_Entities_CanonicalStartingEquipment_DndMcpAICsharpFun_Domain_Entities_CanonicalStartingEquipment_"></a> StartingPackages\(CanonicalStartingEquipment?, CanonicalStartingEquipment?\)

What the books give a hero of this class and background; null for a part they give nothing for.

```csharp
public StartingPackages(CanonicalStartingEquipment? Class, CanonicalStartingEquipment? Background)
```

#### Parameters

`Class` [CanonicalStartingEquipment](DndMcpAICsharpFun.Domain.Entities.CanonicalStartingEquipment.md)?

`Background` [CanonicalStartingEquipment](DndMcpAICsharpFun.Domain.Entities.CanonicalStartingEquipment.md)?

## Fields

### <a id="DndMcpAICsharpFun_Features_StartingGear_StartingPackages_None"></a> None

```csharp
public static readonly StartingPackages None
```

#### Field Value

 [StartingPackages](DndMcpAICsharpFun.Features.StartingGear.StartingPackages.md)

## Properties

### <a id="DndMcpAICsharpFun_Features_StartingGear_StartingPackages_Any"></a> Any

```csharp
public bool Any { get; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_Features_StartingGear_StartingPackages_Background"></a> Background

```csharp
public CanonicalStartingEquipment? Background { get; init; }
```

#### Property Value

 [CanonicalStartingEquipment](DndMcpAICsharpFun.Domain.Entities.CanonicalStartingEquipment.md)?

### <a id="DndMcpAICsharpFun_Features_StartingGear_StartingPackages_Class"></a> Class

```csharp
public CanonicalStartingEquipment? Class { get; init; }
```

#### Property Value

 [CanonicalStartingEquipment](DndMcpAICsharpFun.Domain.Entities.CanonicalStartingEquipment.md)?

## Methods

### <a id="DndMcpAICsharpFun_Features_StartingGear_StartingPackages_Of_DndMcpAICsharpFun_Features_StartingGear_GearPart_"></a> Of\(GearPart\)

```csharp
public CanonicalStartingEquipment? Of(GearPart part)
```

#### Parameters

`part` [GearPart](DndMcpAICsharpFun.Features.StartingGear.GearPart.md)

#### Returns

 [CanonicalStartingEquipment](DndMcpAICsharpFun.Domain.Entities.CanonicalStartingEquipment.md)?

