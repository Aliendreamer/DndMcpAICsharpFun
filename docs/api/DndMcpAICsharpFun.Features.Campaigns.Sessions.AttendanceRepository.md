# <a id="DndMcpAICsharpFun_Features_Campaigns_Sessions_AttendanceRepository"></a> Class AttendanceRepository

Namespace: [DndMcpAICsharpFun.Features.Campaigns.Sessions](DndMcpAICsharpFun.Features.Campaigns.Sessions.md)  
Assembly: DndMcpAICsharpFun.dll  

Who joined the campaign's session and with which heroes. The members and admins read it; the database functions
check the caller and write it. A change is announced for every campaign it touched, also one the person left.

```csharp
public sealed class AttendanceRepository
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[AttendanceRepository](DndMcpAICsharpFun.Features.Campaigns.Sessions.AttendanceRepository.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Campaigns_Sessions_AttendanceRepository__ctor_Microsoft_EntityFrameworkCore_IDbContextFactory_DndMcpAICsharpFun_Infrastructure_Persistence_AppDbContext__DndMcpAICsharpFun_Features_Live_ILiveAnnouncer_DndMcpAICsharpFun_Features_Combat_Live_IFightLateHeroes_"></a> AttendanceRepository\(IDbContextFactory<AppDbContext\>, ILiveAnnouncer?, IFightLateHeroes?\)

Who joined the campaign's session and with which heroes. The members and admins read it; the database functions
check the caller and write it. A change is announced for every campaign it touched, also one the person left.

```csharp
public AttendanceRepository(IDbContextFactory<AppDbContext> dbf, ILiveAnnouncer? live = null, IFightLateHeroes? late = null)
```

#### Parameters

`dbf` [IDbContextFactory](https://learn.microsoft.com/dotnet/api/microsoft.entityframeworkcore.idbcontextfactory\-1)<[AppDbContext](DndMcpAICsharpFun.Infrastructure.Persistence.AppDbContext.md)\>

`live` [ILiveAnnouncer](DndMcpAICsharpFun.Features.Live.ILiveAnnouncer.md)?

`late` [IFightLateHeroes](DndMcpAICsharpFun.Features.Combat.Live.IFightLateHeroes.md)?

## Methods

### <a id="DndMcpAICsharpFun_Features_Campaigns_Sessions_AttendanceRepository_HeroIdsAsync_System_Int64_System_Threading_CancellationToken_"></a> HeroIdsAsync\(long, CancellationToken\)

The heroes in the session; null when no session takes anyone, so all heroes play.

```csharp
public Task<IReadOnlySet<long>?> HeroIdsAsync(long campaignId, CancellationToken ct)
```

#### Parameters

`campaignId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[IReadOnlySet](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlyset\-1)<[long](https://learn.microsoft.com/dotnet/api/system.int64)\>?\>

### <a id="DndMcpAICsharpFun_Features_Campaigns_Sessions_AttendanceRepository_JoinAsync_System_Int64_System_Int64_System_Collections_Generic_IReadOnlyCollection_System_Int64__System_Threading_CancellationToken_"></a> JoinAsync\(long, long, IReadOnlyCollection<long\>, CancellationToken\)

The caller joins with these heroes of theirs; a hero left out is not in the session.

```csharp
public Task<AttendanceResult> JoinAsync(long campaignId, long sessionId, IReadOnlyCollection<long> heroIds, CancellationToken ct)
```

#### Parameters

`campaignId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`sessionId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`heroIds` [IReadOnlyCollection](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlycollection\-1)<[long](https://learn.microsoft.com/dotnet/api/system.int64)\>

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[AttendanceResult](DndMcpAICsharpFun.Features.Campaigns.Sessions.AttendanceResult.md)\>

### <a id="DndMcpAICsharpFun_Features_Campaigns_Sessions_AttendanceRepository_NotTodayAsync_System_Int64_System_Int64_System_Threading_CancellationToken_"></a> NotTodayAsync\(long, long, CancellationToken\)

```csharp
public Task<AttendanceResult> NotTodayAsync(long campaignId, long sessionId, CancellationToken ct)
```

#### Parameters

`campaignId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`sessionId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[AttendanceResult](DndMcpAICsharpFun.Features.Campaigns.Sessions.AttendanceResult.md)\>

### <a id="DndMcpAICsharpFun_Features_Campaigns_Sessions_AttendanceRepository_ReadAsync_System_Int64_System_Threading_CancellationToken_"></a> ReadAsync\(long, CancellationToken\)

Null when no session takes anyone, or the caller may not see who plays.

```csharp
public Task<Attendance?> ReadAsync(long campaignId, CancellationToken ct)
```

#### Parameters

`campaignId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[Attendance](DndMcpAICsharpFun.Features.Campaigns.Sessions.Attendance.md)?\>

### <a id="DndMcpAICsharpFun_Features_Campaigns_Sessions_AttendanceRepository_SetHeroAsync_System_Int64_System_Int64_System_Int64_System_Boolean_System_Threading_CancellationToken_"></a> SetHeroAsync\(long, long, long, bool, CancellationToken\)

For the Owner and Co-DMs: switches one hero; putting it in puts its owner in too.

```csharp
public Task<AttendanceResult> SetHeroAsync(long campaignId, long sessionId, long heroId, bool inSession, CancellationToken ct)
```

#### Parameters

`campaignId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`sessionId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`heroId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`inSession` [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[AttendanceResult](DndMcpAICsharpFun.Features.Campaigns.Sessions.AttendanceResult.md)\>

### <a id="DndMcpAICsharpFun_Features_Campaigns_Sessions_AttendanceRepository_SetPlayerAsync_System_Int64_System_Int64_System_Int64_System_Boolean_System_Threading_CancellationToken_"></a> SetPlayerAsync\(long, long, long, bool, CancellationToken\)

For the Owner and Co-DMs: puts a person in, or takes them out.

```csharp
public Task<AttendanceResult> SetPlayerAsync(long campaignId, long sessionId, long userId, bool inSession, CancellationToken ct)
```

#### Parameters

`campaignId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`sessionId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`userId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`inSession` [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[AttendanceResult](DndMcpAICsharpFun.Features.Campaigns.Sessions.AttendanceResult.md)\>

