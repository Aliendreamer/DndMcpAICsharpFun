# <a id="DndMcpAICsharpFun_Features_Dice_WeaponLookup"></a> Class WeaponLookup

Namespace: [DndMcpAICsharpFun.Features.Dice](DndMcpAICsharpFun.Features.Dice.md)  
Assembly: DndMcpAICsharpFun.dll  

Finds the weapon data (category, damage dice, finesse, ranged) of the weapons in a hero's equipment, in the
entity store. An equipment text matches every weapon name it contains as whole words, ignoring case, singular or
plural, the longest name first ("Light crossbow and 20 bolts" is a Light Crossbow); both orders of "Crossbow, light"
match, and a magic bonus beside the name ("Longsword +1", "+1 Longsword") gives a magic variant. The edition's weapon
list is cached for an hour; an empty list only briefly.

```csharp
public sealed class WeaponLookup
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[WeaponLookup](DndMcpAICsharpFun.Features.Dice.WeaponLookup.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Dice_WeaponLookup__ctor_DndMcpAICsharpFun_Features_Retrieval_Entities_IEntityRetrievalService_ZiggyCreatures_Caching_Fusion_IFusionCache_System_Nullable_System_TimeSpan__Microsoft_Extensions_Logging_ILogger_DndMcpAICsharpFun_Features_Dice_WeaponLookup__"></a> WeaponLookup\(IEntityRetrievalService, IFusionCache, TimeSpan?, ILogger<WeaponLookup\>?\)

Finds the weapon data (category, damage dice, finesse, ranged) of the weapons in a hero's equipment, in the
entity store. An equipment text matches every weapon name it contains as whole words, ignoring case, singular or
plural, the longest name first ("Light crossbow and 20 bolts" is a Light Crossbow); both orders of "Crossbow, light"
match, and a magic bonus beside the name ("Longsword +1", "+1 Longsword") gives a magic variant. The edition's weapon
list is cached for an hour; an empty list only briefly.

```csharp
public WeaponLookup(IEntityRetrievalService retrieval, IFusionCache cache, TimeSpan? emptyDuration = null, ILogger<WeaponLookup>? logger = null)
```

#### Parameters

`retrieval` [IEntityRetrievalService](DndMcpAICsharpFun.Features.Retrieval.Entities.IEntityRetrievalService.md)

`cache` IFusionCache

`emptyDuration` [TimeSpan](https://learn.microsoft.com/dotnet/api/system.timespan)?

`logger` [ILogger](https://learn.microsoft.com/dotnet/api/microsoft.extensions.logging.ilogger\-1)<[WeaponLookup](DndMcpAICsharpFun.Features.Dice.WeaponLookup.md)\>?

## Fields

### <a id="DndMcpAICsharpFun_Features_Dice_WeaponLookup_CacheDuration"></a> CacheDuration

```csharp
public static readonly TimeSpan CacheDuration
```

#### Field Value

 [TimeSpan](https://learn.microsoft.com/dotnet/api/system.timespan)

### <a id="DndMcpAICsharpFun_Features_Dice_WeaponLookup_CacheName"></a> CacheName

```csharp
public const string CacheName = "dice"
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_Dice_WeaponLookup_EmptyDuration"></a> EmptyDuration

```csharp
public static readonly TimeSpan EmptyDuration
```

#### Field Value

 [TimeSpan](https://learn.microsoft.com/dotnet/api/system.timespan)

## Methods

### <a id="DndMcpAICsharpFun_Features_Dice_WeaponLookup_ForEquipmentAsync_System_Collections_Generic_IReadOnlyList_System_String__DndMcpAICsharpFun_Domain_DndVersion_System_Threading_CancellationToken_"></a> ForEquipmentAsync\(IReadOnlyList<string\>, DndVersion, CancellationToken\)

The weapons the equipment names, in the order they are named, each once. Unknown text gives nothing.

```csharp
public Task<IReadOnlyList<WeaponInfo>> ForEquipmentAsync(IReadOnlyList<string> equipment, DndVersion edition, CancellationToken ct)
```

#### Parameters

`equipment` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>

`edition` [DndVersion](DndMcpAICsharpFun.Domain.DndVersion.md)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[WeaponInfo](DndMcpAICsharpFun.Features.Dice.WeaponInfo.md)\>\>

### <a id="DndMcpAICsharpFun_Features_Dice_WeaponLookup_Parse_DndMcpAICsharpFun_Domain_Entities_EntityEnvelope_"></a> Parse\(EntityEnvelope\)

A weapon envelope as a `WeaponInfo`; null when it has no damage (a Net).

```csharp
public static WeaponInfo? Parse(EntityEnvelope e)
```

#### Parameters

`e` [EntityEnvelope](DndMcpAICsharpFun.Domain.Entities.EntityEnvelope.md)

#### Returns

 [WeaponInfo](DndMcpAICsharpFun.Features.Dice.WeaponInfo.md)?

