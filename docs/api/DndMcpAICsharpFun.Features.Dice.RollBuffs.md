# <a id="DndMcpAICsharpFun_Features_Dice_RollBuffs"></a> Class RollBuffs

Namespace: [DndMcpAICsharpFun.Features.Dice](DndMcpAICsharpFun.Features.Dice.md)  
Assembly: DndMcpAICsharpFun.dll  

Which rolls a buff touches, its die and its names. Pure.

```csharp
public static class RollBuffs
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[RollBuffs](DndMcpAICsharpFun.Features.Dice.RollBuffs.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.MemberwiseClone\(\)](https://learn.microsoft.com/dotnet/api/system.object.memberwiseclone), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Methods

### <a id="DndMcpAICsharpFun_Features_Dice_RollBuffs_Applicable_System_Collections_Generic_IReadOnlySet_DndMcpAICsharpFun_Features_Dice_RollBuff__DndMcpAICsharpFun_Features_Dice_RollPurposeKind_"></a> Applicable\(IReadOnlySet<RollBuff\>?, RollPurposeKind\)

The buffs that apply to the purpose, each once, in a fixed order; a crafted request cannot add dice.

```csharp
public static IReadOnlyList<RollBuff> Applicable(IReadOnlySet<RollBuff>? asked, RollPurposeKind kind)
```

#### Parameters

`asked` [IReadOnlySet](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlyset\-1)<[RollBuff](DndMcpAICsharpFun.Features.Dice.RollBuff.md)\>?

`kind` [RollPurposeKind](DndMcpAICsharpFun.Features.Dice.RollPurposeKind.md)

#### Returns

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[RollBuff](DndMcpAICsharpFun.Features.Dice.RollBuff.md)\>

### <a id="DndMcpAICsharpFun_Features_Dice_RollBuffs_AppliesTo_DndMcpAICsharpFun_Features_Dice_RollBuff_DndMcpAICsharpFun_Features_Dice_RollPurposeKind_"></a> AppliesTo\(RollBuff, RollPurposeKind\)

```csharp
public static bool AppliesTo(RollBuff buff, RollPurposeKind kind)
```

#### Parameters

`buff` [RollBuff](DndMcpAICsharpFun.Features.Dice.RollBuff.md)

`kind` [RollPurposeKind](DndMcpAICsharpFun.Features.Dice.RollPurposeKind.md)

#### Returns

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_Features_Dice_RollBuffs_Die_DndMcpAICsharpFun_Features_Dice_RollBuff_"></a> Die\(RollBuff\)

The die size and whether it adds (1) or subtracts (-1).

```csharp
public static (int Size, int Sign) Die(RollBuff buff)
```

#### Parameters

`buff` [RollBuff](DndMcpAICsharpFun.Features.Dice.RollBuff.md)

#### Returns

 \([int](https://learn.microsoft.com/dotnet/api/system.int32) [Size](https://learn.microsoft.com/dotnet/api/system.valuetuple\-system.int32,system.int32\-.size), [int](https://learn.microsoft.com/dotnet/api/system.int32) [Sign](https://learn.microsoft.com/dotnet/api/system.valuetuple\-system.int32,system.int32\-.sign)\)

### <a id="DndMcpAICsharpFun_Features_Dice_RollBuffs_Label_DndMcpAICsharpFun_Features_Dice_RollBuff_"></a> Label\(RollBuff\)

```csharp
public static string Label(RollBuff buff)
```

#### Parameters

`buff` [RollBuff](DndMcpAICsharpFun.Features.Dice.RollBuff.md)

#### Returns

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_Dice_RollBuffs_Text_DndMcpAICsharpFun_Features_Dice_RollBuff_System_Int32_"></a> Text\(RollBuff, int\)

"Bless 1d4: 3", "Bane 1d4: −2".

```csharp
public static string Text(RollBuff buff, int face)
```

#### Parameters

`buff` [RollBuff](DndMcpAICsharpFun.Features.Dice.RollBuff.md)

`face` [int](https://learn.microsoft.com/dotnet/api/system.int32)

#### Returns

 [string](https://learn.microsoft.com/dotnet/api/system.string)

