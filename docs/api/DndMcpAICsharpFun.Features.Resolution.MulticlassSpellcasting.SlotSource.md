# <a id="DndMcpAICsharpFun_Features_Resolution_MulticlassSpellcasting_SlotSource"></a> Class MulticlassSpellcasting.SlotSource

Namespace: [DndMcpAICsharpFun.Features.Resolution](DndMcpAICsharpFun.Features.Resolution.md)  
Assembly: DndMcpAICsharpFun.dll  

Which slot table a character reads and at what level: multiclass = combined-caster-level
table; half/third = the single-class Paladin/Ranger or EK/AT progression at the class's own level;
none = no non-pact spellcasting class. Warlock (Pact) is never counted here.

```csharp
public sealed record MulticlassSpellcasting.SlotSource : IEquatable<MulticlassSpellcasting.SlotSource>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[MulticlassSpellcasting.SlotSource](DndMcpAICsharpFun.Features.Resolution.MulticlassSpellcasting.SlotSource.md)

#### Implements

[IEquatable<MulticlassSpellcasting.SlotSource\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Resolution_MulticlassSpellcasting_SlotSource__ctor_DndMcpAICsharpFun_Features_Resolution_MulticlassSpellcasting_SlotKind_System_Int32_"></a> SlotSource\(SlotKind, int\)

Which slot table a character reads and at what level: multiclass = combined-caster-level
table; half/third = the single-class Paladin/Ranger or EK/AT progression at the class's own level;
none = no non-pact spellcasting class. Warlock (Pact) is never counted here.

```csharp
public SlotSource(MulticlassSpellcasting.SlotKind Kind, int Level)
```

#### Parameters

`Kind` [MulticlassSpellcasting](DndMcpAICsharpFun.Features.Resolution.MulticlassSpellcasting.md).[SlotKind](DndMcpAICsharpFun.Features.Resolution.MulticlassSpellcasting.SlotKind.md)

`Level` [int](https://learn.microsoft.com/dotnet/api/system.int32)

## Properties

### <a id="DndMcpAICsharpFun_Features_Resolution_MulticlassSpellcasting_SlotSource_Kind"></a> Kind

```csharp
public MulticlassSpellcasting.SlotKind Kind { get; init; }
```

#### Property Value

 [MulticlassSpellcasting](DndMcpAICsharpFun.Features.Resolution.MulticlassSpellcasting.md).[SlotKind](DndMcpAICsharpFun.Features.Resolution.MulticlassSpellcasting.SlotKind.md)

### <a id="DndMcpAICsharpFun_Features_Resolution_MulticlassSpellcasting_SlotSource_Level"></a> Level

```csharp
public int Level { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

