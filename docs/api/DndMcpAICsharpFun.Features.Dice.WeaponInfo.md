# <a id="DndMcpAICsharpFun_Features_Dice_WeaponInfo"></a> Class WeaponInfo

Namespace: [DndMcpAICsharpFun.Features.Dice](DndMcpAICsharpFun.Features.Dice.md)  
Assembly: DndMcpAICsharpFun.dll  

<code class="paramref">Ranged</code> means a ranged weapon (bows, crossbows, slings, darts…), not a thrown melee
weapon: a Handaxe or Javelin is Ranged = false and uses Strength. <code class="paramref">MagicBonus</code> is the +1 to +3 of a
magic variant, whose <code class="paramref">Name</code> then reads "Longsword +1".

```csharp
public sealed record WeaponInfo : IEquatable<WeaponInfo>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[WeaponInfo](DndMcpAICsharpFun.Features.Dice.WeaponInfo.md)

#### Implements

[IEquatable<WeaponInfo\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Dice_WeaponInfo__ctor_System_String_System_String_System_String_System_Boolean_System_Boolean_System_Int32_System_Boolean_"></a> WeaponInfo\(string, string, string, bool, bool, int, bool\)

<code class="paramref">Ranged</code> means a ranged weapon (bows, crossbows, slings, darts…), not a thrown melee
weapon: a Handaxe or Javelin is Ranged = false and uses Strength. <code class="paramref">MagicBonus</code> is the +1 to +3 of a
magic variant, whose <code class="paramref">Name</code> then reads "Longsword +1".

```csharp
public WeaponInfo(string Name, string Category, string DamageDice, bool Finesse, bool Ranged, int MagicBonus = 0, bool TwoHanded = false)
```

#### Parameters

`Name` [string](https://learn.microsoft.com/dotnet/api/system.string)

`Category` [string](https://learn.microsoft.com/dotnet/api/system.string)

`DamageDice` [string](https://learn.microsoft.com/dotnet/api/system.string)

`Finesse` [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

`Ranged` [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

`MagicBonus` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`TwoHanded` [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

## Properties

### <a id="DndMcpAICsharpFun_Features_Dice_WeaponInfo_Category"></a> Category

```csharp
public string Category { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_Dice_WeaponInfo_DamageDice"></a> DamageDice

```csharp
public string DamageDice { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_Dice_WeaponInfo_Finesse"></a> Finesse

```csharp
public bool Finesse { get; init; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_Features_Dice_WeaponInfo_MagicBonus"></a> MagicBonus

```csharp
public int MagicBonus { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Features_Dice_WeaponInfo_Name"></a> Name

```csharp
public string Name { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_Dice_WeaponInfo_Ranged"></a> Ranged

```csharp
public bool Ranged { get; init; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_Features_Dice_WeaponInfo_TwoHanded"></a> TwoHanded

```csharp
public bool TwoHanded { get; init; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

