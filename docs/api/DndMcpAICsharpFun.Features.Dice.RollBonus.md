# <a id="DndMcpAICsharpFun_Features_Dice_RollBonus"></a> Class RollBonus

Namespace: [DndMcpAICsharpFun.Features.Dice](DndMcpAICsharpFun.Features.Dice.md)  
Assembly: DndMcpAICsharpFun.dll  

A bonus with the parts it is made of; <code class="paramref">Value</code> null means "bonus unknown".

```csharp
public sealed record RollBonus : IEquatable<RollBonus>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[RollBonus](DndMcpAICsharpFun.Features.Dice.RollBonus.md)

#### Implements

[IEquatable<RollBonus\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Dice_RollBonus__ctor_System_Nullable_System_Int32__System_Collections_Generic_IReadOnlyList_System_String__"></a> RollBonus\(int?, IReadOnlyList<string\>\)

A bonus with the parts it is made of; <code class="paramref">Value</code> null means "bonus unknown".

```csharp
public RollBonus(int? Value, IReadOnlyList<string> Parts)
```

#### Parameters

`Value` [int](https://learn.microsoft.com/dotnet/api/system.int32)?

`Parts` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>

## Properties

### <a id="DndMcpAICsharpFun_Features_Dice_RollBonus_Parts"></a> Parts

```csharp
public IReadOnlyList<string> Parts { get; init; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>

### <a id="DndMcpAICsharpFun_Features_Dice_RollBonus_Value"></a> Value

```csharp
public int? Value { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)?

