# <a id="DndMcpAICsharpFun_Features_Dice_ItemBonus"></a> Class ItemBonus

Namespace: [DndMcpAICsharpFun.Features.Dice](DndMcpAICsharpFun.Features.Dice.md)  
Assembly: DndMcpAICsharpFun.dll  

A magic item of the hero's that adds to rolls: <code class="paramref">Save</code> to every saving throw (Cloak of Protection: 1),
<code class="paramref">Check</code> to every ability check, skills included (Luckstone: 1 and 1).

```csharp
public sealed record ItemBonus : IEquatable<ItemBonus>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[ItemBonus](DndMcpAICsharpFun.Features.Dice.ItemBonus.md)

#### Implements

[IEquatable<ItemBonus\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Dice_ItemBonus__ctor_System_String_System_Int32_System_Int32_"></a> ItemBonus\(string, int, int\)

A magic item of the hero's that adds to rolls: <code class="paramref">Save</code> to every saving throw (Cloak of Protection: 1),
<code class="paramref">Check</code> to every ability check, skills included (Luckstone: 1 and 1).

```csharp
public ItemBonus(string Name, int Save, int Check)
```

#### Parameters

`Name` [string](https://learn.microsoft.com/dotnet/api/system.string)

`Save` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`Check` [int](https://learn.microsoft.com/dotnet/api/system.int32)

## Properties

### <a id="DndMcpAICsharpFun_Features_Dice_ItemBonus_Check"></a> Check

```csharp
public int Check { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Features_Dice_ItemBonus_Name"></a> Name

```csharp
public string Name { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_Dice_ItemBonus_Save"></a> Save

```csharp
public int Save { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

