# <a id="DndMcpAICsharpFun_Features_Encounters_CrRow"></a> Class CrRow

Namespace: [DndMcpAICsharpFun.Features.Encounters](DndMcpAICsharpFun.Features.Encounters.md)  
Assembly: DndMcpAICsharpFun.dll  

One row of the DMG's "Monster Statistics by Challenge Rating".

```csharp
public sealed record CrRow : IEquatable<CrRow>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[CrRow](DndMcpAICsharpFun.Features.Encounters.CrRow.md)

#### Implements

[IEquatable<CrRow\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Encounters_CrRow__ctor_System_Double_System_Int32_System_Int32_System_Int32_System_Double_"></a> CrRow\(double, int, int, int, double\)

One row of the DMG's "Monster Statistics by Challenge Rating".

```csharp
public CrRow(double Cr, int ArmorClass, int HitPointsMid, int AttackBonus, double DamagePerRoundMid)
```

#### Parameters

`Cr` [double](https://learn.microsoft.com/dotnet/api/system.double)

`ArmorClass` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`HitPointsMid` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`AttackBonus` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`DamagePerRoundMid` [double](https://learn.microsoft.com/dotnet/api/system.double)

## Properties

### <a id="DndMcpAICsharpFun_Features_Encounters_CrRow_ArmorClass"></a> ArmorClass

```csharp
public int ArmorClass { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Features_Encounters_CrRow_AttackBonus"></a> AttackBonus

```csharp
public int AttackBonus { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Features_Encounters_CrRow_Cr"></a> Cr

```csharp
public double Cr { get; init; }
```

#### Property Value

 [double](https://learn.microsoft.com/dotnet/api/system.double)

### <a id="DndMcpAICsharpFun_Features_Encounters_CrRow_DamagePerRoundMid"></a> DamagePerRoundMid

```csharp
public double DamagePerRoundMid { get; init; }
```

#### Property Value

 [double](https://learn.microsoft.com/dotnet/api/system.double)

### <a id="DndMcpAICsharpFun_Features_Encounters_CrRow_HitPointsMid"></a> HitPointsMid

```csharp
public int HitPointsMid { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

