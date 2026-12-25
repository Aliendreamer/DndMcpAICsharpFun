# <a id="DndMcpAICsharpFun_Features_Campaigns_Gifts_HeroGiftRepository"></a> Class HeroGiftRepository

Namespace: [DndMcpAICsharpFun.Features.Campaigns.Gifts](DndMcpAICsharpFun.Features.Campaigns.Gifts.md)  
Assembly: DndMcpAICsharpFun.dll  

The Owner or a Co-DM gives a magic item to an active hero of the campaign: one line more in its equipment, saved as a
new version by a checked database function, and one entry in the campaign's log. A look-only session throws
<code>LookOnlyException</code>.

```csharp
public sealed class HeroGiftRepository
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[HeroGiftRepository](DndMcpAICsharpFun.Features.Campaigns.Gifts.HeroGiftRepository.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Campaigns_Gifts_HeroGiftRepository__ctor_Microsoft_EntityFrameworkCore_IDbContextFactory_DndMcpAICsharpFun_Infrastructure_Persistence_AppDbContext__DndMcpAICsharpFun_Features_Equipment_IEquipmentCatalog_System_TimeProvider_DndMcpAICsharpFun_Features_Live_ILiveAnnouncer_"></a> HeroGiftRepository\(IDbContextFactory<AppDbContext\>, IEquipmentCatalog, TimeProvider, ILiveAnnouncer?\)

The Owner or a Co-DM gives a magic item to an active hero of the campaign: one line more in its equipment, saved as a
new version by a checked database function, and one entry in the campaign's log. A look-only session throws
<code>LookOnlyException</code>.

```csharp
public HeroGiftRepository(IDbContextFactory<AppDbContext> dbf, IEquipmentCatalog catalog, TimeProvider clock, ILiveAnnouncer? live = null)
```

#### Parameters

`dbf` [IDbContextFactory](https://learn.microsoft.com/dotnet/api/microsoft.entityframeworkcore.idbcontextfactory\-1)<[AppDbContext](DndMcpAICsharpFun.Infrastructure.Persistence.AppDbContext.md)\>

`catalog` [IEquipmentCatalog](DndMcpAICsharpFun.Features.Equipment.IEquipmentCatalog.md)

`clock` [TimeProvider](https://learn.microsoft.com/dotnet/api/system.timeprovider)

`live` [ILiveAnnouncer](DndMcpAICsharpFun.Features.Live.ILiveAnnouncer.md)?

## Methods

### <a id="DndMcpAICsharpFun_Features_Campaigns_Gifts_HeroGiftRepository_GiveAsync_System_Int64_System_String_System_Boolean_System_Threading_CancellationToken_"></a> GiveAsync\(long, string, bool, CancellationToken\)

```csharp
public Task<GiftResult> GiveAsync(long heroId, string item, bool secret, CancellationToken ct = default)
```

#### Parameters

`heroId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`item` [string](https://learn.microsoft.com/dotnet/api/system.string)

`secret` [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

Only the hero's owner and the DMs see the item and its line in the log.

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[GiftResult](DndMcpAICsharpFun.Features.Campaigns.Gifts.GiftResult.md)\>

### <a id="DndMcpAICsharpFun_Features_Campaigns_Gifts_HeroGiftRepository_RevealAsync_System_Int64_System_String_System_Threading_CancellationToken_"></a> RevealAsync\(long, string, CancellationToken\)

Takes the secret mark off the item and opens its line in the log, both or neither: the hero's owner, the Owner and
Co-DMs may. An item that is not secret (any more) is left as it is and answers `Given`.

```csharp
public Task<GiftResult> RevealAsync(long heroId, string item, CancellationToken ct = default)
```

#### Parameters

`heroId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`item` [string](https://learn.microsoft.com/dotnet/api/system.string)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[GiftResult](DndMcpAICsharpFun.Features.Campaigns.Gifts.GiftResult.md)\>

