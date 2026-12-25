# <a id="DndMcpAICsharpFun_Features_Dice_RollPurpose"></a> Class RollPurpose

Namespace: [DndMcpAICsharpFun.Features.Dice](DndMcpAICsharpFun.Features.Dice.md)  
Assembly: DndMcpAICsharpFun.dll  

What a roll is for. <code class="paramref">Name</code> is the skill, ability, weapon or DM text.

```csharp
public sealed record RollPurpose : IEquatable<RollPurpose>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[RollPurpose](DndMcpAICsharpFun.Features.Dice.RollPurpose.md)

#### Implements

[IEquatable<RollPurpose\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Dice_RollPurpose__ctor_DndMcpAICsharpFun_Features_Dice_RollPurposeKind_System_String_"></a> RollPurpose\(RollPurposeKind, string?\)

What a roll is for. <code class="paramref">Name</code> is the skill, ability, weapon or DM text.

```csharp
public RollPurpose(RollPurposeKind Kind, string? Name)
```

#### Parameters

`Kind` [RollPurposeKind](DndMcpAICsharpFun.Features.Dice.RollPurposeKind.md)

`Name` [string](https://learn.microsoft.com/dotnet/api/system.string)?

## Properties

### <a id="DndMcpAICsharpFun_Features_Dice_RollPurpose_Kind"></a> Kind

```csharp
public RollPurposeKind Kind { get; init; }
```

#### Property Value

 [RollPurposeKind](DndMcpAICsharpFun.Features.Dice.RollPurposeKind.md)

### <a id="DndMcpAICsharpFun_Features_Dice_RollPurpose_Name"></a> Name

```csharp
public string? Name { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)?

