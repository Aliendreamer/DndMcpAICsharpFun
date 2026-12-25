# <a id="DndMcpAICsharpFun_Features_Campaigns_HeroSpellLoadoutRepository"></a> Class HeroSpellLoadoutRepository

Namespace: [DndMcpAICsharpFun.Features.Campaigns](DndMcpAICsharpFun.Features.Campaigns.md)  
Assembly: DndMcpAICsharpFun.dll  

A hero's spell loadouts. Row-level security decides who reads (whoever can read the hero's snapshots) and who writes
(the hero's owner while the campaign is live); a refusal reads as `NotAllowed`, never as an error.

```csharp
public sealed class HeroSpellLoadoutRepository
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[HeroSpellLoadoutRepository](DndMcpAICsharpFun.Features.Campaigns.HeroSpellLoadoutRepository.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Campaigns_HeroSpellLoadoutRepository__ctor_Microsoft_EntityFrameworkCore_IDbContextFactory_DndMcpAICsharpFun_Infrastructure_Persistence_AppDbContext__System_TimeProvider_DndMcpAICsharpFun_Features_Live_ILiveAnnouncer_"></a> HeroSpellLoadoutRepository\(IDbContextFactory<AppDbContext\>, TimeProvider, ILiveAnnouncer?\)

A hero's spell loadouts. Row-level security decides who reads (whoever can read the hero's snapshots) and who writes
(the hero's owner while the campaign is live); a refusal reads as `NotAllowed`, never as an error.

```csharp
public HeroSpellLoadoutRepository(IDbContextFactory<AppDbContext> dbf, TimeProvider time, ILiveAnnouncer? live = null)
```

#### Parameters

`dbf` [IDbContextFactory](https://learn.microsoft.com/dotnet/api/microsoft.entityframeworkcore.idbcontextfactory\-1)<[AppDbContext](DndMcpAICsharpFun.Infrastructure.Persistence.AppDbContext.md)\>

`time` [TimeProvider](https://learn.microsoft.com/dotnet/api/system.timeprovider)

`live` [ILiveAnnouncer](DndMcpAICsharpFun.Features.Live.ILiveAnnouncer.md)?

## Fields

### <a id="DndMcpAICsharpFun_Features_Campaigns_HeroSpellLoadoutRepository_Busy"></a> Busy

```csharp
public const string Busy = "Another change was made at the same time; try again."
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_Campaigns_HeroSpellLoadoutRepository_MaxLoadoutsPerHero"></a> MaxLoadoutsPerHero

```csharp
public const int MaxLoadoutsPerHero = 10
```

#### Field Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Features_Campaigns_HeroSpellLoadoutRepository_MaxNameLength"></a> MaxNameLength

```csharp
public const int MaxNameLength = 60
```

#### Field Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Features_Campaigns_HeroSpellLoadoutRepository_MaxSpellsPerLoadout"></a> MaxSpellsPerLoadout

```csharp
public const int MaxSpellsPerLoadout = 100
```

#### Field Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Features_Campaigns_HeroSpellLoadoutRepository_NameRequired"></a> NameRequired

```csharp
public const string NameRequired = "Give the loadout a name."
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_Campaigns_HeroSpellLoadoutRepository_NameTaken"></a> NameTaken

```csharp
public const string NameTaken = "This hero already has a loadout with that name."
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_Campaigns_HeroSpellLoadoutRepository_NameTooLong"></a> NameTooLong

```csharp
public const string NameTooLong = "A loadout name is at most 60 characters."
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_Campaigns_HeroSpellLoadoutRepository_NotAllowed"></a> NotAllowed

```csharp
public const string NotAllowed = "You cannot change this hero's loadouts."
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_Campaigns_HeroSpellLoadoutRepository_NotFound"></a> NotFound

```csharp
public const string NotFound = "That loadout does not exist."
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_Campaigns_HeroSpellLoadoutRepository_TooManyLoadouts"></a> TooManyLoadouts

```csharp
public const string TooManyLoadouts = "A hero can have at most 10 loadouts."
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_Campaigns_HeroSpellLoadoutRepository_TooManySpells"></a> TooManySpells

```csharp
public const string TooManySpells = "A loadout can hold at most 100 spells."
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

## Methods

### <a id="DndMcpAICsharpFun_Features_Campaigns_HeroSpellLoadoutRepository_ActivateAsync_System_Int64_System_Threading_CancellationToken_"></a> ActivateAsync\(long, CancellationToken\)

Makes this loadout the hero's only active one, in one transaction.

```csharp
public Task<LoadoutResult> ActivateAsync(long loadoutId, CancellationToken ct)
```

#### Parameters

`loadoutId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[LoadoutResult](DndMcpAICsharpFun.Features.Campaigns.LoadoutResult.md)\>

### <a id="DndMcpAICsharpFun_Features_Campaigns_HeroSpellLoadoutRepository_CreateAsync_System_Int64_System_String_System_Collections_Generic_IReadOnlyList_System_String__System_Threading_CancellationToken_"></a> CreateAsync\(long, string, IReadOnlyList<string\>, CancellationToken\)

```csharp
public Task<LoadoutResult> CreateAsync(long heroId, string name, IReadOnlyList<string> spells, CancellationToken ct)
```

#### Parameters

`heroId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`name` [string](https://learn.microsoft.com/dotnet/api/system.string)

`spells` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[LoadoutResult](DndMcpAICsharpFun.Features.Campaigns.LoadoutResult.md)\>

### <a id="DndMcpAICsharpFun_Features_Campaigns_HeroSpellLoadoutRepository_DeactivateAsync_System_Int64_System_Threading_CancellationToken_"></a> DeactivateAsync\(long, CancellationToken\)

Leaves the hero with no active loadout. The result's Id is the loadout switched off (null when none was active).

```csharp
public Task<LoadoutResult> DeactivateAsync(long heroId, CancellationToken ct)
```

#### Parameters

`heroId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[LoadoutResult](DndMcpAICsharpFun.Features.Campaigns.LoadoutResult.md)\>

### <a id="DndMcpAICsharpFun_Features_Campaigns_HeroSpellLoadoutRepository_DeleteAsync_System_Int64_System_Threading_CancellationToken_"></a> DeleteAsync\(long, CancellationToken\)

```csharp
public Task<LoadoutResult> DeleteAsync(long loadoutId, CancellationToken ct)
```

#### Parameters

`loadoutId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[LoadoutResult](DndMcpAICsharpFun.Features.Campaigns.LoadoutResult.md)\>

### <a id="DndMcpAICsharpFun_Features_Campaigns_HeroSpellLoadoutRepository_ListAsync_System_Int64_System_Threading_CancellationToken_"></a> ListAsync\(long, CancellationToken\)

The hero's loadouts, oldest first; empty when the caller cannot see the hero.

```csharp
public Task<IReadOnlyList<SpellLoadoutView>> ListAsync(long heroId, CancellationToken ct)
```

#### Parameters

`heroId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[SpellLoadoutView](DndMcpAICsharpFun.Features.Campaigns.SpellLoadoutView.md)\>\>

### <a id="DndMcpAICsharpFun_Features_Campaigns_HeroSpellLoadoutRepository_RenameAsync_System_Int64_System_String_System_Threading_CancellationToken_"></a> RenameAsync\(long, string, CancellationToken\)

```csharp
public Task<LoadoutResult> RenameAsync(long loadoutId, string name, CancellationToken ct)
```

#### Parameters

`loadoutId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`name` [string](https://learn.microsoft.com/dotnet/api/system.string)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[LoadoutResult](DndMcpAICsharpFun.Features.Campaigns.LoadoutResult.md)\>

### <a id="DndMcpAICsharpFun_Features_Campaigns_HeroSpellLoadoutRepository_SetSpellsAsync_System_Int64_System_Collections_Generic_IReadOnlyList_System_String__System_Threading_CancellationToken_"></a> SetSpellsAsync\(long, IReadOnlyList<string\>, CancellationToken\)

```csharp
public Task<LoadoutResult> SetSpellsAsync(long loadoutId, IReadOnlyList<string> spells, CancellationToken ct)
```

#### Parameters

`loadoutId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`spells` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[LoadoutResult](DndMcpAICsharpFun.Features.Campaigns.LoadoutResult.md)\>

### <a id="DndMcpAICsharpFun_Features_Campaigns_HeroSpellLoadoutRepository_UnknownSpell_System_String_"></a> UnknownSpell\(string\)

```csharp
public static string UnknownSpell(string spell)
```

#### Parameters

`spell` [string](https://learn.microsoft.com/dotnet/api/system.string)

#### Returns

 [string](https://learn.microsoft.com/dotnet/api/system.string)

