# <a id="DndMcpAICsharpFun_Features_LevelUp_IClassDataSource"></a> Interface IClassDataSource

Namespace: [DndMcpAICsharpFun.Features.LevelUp](DndMcpAICsharpFun.Features.LevelUp.md)  
Assembly: DndMcpAICsharpFun.dll  

Cached class data for the level-up engine: class, subclass and cited option lists, all from the corpus.

```csharp
public interface IClassDataSource
```

## Methods

### <a id="DndMcpAICsharpFun_Features_LevelUp_IClassDataSource_GetAdvancementAsync_DndMcpAICsharpFun_Domain_DndVersion_System_Threading_CancellationToken_"></a> GetAdvancementAsync\(DndVersion, CancellationToken\)

The experience points a hero needs for each level (1..20) in the edition's advancement table, read from
the books; null when the table is not on file. Sources without the data need not override this.

```csharp
Task<IReadOnlyDictionary<int, int>?> GetAdvancementAsync(DndVersion edition, CancellationToken ct)
```

#### Parameters

`edition` [DndVersion](DndMcpAICsharpFun.Domain.DndVersion.md)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[IReadOnlyDictionary](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary\-2)<[int](https://learn.microsoft.com/dotnet/api/system.int32), [int](https://learn.microsoft.com/dotnet/api/system.int32)\>?\>

### <a id="DndMcpAICsharpFun_Features_LevelUp_IClassDataSource_GetClassAsync_System_String_DndMcpAICsharpFun_Domain_DndVersion_System_Threading_CancellationToken_"></a> GetClassAsync\(string, DndVersion, CancellationToken\)

The class of that exact name and edition, or null when the corpus lacks it.

```csharp
Task<ClassData?> GetClassAsync(string className, DndVersion edition, CancellationToken ct)
```

#### Parameters

`className` [string](https://learn.microsoft.com/dotnet/api/system.string)

`edition` [DndVersion](DndMcpAICsharpFun.Domain.DndVersion.md)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[ClassData](DndMcpAICsharpFun.Features.LevelUp.ClassData.md)?\>

### <a id="DndMcpAICsharpFun_Features_LevelUp_IClassDataSource_GetHpPerLevelAsync_DndMcpAICsharpFun_Domain_Entities_EntityType_System_String_DndMcpAICsharpFun_Domain_DndVersion_System_Threading_CancellationToken_"></a> GetHpPerLevelAsync\(EntityType, string, DndVersion, CancellationToken\)

The extra hit points per level the books give the feat, race, subrace or subclass of that exact name;
null when it gives none (or is not on file). Sources without the data need not override this.

```csharp
Task<HpPerLevel?> GetHpPerLevelAsync(EntityType type, string name, DndVersion edition, CancellationToken ct)
```

#### Parameters

`type` [EntityType](DndMcpAICsharpFun.Domain.Entities.EntityType.md)

`name` [string](https://learn.microsoft.com/dotnet/api/system.string)

`edition` [DndVersion](DndMcpAICsharpFun.Domain.DndVersion.md)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[HpPerLevel](DndMcpAICsharpFun.Features.LevelUp.HpPerLevel.md)?\>

### <a id="DndMcpAICsharpFun_Features_LevelUp_IClassDataSource_GetMagicItemAsync_System_String_DndMcpAICsharpFun_Domain_DndVersion_System_Threading_CancellationToken_"></a> GetMagicItemAsync\(string, DndVersion, CancellationToken\)

The bonuses of the magic item of that exact name and edition; null when no such item is on file.
Sources without the data need not override this.

```csharp
Task<MagicItemBonuses?> GetMagicItemAsync(string name, DndVersion edition, CancellationToken ct)
```

#### Parameters

`name` [string](https://learn.microsoft.com/dotnet/api/system.string)

`edition` [DndVersion](DndMcpAICsharpFun.Domain.DndVersion.md)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[MagicItemBonuses](DndMcpAICsharpFun.Features.LevelUp.MagicItemBonuses.md)?\>

### <a id="DndMcpAICsharpFun_Features_LevelUp_IClassDataSource_GetSubclassAsync_System_String_DndMcpAICsharpFun_Domain_DndVersion_System_Threading_CancellationToken_"></a> GetSubclassAsync\(string, DndVersion, CancellationToken\)

The subclass of that exact name and edition, or null when the corpus lacks it.

```csharp
Task<SubclassFields?> GetSubclassAsync(string subclass, DndVersion edition, CancellationToken ct)
```

#### Parameters

`subclass` [string](https://learn.microsoft.com/dotnet/api/system.string)

`edition` [DndVersion](DndMcpAICsharpFun.Domain.DndVersion.md)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[SubclassFields](DndMcpAICsharpFun.Domain.Entities.Fields.SubclassFields.md)?\>

### <a id="DndMcpAICsharpFun_Features_LevelUp_IClassDataSource_OptionsAsync_DndMcpAICsharpFun_Features_LevelUp_ChoiceListKind_System_String_System_Int32_DndMcpAICsharpFun_Domain_DndVersion_System_Threading_CancellationToken_"></a> OptionsAsync\(ChoiceListKind, string, int, DndVersion, CancellationToken\)

The cited options of a kind. <code class="paramref">className</code> and <code class="paramref">spellLevel</code> matter for some kinds only.

```csharp
Task<IReadOnlyList<CitedOption>> OptionsAsync(ChoiceListKind kind, string className, int spellLevel, DndVersion edition, CancellationToken ct)
```

#### Parameters

`kind` [ChoiceListKind](DndMcpAICsharpFun.Features.LevelUp.ChoiceListKind.md)

`className` [string](https://learn.microsoft.com/dotnet/api/system.string)

`spellLevel` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`edition` [DndVersion](DndMcpAICsharpFun.Domain.DndVersion.md)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[CitedOption](DndMcpAICsharpFun.Features.CharacterAdvice.CitedOption.md)\>\>

