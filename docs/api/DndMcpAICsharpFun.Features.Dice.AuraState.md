# <a id="DndMcpAICsharpFun_Features_Dice_AuraState"></a> Class AuraState

Namespace: [DndMcpAICsharpFun.Features.Dice](DndMcpAICsharpFun.Features.Dice.md)  
Assembly: DndMcpAICsharpFun.dll  

A hero's aura state on the table: standing in a paladin's aura, and (for a paladin) the aura switched on.

```csharp
public sealed record AuraState : IEquatable<AuraState>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[AuraState](DndMcpAICsharpFun.Features.Dice.AuraState.md)

#### Implements

[IEquatable<AuraState\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Dice_AuraState__ctor_System_Boolean_System_Boolean_"></a> AuraState\(bool, bool\)

A hero's aura state on the table: standing in a paladin's aura, and (for a paladin) the aura switched on.

```csharp
public AuraState(bool InAura, bool AuraOn)
```

#### Parameters

`InAura` [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

`AuraOn` [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

## Fields

### <a id="DndMcpAICsharpFun_Features_Dice_AuraState_Default"></a> Default

```csharp
public static readonly AuraState Default
```

#### Field Value

 [AuraState](DndMcpAICsharpFun.Features.Dice.AuraState.md)

## Properties

### <a id="DndMcpAICsharpFun_Features_Dice_AuraState_AuraOn"></a> AuraOn

```csharp
public bool AuraOn { get; init; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_Features_Dice_AuraState_InAura"></a> InAura

```csharp
public bool InAura { get; init; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

