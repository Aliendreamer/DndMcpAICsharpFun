# <a id="DndMcpAICsharpFun_Features_Dice_AuraMember"></a> Class AuraMember

Namespace: [DndMcpAICsharpFun.Features.Dice](DndMcpAICsharpFun.Features.Dice.md)  
Assembly: DndMcpAICsharpFun.dll  

A hero of the party as the aura rules see it; <code class="paramref">Sheet</code> is null when it cannot be read.
An <code class="paramref">Incapacitated</code> paladin (also one at 0 hit points) gives no aura.

```csharp
public sealed record AuraMember : IEquatable<AuraMember>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[AuraMember](DndMcpAICsharpFun.Features.Dice.AuraMember.md)

#### Implements

[IEquatable<AuraMember\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Dice_AuraMember__ctor_System_Int64_System_String_DndMcpAICsharpFun_Domain_CharacterSheet_System_Boolean_"></a> AuraMember\(long, string, CharacterSheet?, bool\)

A hero of the party as the aura rules see it; <code class="paramref">Sheet</code> is null when it cannot be read.
An <code class="paramref">Incapacitated</code> paladin (also one at 0 hit points) gives no aura.

```csharp
public AuraMember(long HeroId, string Name, CharacterSheet? Sheet, bool Incapacitated = false)
```

#### Parameters

`HeroId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`Name` [string](https://learn.microsoft.com/dotnet/api/system.string)

`Sheet` [CharacterSheet](DndMcpAICsharpFun.Domain.CharacterSheet.md)?

`Incapacitated` [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

## Properties

### <a id="DndMcpAICsharpFun_Features_Dice_AuraMember_HeroId"></a> HeroId

```csharp
public long HeroId { get; init; }
```

#### Property Value

 [long](https://learn.microsoft.com/dotnet/api/system.int64)

### <a id="DndMcpAICsharpFun_Features_Dice_AuraMember_Incapacitated"></a> Incapacitated

```csharp
public bool Incapacitated { get; init; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_Features_Dice_AuraMember_Name"></a> Name

```csharp
public string Name { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_Dice_AuraMember_Sheet"></a> Sheet

```csharp
public CharacterSheet? Sheet { get; init; }
```

#### Property Value

 [CharacterSheet](DndMcpAICsharpFun.Domain.CharacterSheet.md)?

