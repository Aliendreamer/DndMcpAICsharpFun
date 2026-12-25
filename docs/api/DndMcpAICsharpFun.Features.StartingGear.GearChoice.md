# <a id="DndMcpAICsharpFun_Features_StartingGear_GearChoice"></a> Class GearChoice

Namespace: [DndMcpAICsharpFun.Features.StartingGear](DndMcpAICsharpFun.Features.StartingGear.md)  
Assembly: DndMcpAICsharpFun.dll  

What the player chose for a new hero.

```csharp
public sealed record GearChoice : IEquatable<GearChoice>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[GearChoice](DndMcpAICsharpFun.Features.StartingGear.GearChoice.md)

#### Implements

[IEquatable<GearChoice\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_StartingGear_GearChoice__ctor_DndMcpAICsharpFun_Features_StartingGear_GearMode_System_Collections_Generic_IReadOnlyDictionary_DndMcpAICsharpFun_Features_StartingGear_OptionSlot_System_String__System_Collections_Generic_IReadOnlyDictionary_DndMcpAICsharpFun_Features_StartingGear_PickSlot_System_Collections_Generic_IReadOnlyList_System_String___System_Nullable_System_Int32__System_Collections_Generic_IReadOnlyList_DndMcpAICsharpFun_Domain_Entities_PackageItem__"></a> GearChoice\(GearMode, IReadOnlyDictionary<OptionSlot, string\>, IReadOnlyDictionary<PickSlot, IReadOnlyList<string\>\>, int?, IReadOnlyList<PackageItem\>\)

What the player chose for a new hero.

```csharp
public GearChoice(GearMode Mode, IReadOnlyDictionary<OptionSlot, string> Options, IReadOnlyDictionary<PickSlot, IReadOnlyList<string>> Picks, int? RolledGold, IReadOnlyList<PackageItem> Basket)
```

#### Parameters

`Mode` [GearMode](DndMcpAICsharpFun.Features.StartingGear.GearMode.md)

`Options` [IReadOnlyDictionary](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary\-2)<[OptionSlot](DndMcpAICsharpFun.Features.StartingGear.OptionSlot.md), [string](https://learn.microsoft.com/dotnet/api/system.string)\>

The key of the option taken, for every choice with more than one.

`Picks` [IReadOnlyDictionary](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary\-2)<[PickSlot](DndMcpAICsharpFun.Features.StartingGear.PickSlot.md), [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>\>

The items picked where the package leaves it open.

`RolledGold` [int](https://learn.microsoft.com/dotnet/api/system.int32)?

Mode Gold: the gold pieces the server rolled.

`Basket` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[PackageItem](DndMcpAICsharpFun.Domain.Entities.PackageItem.md)\>

What is bought.

## Fields

### <a id="DndMcpAICsharpFun_Features_StartingGear_GearChoice_Later"></a> Later

```csharp
public static readonly GearChoice Later
```

#### Field Value

 [GearChoice](DndMcpAICsharpFun.Features.StartingGear.GearChoice.md)

## Properties

### <a id="DndMcpAICsharpFun_Features_StartingGear_GearChoice_Basket"></a> Basket

What is bought.

```csharp
public IReadOnlyList<PackageItem> Basket { get; init; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[PackageItem](DndMcpAICsharpFun.Domain.Entities.PackageItem.md)\>

### <a id="DndMcpAICsharpFun_Features_StartingGear_GearChoice_Mode"></a> Mode

```csharp
public GearMode Mode { get; init; }
```

#### Property Value

 [GearMode](DndMcpAICsharpFun.Features.StartingGear.GearMode.md)

### <a id="DndMcpAICsharpFun_Features_StartingGear_GearChoice_Options"></a> Options

The key of the option taken, for every choice with more than one.

```csharp
public IReadOnlyDictionary<OptionSlot, string> Options { get; init; }
```

#### Property Value

 [IReadOnlyDictionary](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary\-2)<[OptionSlot](DndMcpAICsharpFun.Features.StartingGear.OptionSlot.md), [string](https://learn.microsoft.com/dotnet/api/system.string)\>

### <a id="DndMcpAICsharpFun_Features_StartingGear_GearChoice_Picks"></a> Picks

The items picked where the package leaves it open.

```csharp
public IReadOnlyDictionary<PickSlot, IReadOnlyList<string>> Picks { get; init; }
```

#### Property Value

 [IReadOnlyDictionary](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary\-2)<[PickSlot](DndMcpAICsharpFun.Features.StartingGear.PickSlot.md), [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>\>

### <a id="DndMcpAICsharpFun_Features_StartingGear_GearChoice_RolledGold"></a> RolledGold

Mode Gold: the gold pieces the server rolled.

```csharp
public int? RolledGold { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)?

