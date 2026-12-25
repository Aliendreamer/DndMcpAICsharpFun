# <a id="DndMcpAICsharpFun_Features_StartingGear_StartingGearBook"></a> Class StartingGearBook

Namespace: [DndMcpAICsharpFun.Features.StartingGear](DndMcpAICsharpFun.Features.StartingGear.md)  
Assembly: DndMcpAICsharpFun.dll  

Every starting package and magic item guide of the books on file.

```csharp
public sealed class StartingGearBook
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[StartingGearBook](DndMcpAICsharpFun.Features.StartingGear.StartingGearBook.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_StartingGear_StartingGearBook__ctor_System_Collections_Generic_IReadOnlyList_DndMcpAICsharpFun_Domain_StartingEquipmentRow__System_Collections_Generic_IReadOnlyList_DndMcpAICsharpFun_Domain_MagicItemGuideRow__"></a> StartingGearBook\(IReadOnlyList<StartingEquipmentRow\>, IReadOnlyList<MagicItemGuideRow\>\)

Every starting package and magic item guide of the books on file.

```csharp
public StartingGearBook(IReadOnlyList<StartingEquipmentRow> packages, IReadOnlyList<MagicItemGuideRow> guide)
```

#### Parameters

`packages` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[StartingEquipmentRow](DndMcpAICsharpFun.Domain.StartingEquipmentRow.md)\>

`guide` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[MagicItemGuideRow](DndMcpAICsharpFun.Domain.MagicItemGuideRow.md)\>

## Methods

### <a id="DndMcpAICsharpFun_Features_StartingGear_StartingGearBook_GuideFor_DndMcpAICsharpFun_Domain_DndVersion_System_Int32_"></a> GuideFor\(DndVersion, int\)

The rows for a hero of this level: one, or one for each kind of campaign; empty when the books suggest nothing.

```csharp
public IReadOnlyList<MagicItemGuideRow> GuideFor(DndVersion edition, int level)
```

#### Parameters

`edition` [DndVersion](DndMcpAICsharpFun.Domain.DndVersion.md)

`level` [int](https://learn.microsoft.com/dotnet/api/system.int32)

#### Returns

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[MagicItemGuideRow](DndMcpAICsharpFun.Domain.MagicItemGuideRow.md)\>

### <a id="DndMcpAICsharpFun_Features_StartingGear_StartingGearBook_HasGuide_DndMcpAICsharpFun_Domain_DndVersion_"></a> HasGuide\(DndVersion\)

The books of the edition have a guide at all.

```csharp
public bool HasGuide(DndVersion edition)
```

#### Parameters

`edition` [DndVersion](DndMcpAICsharpFun.Domain.DndVersion.md)

#### Returns

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_Features_StartingGear_StartingGearBook_Of_DndMcpAICsharpFun_Domain_DndVersion_System_String_System_String_System_String_"></a> Of\(DndVersion, string, string, string?\)

What the books give. A background is the one of <code class="paramref">backgroundSource</code>, or without a source, and
always for a class, the core book's before another's.

```csharp
public StartingPackages Of(DndVersion edition, string className, string background, string? backgroundSource)
```

#### Parameters

`edition` [DndVersion](DndMcpAICsharpFun.Domain.DndVersion.md)

`className` [string](https://learn.microsoft.com/dotnet/api/system.string)

`background` [string](https://learn.microsoft.com/dotnet/api/system.string)

`backgroundSource` [string](https://learn.microsoft.com/dotnet/api/system.string)?

#### Returns

 [StartingPackages](DndMcpAICsharpFun.Features.StartingGear.StartingPackages.md)

