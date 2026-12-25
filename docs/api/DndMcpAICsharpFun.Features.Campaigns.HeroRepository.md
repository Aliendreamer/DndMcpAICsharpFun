# <a id="DndMcpAICsharpFun_Features_Campaigns_HeroRepository"></a> Class HeroRepository

Namespace: [DndMcpAICsharpFun.Features.Campaigns](DndMcpAICsharpFun.Features.Campaigns.md)  
Assembly: DndMcpAICsharpFun.dll  

Heroes behind the campaign access gate; a hero the caller may not see or change reads as not found.

```csharp
public sealed class HeroRepository
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[HeroRepository](DndMcpAICsharpFun.Features.Campaigns.HeroRepository.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Campaigns_HeroRepository__ctor_Microsoft_EntityFrameworkCore_IDbContextFactory_DndMcpAICsharpFun_Infrastructure_Persistence_AppDbContext__System_TimeProvider_DndMcpAICsharpFun_Features_Campaigns_Access_CampaignAccess_DndMcpAICsharpFun_Features_Live_ILiveAnnouncer_DndMcpAICsharpFun_Features_Combat_Live_IFightLateHeroes_"></a> HeroRepository\(IDbContextFactory<AppDbContext\>, TimeProvider, CampaignAccess, ILiveAnnouncer?, IFightLateHeroes?\)

Heroes behind the campaign access gate; a hero the caller may not see or change reads as not found.

```csharp
public HeroRepository(IDbContextFactory<AppDbContext> dbf, TimeProvider time, CampaignAccess access, ILiveAnnouncer? live = null, IFightLateHeroes? late = null)
```

#### Parameters

`dbf` [IDbContextFactory](https://learn.microsoft.com/dotnet/api/microsoft.entityframeworkcore.idbcontextfactory\-1)<[AppDbContext](DndMcpAICsharpFun.Infrastructure.Persistence.AppDbContext.md)\>

`time` [TimeProvider](https://learn.microsoft.com/dotnet/api/system.timeprovider)

`access` [CampaignAccess](DndMcpAICsharpFun.Features.Campaigns.Access.CampaignAccess.md)

`live` [ILiveAnnouncer](DndMcpAICsharpFun.Features.Live.ILiveAnnouncer.md)?

`late` [IFightLateHeroes](DndMcpAICsharpFun.Features.Combat.Live.IFightLateHeroes.md)?

## Fields

### <a id="DndMcpAICsharpFun_Features_Campaigns_HeroRepository_CopiedLabel"></a> CopiedLabel

The label of a copied hero's first version.

```csharp
public const string CopiedLabel = "Copied"
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

## Methods

### <a id="DndMcpAICsharpFun_Features_Campaigns_HeroRepository_CopyToCampaignAsync_System_Int64_System_Int64_System_String_System_Int64_"></a> CopyToCampaignAsync\(long, long, string, long\)

Copies a saved version of the user's own hero into a live campaign of the same edition where they are Owner,
Co-DM or Player: a new hero with that sheet, full hit points and nothing used up. The original is not touched. Only
the hero's owner may, also when its own campaign is archived; any other version reads as not found.

```csharp
public Task<HeroCopyResult> CopyToCampaignAsync(long snapshotId, long campaignId, string name, long userId)
```

#### Parameters

