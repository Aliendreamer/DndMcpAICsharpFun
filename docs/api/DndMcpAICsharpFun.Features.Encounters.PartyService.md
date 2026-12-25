# <a id="DndMcpAICsharpFun_Features_Encounters_PartyService"></a> Class PartyService

Namespace: [DndMcpAICsharpFun.Features.Encounters](DndMcpAICsharpFun.Features.Encounters.md)  
Assembly: DndMcpAICsharpFun.dll  

The heroes a user may put in the party of the Encounter builder, read as the signed-in user: row-level security
decides what is readable, so a hero the user may not see is simply not offered (and falls away when a saved
encounter is loaded).

```csharp
public sealed class PartyService
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[PartyService](DndMcpAICsharpFun.Features.Encounters.PartyService.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Encounters_PartyService__ctor_DndMcpAICsharpFun_Features_Campaigns_HeroRepository_DndMcpAICsharpFun_Features_Campaigns_CampaignRepository_DndMcpAICsharpFun_Features_Dice_WeaponLookup_"></a> PartyService\(HeroRepository, CampaignRepository, WeaponLookup\)

The heroes a user may put in the party of the Encounter builder, read as the signed-in user: row-level security
decides what is readable, so a hero the user may not see is simply not offered (and falls away when a saved
encounter is loaded).

```csharp
public PartyService(HeroRepository heroes, CampaignRepository campaigns, WeaponLookup weapons)
```

#### Parameters

`heroes` [HeroRepository](DndMcpAICsharpFun.Features.Campaigns.HeroRepository.md)

`campaigns` [CampaignRepository](DndMcpAICsharpFun.Features.Campaigns.CampaignRepository.md)

`weapons` [WeaponLookup](DndMcpAICsharpFun.Features.Dice.WeaponLookup.md)

## Methods

### <a id="DndMcpAICsharpFun_Features_Encounters_PartyService_BuildAsync_DndMcpAICsharpFun_Domain_Hero_System_String_DndMcpAICsharpFun_Domain_DndVersion_System_Threading_CancellationToken_"></a> BuildAsync\(Hero, string?, DndVersion, CancellationToken\)

Builds one hero's party line from the latest sheet.

```csharp
public Task<PartyHero> BuildAsync(Hero hero, string? campaignName, DndVersion edition, CancellationToken ct)
```

#### Parameters

`hero` [Hero](DndMcpAICsharpFun.Domain.Hero.md)

`campaignName` [string](https://learn.microsoft.com/dotnet/api/system.string)?

`edition` [DndVersion](DndMcpAICsharpFun.Domain.DndVersion.md)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[PartyHero](DndMcpAICsharpFun.Features.Encounters.PartyHero.md)\>

### <a id="DndMcpAICsharpFun_Features_Encounters_PartyService_ByIdsAsync_System_Int64_System_Collections_Generic_IEnumerable_System_Int64__System_Threading_CancellationToken_"></a> ByIdsAsync\(long, IEnumerable<long\>, CancellationToken\)

The named heroes the user may read now, in the order asked; the others are left out.

```csharp
public Task<IReadOnlyList<PartyHero>> ByIdsAsync(long userId, IEnumerable<long> heroIds, CancellationToken ct)
```

#### Parameters

`userId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`heroIds` [IEnumerable](https://learn.microsoft.com/dotnet/api/system.collections.generic.ienumerable\-1)<[long](https://learn.microsoft.com/dotnet/api/system.int64)\>

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[PartyHero](DndMcpAICsharpFun.Features.Encounters.PartyHero.md)\>\>

### <a id="DndMcpAICsharpFun_Features_Encounters_PartyService_CampaignHeroesAsync_System_Int64_System_Int64_System_Threading_CancellationToken_"></a> CampaignHeroesAsync\(long, long, CancellationToken\)

The party of a campaign the user may see (empty without a role in it).

```csharp
public Task<IReadOnlyList<PartyHero>> CampaignHeroesAsync(long campaignId, long userId, CancellationToken ct)
```

#### Parameters

`campaignId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`userId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[PartyHero](DndMcpAICsharpFun.Features.Encounters.PartyHero.md)\>\>

### <a id="DndMcpAICsharpFun_Features_Encounters_PartyService_CampaignsAsync_System_Int64_"></a> CampaignsAsync\(long\)

The campaigns the user is an accepted member of.

```csharp
public Task<IReadOnlyList<PartyCampaign>> CampaignsAsync(long userId)
```

#### Parameters

`userId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[PartyCampaign](DndMcpAICsharpFun.Features.Encounters.PartyCampaign.md)\>\>

### <a id="DndMcpAICsharpFun_Features_Encounters_PartyService_MyHeroesAsync_System_Int64_"></a> MyHeroesAsync\(long\)

All of the user's own heroes, by campaign then name.

```csharp
public Task<IReadOnlyList<PartyChoice>> MyHeroesAsync(long userId)
```

#### Parameters

`userId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[PartyChoice](DndMcpAICsharpFun.Features.Encounters.PartyChoice.md)\>\>

