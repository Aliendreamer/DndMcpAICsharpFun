# <a id="DndMcpAICsharpFun_Features_Resolution_MulticlassSlotTableSeeder"></a> Class MulticlassSlotTableSeeder

Namespace: [DndMcpAICsharpFun.Features.Resolution](DndMcpAICsharpFun.Features.Resolution.md)  
Assembly: DndMcpAICsharpFun.dll  

Idempotently seeds the PHB Multiclass Spellcaster combined-level → spell-slots table into
`StructuredTable` so multiclass slot resolution can cite a real provenance ref,
exactly as slice-1's breath-weapon path cites its projected table.

```csharp
public sealed class MulticlassSlotTableSeeder
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[MulticlassSlotTableSeeder](DndMcpAICsharpFun.Features.Resolution.MulticlassSlotTableSeeder.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Resolution_MulticlassSlotTableSeeder__ctor_Microsoft_EntityFrameworkCore_IDbContextFactory_DndMcpAICsharpFun_Infrastructure_Persistence_AppDbContext__"></a> MulticlassSlotTableSeeder\(IDbContextFactory<AppDbContext\>\)

Idempotently seeds the PHB Multiclass Spellcaster combined-level → spell-slots table into
`StructuredTable` so multiclass slot resolution can cite a real provenance ref,
exactly as slice-1's breath-weapon path cites its projected table.

```csharp
public MulticlassSlotTableSeeder(IDbContextFactory<AppDbContext> dbf)
```

#### Parameters

`dbf` [IDbContextFactory](https://learn.microsoft.com/dotnet/api/microsoft.entityframeworkcore.idbcontextfactory\-1)<[AppDbContext](DndMcpAICsharpFun.Infrastructure.Persistence.AppDbContext.md)\>

## Fields

### <a id="DndMcpAICsharpFun_Features_Resolution_MulticlassSlotTableSeeder_HalfCasterTableId"></a> HalfCasterTableId

```csharp
public const string HalfCasterTableId = "phb14.table.half-caster-slots"
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_Resolution_MulticlassSlotTableSeeder_HalfCasterTableId2024"></a> HalfCasterTableId2024

```csharp
public const string HalfCasterTableId2024 = "phb24.table.half-caster-slots"
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_Resolution_MulticlassSlotTableSeeder_SeededTableIds"></a> SeededTableIds

Every table id this seeder writes; the book projector must not treat them as orphans.

```csharp
public static readonly IReadOnlySet<string> SeededTableIds
```

#### Field Value

 [IReadOnlySet](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlyset\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>

### <a id="DndMcpAICsharpFun_Features_Resolution_MulticlassSlotTableSeeder_TableId"></a> TableId

```csharp
public const string TableId = "phb14.table.multiclass-spellcaster"
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_Resolution_MulticlassSlotTableSeeder_TableId2024"></a> TableId2024

```csharp
public const string TableId2024 = "phb24.table.multiclass-spellcaster"
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_Resolution_MulticlassSlotTableSeeder_ThirdCasterTableId"></a> ThirdCasterTableId

```csharp
public const string ThirdCasterTableId = "phb14.table.third-caster-slots"
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_Resolution_MulticlassSlotTableSeeder_ThirdCasterTableId2024"></a> ThirdCasterTableId2024

```csharp
public const string ThirdCasterTableId2024 = "phb24.table.third-caster-slots"
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

## Methods

### <a id="DndMcpAICsharpFun_Features_Resolution_MulticlassSlotTableSeeder_SeedAsync_System_Threading_CancellationToken_"></a> SeedAsync\(CancellationToken\)

```csharp
public Task SeedAsync(CancellationToken ct)
```

#### Parameters

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task)

### <a id="DndMcpAICsharpFun_Features_Resolution_MulticlassSlotTableSeeder_SlotsForCasterLevel_DndMcpAICsharpFun_Features_Resolution_MulticlassSpellcasting_SlotSource_DndMcpAICsharpFun_Domain_DndVersion_"></a> SlotsForCasterLevel\(SlotSource, DndVersion\)

Per-spell-level (1..9) slot counts for a resolved caster source, or all-zero
for a non-caster / out-of-range level. Reads the same PHB arrays this class seeds.

```csharp
public static int[] SlotsForCasterLevel(MulticlassSpellcasting.SlotSource src, DndVersion edition)
```

#### Parameters

`src` [MulticlassSpellcasting](DndMcpAICsharpFun.Features.Resolution.MulticlassSpellcasting.md).[SlotSource](DndMcpAICsharpFun.Features.Resolution.MulticlassSpellcasting.SlotSource.md)

`edition` [DndVersion](DndMcpAICsharpFun.Domain.DndVersion.md)

#### Returns

 [int](https://learn.microsoft.com/dotnet/api/system.int32)\[\]

### <a id="DndMcpAICsharpFun_Features_Resolution_MulticlassSlotTableSeeder_TableIdFor_DndMcpAICsharpFun_Features_Resolution_MulticlassSpellcasting_SlotKind_DndMcpAICsharpFun_Domain_DndVersion_"></a> TableIdFor\(SlotKind, DndVersion\)

```csharp
public static string TableIdFor(MulticlassSpellcasting.SlotKind kind, DndVersion edition)
```

#### Parameters

`kind` [MulticlassSpellcasting](DndMcpAICsharpFun.Features.Resolution.MulticlassSpellcasting.md).[SlotKind](DndMcpAICsharpFun.Features.Resolution.MulticlassSpellcasting.SlotKind.md)

`edition` [DndVersion](DndMcpAICsharpFun.Domain.DndVersion.md)

#### Returns

 [string](https://learn.microsoft.com/dotnet/api/system.string)