`snapshotId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`campaignId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`name` [string](https://learn.microsoft.com/dotnet/api/system.string)

`userId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[HeroCopyResult](DndMcpAICsharpFun.Features.Campaigns.HeroCopyResult.md)\>

### <a id="DndMcpAICsharpFun_Features_Campaigns_HeroRepository_CreateAsync_System_Int64_System_String_"></a> CreateAsync\(long, string\)

```csharp
[Obsolete("Test setup only; the UI brings heroes in with MoveToCampaignAsync")]
public Task<long> CreateAsync(long campaignId, string name)
```

#### Parameters

`campaignId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`name` [string](https://learn.microsoft.com/dotnet/api/system.string)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[long](https://learn.microsoft.com/dotnet/api/system.int64)\>

### <a id="DndMcpAICsharpFun_Features_Campaigns_HeroRepository_CreatePracticeAsync_System_Int64_System_String_DndMcpAICsharpFun_Domain_DndVersion_DndMcpAICsharpFun_Domain_CharacterSheet_System_String_System_Nullable_System_Int32__DndMcpAICsharpFun_Domain_HeroState_"></a> CreatePracticeAsync\(long, string, DndVersion, CharacterSheet, string, int?, HeroState?\)

Creates a hero with no campaign, owned by <code class="paramref">userId</code>, plus its first snapshot. An imported
<code class="paramref">state</code> is stored with them, so no hero exists with half its data.

```csharp
public Task<long> CreatePracticeAsync(long userId, string name, DndVersion edition, CharacterSheet sheet, string snapshotLabel = "Created", int? buildId = null, HeroState? state = null)
```

#### Parameters

`userId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`name` [string](https://learn.microsoft.com/dotnet/api/system.string)

`edition` [DndVersion](DndMcpAICsharpFun.Domain.DndVersion.md)

`sheet` [CharacterSheet](DndMcpAICsharpFun.Domain.CharacterSheet.md)

`snapshotLabel` [string](https://learn.microsoft.com/dotnet/api/system.string)

`buildId` [int](https://learn.microsoft.com/dotnet/api/system.int32)?

`state` [HeroState](DndMcpAICsharpFun.Domain.HeroState.md)?

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[long](https://learn.microsoft.com/dotnet/api/system.int64)\>

### <a id="DndMcpAICsharpFun_Features_Campaigns_HeroRepository_DeleteAsync_System_Int64_System_Int64_"></a> DeleteAsync\(long, long\)

Deletes a hero (and its snapshots) only if it is owned by
<code class="paramref">userId</code> — mirrors `DeleteAsync`'s ownership
scoping so this method is safe to wire up to a future "delete hero" endpoint (audit P3: this
used to take a bare hero id with no ownership check).

```csharp
public Task<HeroDeleteResult> DeleteAsync(long id, long userId)
```

#### Parameters

`id` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`userId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[HeroDeleteResult](DndMcpAICsharpFun.Features.Campaigns.HeroDeleteResult.md)\>

### <a id="DndMcpAICsharpFun_Features_Campaigns_HeroRepository_GetAllByUserAsync_System_Int64_"></a> GetAllByUserAsync\(long\)

```csharp
public Task<List<HeroWithCampaign>> GetAllByUserAsync(long userId)
```

#### Parameters

`userId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[List](https://learn.microsoft.com/dotnet/api/system.collections.generic.list\-1)<[HeroWithCampaign](DndMcpAICsharpFun.Domain.HeroWithCampaign.md)\>\>

### <a id="DndMcpAICsharpFun_Features_Campaigns_HeroRepository_GetByCampaignAsync_System_Int64_System_Int64_"></a> GetByCampaignAsync\(long, long\)

The campaign's heroes, empty when the caller has no role in it (nor admin).

```csharp
public Task<List<Hero>> GetByCampaignAsync(long campaignId, long userId)
```

#### Parameters

`campaignId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`userId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[List](https://learn.microsoft.com/dotnet/api/system.collections.generic.list\-1)<[Hero](DndMcpAICsharpFun.Domain.Hero.md)\>\>

### <a id="DndMcpAICsharpFun_Features_Campaigns_HeroRepository_GetByIdAsync_System_Int64_"></a> GetByIdAsync\(long\)

```csharp
public Task<Hero?> GetByIdAsync(long id)
```

#### Parameters

`id` [long](https://learn.microsoft.com/dotnet/api/system.int64)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[Hero](DndMcpAICsharpFun.Domain.Hero.md)?\>

### <a id="DndMcpAICsharpFun_Features_Campaigns_HeroRepository_GetForUserAsync_System_Int64_System_Int64_"></a> GetForUserAsync\(long, long\)

The hero plus its effective edition (campaign's, else the practice edition), only if owned by
<code class="paramref">userId</code>; null otherwise.

```csharp
public Task<(Hero Hero, DndVersion Edition)?> GetForUserAsync(long heroId, long userId)
```

#### Parameters

`heroId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`userId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<\([Hero](DndMcpAICsharpFun.Domain.Hero.md) [Hero](https://learn.microsoft.com/dotnet/api/system.valuetuple\-dndmcpaicsharpfun.domain.hero,dndmcpaicsharpfun.domain.dndversion\-.hero), [DndVersion](DndMcpAICsharpFun.Domain.DndVersion.md) [Edition](https://learn.microsoft.com/dotnet/api/system.valuetuple\-dndmcpaicsharpfun.domain.hero,dndmcpaicsharpfun.domain.dndversion\-.edition)\)?\>

### <a id="DndMcpAICsharpFun_Features_Campaigns_HeroRepository_GetPartyAsync_System_Int64_System_Int64_"></a> GetPartyAsync\(long, long\)

The party: the active heroes of `GetByCampaignAsync`.

```csharp
public Task<List<Hero>> GetPartyAsync(long campaignId, long userId)
```

#### Parameters

`campaignId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`userId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[List](https://learn.microsoft.com/dotnet/api/system.collections.generic.list\-1)<[Hero](DndMcpAICsharpFun.Domain.Hero.md)\>\>

### <a id="DndMcpAICsharpFun_Features_Campaigns_HeroRepository_GetPracticeHeroesAsync_System_Int64_DndMcpAICsharpFun_Domain_DndVersion_"></a> GetPracticeHeroesAsync\(long, DndVersion\)

The user's practice heroes of one edition (in no campaign), oldest first: what the Party tab's
"+ Add hero" offers for a campaign of that edition.

```csharp
public Task<List<Hero>> GetPracticeHeroesAsync(long userId, DndVersion edition)
```

#### Parameters

`userId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`edition` [DndVersion](DndMcpAICsharpFun.Domain.DndVersion.md)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[List](https://learn.microsoft.com/dotnet/api/system.collections.generic.list\-1)<[Hero](DndMcpAICsharpFun.Domain.Hero.md)\>\>

### <a id="DndMcpAICsharpFun_Features_Campaigns_HeroRepository_GetSnapshotAsync_System_Int64_"></a> GetSnapshotAsync\(long\)

```csharp
public Task<HeroSnapshot?> GetSnapshotAsync(long snapshotId)
```

#### Parameters

`snapshotId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[HeroSnapshot](DndMcpAICsharpFun.Domain.HeroSnapshot.md)?\>

### <a id="DndMcpAICsharpFun_Features_Campaigns_HeroRepository_GetSnapshotForUserAsync_System_Int64_System_Int64_"></a> GetSnapshotForUserAsync\(long, long\)

Loads a snapshot only if its hero is the caller's own, or the caller is Owner or Co-DM of the hero's
campaign (the access gate); null otherwise (per-user access to character-scoped resolution).

```csharp
public Task<HeroSnapshot?> GetSnapshotForUserAsync(long snapshotId, long userId)
```

#### Parameters

`snapshotId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`userId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[HeroSnapshot](DndMcpAICsharpFun.Domain.HeroSnapshot.md)?\>

### <a id="DndMcpAICsharpFun_Features_Campaigns_HeroRepository_GetSnapshotWithEditionForUserAsync_System_Int64_System_Int64_"></a> GetSnapshotWithEditionForUserAsync\(long, long\)

Like `GetSnapshotForUserAsync`, plus the owning campaign's edition.

```csharp
public Task<(HeroSnapshot Snapshot, DndVersion Edition)?> GetSnapshotWithEditionForUserAsync(long snapshotId, long userId)
```

#### Parameters

`snapshotId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`userId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<\([HeroSnapshot](DndMcpAICsharpFun.Domain.HeroSnapshot.md) [Snapshot](https://learn.microsoft.com/dotnet/api/system.valuetuple\-dndmcpaicsharpfun.domain.herosnapshot,dndmcpaicsharpfun.domain.dndversion\-.snapshot), [DndVersion](DndMcpAICsharpFun.Domain.DndVersion.md) [Edition](https://learn.microsoft.com/dotnet/api/system.valuetuple\-dndmcpaicsharpfun.domain.herosnapshot,dndmcpaicsharpfun.domain.dndversion\-.edition)\)?\>

### <a id="DndMcpAICsharpFun_Features_Campaigns_HeroRepository_GetSnapshotsAsync_System_Int64_System_Int64_"></a> GetSnapshotsAsync\(long, long\)

The snapshots of a hero owned by <code class="paramref">userId</code>; empty for another user's hero.

```csharp
public Task<List<HeroSnapshotMeta>> GetSnapshotsAsync(long userId, long heroId)
```

#### Parameters

`userId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`heroId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[List](https://learn.microsoft.com/dotnet/api/system.collections.generic.list\-1)<[HeroSnapshotMeta](DndMcpAICsharpFun.Domain.HeroSnapshotMeta.md)\>\>

### <a id="DndMcpAICsharpFun_Features_Campaigns_HeroRepository_GetVisibleAsync_System_Int64_System_Int64_"></a> GetVisibleAsync\(long, long\)

The hero plus its effective edition for any hero the caller may see: their own, or one in a campaign where
they hold a role (public watchers included). Row security hides the rest (a practice hero is its owner's alone), so
the filter has no user; whether the caller may edit is the access gate's decision, not this read's. Null when
the hero is hidden or does not exist.

```csharp
public Task<(Hero Hero, DndVersion Edition)?> GetVisibleAsync(long heroId, long userId)
```

#### Parameters

`heroId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`userId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<\([Hero](DndMcpAICsharpFun.Domain.Hero.md) [Hero](https://learn.microsoft.com/dotnet/api/system.valuetuple\-dndmcpaicsharpfun.domain.hero,dndmcpaicsharpfun.domain.dndversion\-.hero), [DndVersion](DndMcpAICsharpFun.Domain.DndVersion.md) [Edition](https://learn.microsoft.com/dotnet/api/system.valuetuple\-dndmcpaicsharpfun.domain.hero,dndmcpaicsharpfun.domain.dndversion\-.edition)\)?\>

### <a id="DndMcpAICsharpFun_Features_Campaigns_HeroRepository_GetVisibleSnapshotsAsync_System_Int64_System_Int64_"></a> GetVisibleSnapshotsAsync\(long, long\)

The snapshots of a hero the caller may see (`GetVisibleAsync`); empty when it is hidden.

```csharp
public Task<List<HeroSnapshotMeta>> GetVisibleSnapshotsAsync(long heroId, long userId)
```

#### Parameters

`heroId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`userId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[List](https://learn.microsoft.com/dotnet/api/system.collections.generic.list\-1)<[HeroSnapshotMeta](DndMcpAICsharpFun.Domain.HeroSnapshotMeta.md)\>\>

### <a id="DndMcpAICsharpFun_Features_Campaigns_HeroRepository_IsSessionUser_System_Int64_"></a> IsSessionUser\(long\)

True when <code class="paramref">userId</code> is the user this request or circuit runs as.

```csharp
public bool IsSessionUser(long userId)
```

#### Parameters

`userId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

#### Returns

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_Features_Campaigns_HeroRepository_MoveOutAsync_System_Int64_System_Int64_"></a> MoveOutAsync\(long, long\)

Takes the user's own hero out of its campaign back to practice, keeping the campaign's edition. Refused
(`Frozen`) when the campaign is archived; not found when the hero is not the caller's, is
in no campaign, or the caller may not change it there (a Viewer).

```csharp
public Task<MoveResult> MoveOutAsync(long heroId, long userId)
```

#### Parameters

`heroId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`userId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[MoveResult](DndMcpAICsharpFun.Features.Campaigns.MoveResult.md)\>

### <a id="DndMcpAICsharpFun_Features_Campaigns_HeroRepository_MoveToCampaignAsync_System_Int64_System_Int64_System_Int64_"></a> MoveToCampaignAsync\(long, long, long\)

Moves the user's own practice hero into a live campaign of the same edition where they are Owner,
Co-DM or Player. A campaign the user cannot see or play in reads as not found; an archived one is frozen.

```csharp
public Task<MoveResult> MoveToCampaignAsync(long heroId, long campaignId, long userId)
```

#### Parameters

`heroId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`campaignId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`userId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[MoveResult](DndMcpAICsharpFun.Features.Campaigns.MoveResult.md)\>

### <a id="DndMcpAICsharpFun_Features_Campaigns_HeroRepository_RepairSheetAsync_System_Int64_System_Int64_"></a> RepairSheetAsync\(long, long\)

Repairs a hero whose newest version can't be read: the newest older version that can be read is saved again
as the newest one, or an empty sheet when there is none. The broken version stays in the history, and what the hero
has used up stays as it is. Null, and nothing saved, when the newest version can be read. Who may save the hero may
repair it; anyone else gets `UnauthorizedAccessException`.

```csharp
public Task<SheetRepair?> RepairSheetAsync(long userId, long heroId)
```

#### Parameters

`userId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`heroId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[SheetRepair](DndMcpAICsharpFun.Features.Campaigns.SheetRepair.md)?\>

### <a id="DndMcpAICsharpFun_Features_Campaigns_HeroRepository_SaveFightHpAsync_System_Int64_System_Int32_System_Int32_System_Collections_Generic_IReadOnlyList_DndMcpAICsharpFun_Features_Combat_Condition__"></a> SaveFightHpAsync\(long, int, int, IReadOnlyList<Condition\>?\)

Writes the HP the DM approved at the end of an active fight onto the combatant's hero, whoever plays it.
The database checks the caller (Owner or Co-DM) and changes only the hero's current and temporary hit points and
<code class="paramref">conditions</code> (null: left as they are); false when it refused. At 0 hit points a hero that is not
stable is marked dead and has no conditions.

```csharp
public Task<bool> SaveFightHpAsync(long combatantId, int hp, int tempHp, IReadOnlyList<Condition>? conditions = null)
```

#### Parameters

`combatantId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`hp` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`tempHp` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`conditions` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[Condition](DndMcpAICsharpFun.Features.Combat.Condition.md)\>?

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[bool](https://learn.microsoft.com/dotnet/api/system.boolean)\>

### <a id="DndMcpAICsharpFun_Features_Campaigns_HeroRepository_SaveSnapshotAsync_System_Int64_System_Int64_System_Int32_System_String_DndMcpAICsharpFun_Domain_CharacterSheet_System_Nullable_System_Int64__"></a> SaveSnapshotAsync\(long, long, int, string, CharacterSheet, long?\)

Adds a snapshot to a hero the caller may change: their own, or (as Co-DM) the Owner's party hero. Any
other hero id, or a campaign frozen or hidden from the caller, throws `UnauthorizedAccessException`
and saves nothing; so does a hero in a running fight, with `HeroInFightException`.

```csharp
public Task SaveSnapshotAsync(long userId, long heroId, int sessionNumber, string sessionLabel, CharacterSheet sheet, long? basedOn = null)
```

#### Parameters

`userId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`heroId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`sessionNumber` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`sessionLabel` [string](https://learn.microsoft.com/dotnet/api/system.string)

`sheet` [CharacterSheet](DndMcpAICsharpFun.Domain.CharacterSheet.md)

`basedOn` [long](https://learn.microsoft.com/dotnet/api/system.int64)?

The id of the version the sheet was worked out from (0: the hero had none). When another one
was saved since, `HeroChangedException` is thrown and nothing is saved. Null saves over whatever is there,
except a sheet that can't be read (`UnreadableSheetException`).

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task)

### <a id="DndMcpAICsharpFun_Features_Campaigns_HeroRepository_SetBuildAsync_System_Int64_System_Int64_System_Nullable_System_Int32__"></a> SetBuildAsync\(long, long, int?\)

Links (or, with null, unlinks) the hero's followed build; false when the hero is not owned by
<code class="paramref">userId</code>.

```csharp
public Task<bool> SetBuildAsync(long heroId, long userId, int? buildId)
```

#### Parameters

`heroId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`userId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`buildId` [int](https://learn.microsoft.com/dotnet/api/system.int32)?

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[bool](https://learn.microsoft.com/dotnet/api/system.boolean)\>

