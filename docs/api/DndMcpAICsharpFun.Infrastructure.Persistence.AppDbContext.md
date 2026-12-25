# <a id="DndMcpAICsharpFun_Infrastructure_Persistence_AppDbContext"></a> Class AppDbContext

Namespace: [DndMcpAICsharpFun.Infrastructure.Persistence](DndMcpAICsharpFun.Infrastructure.Persistence.md)  
Assembly: DndMcpAICsharpFun.dll  

The single EF Core context for the application: ingestion records plus the
user-facing companion data (users, campaigns, heroes, snapshots, chat).

```csharp
public sealed class AppDbContext : DbContext, IInfrastructure<IServiceProvider>, IDbContextDependencies, IDbSetCache, IDbContextPoolable, IResettableService, IDisposable, IAsyncDisposable
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[DbContext](https://learn.microsoft.com/dotnet/api/microsoft.entityframeworkcore.dbcontext) ← 
[AppDbContext](DndMcpAICsharpFun.Infrastructure.Persistence.AppDbContext.md)

#### Implements

[IInfrastructure<IServiceProvider\>](https://learn.microsoft.com/dotnet/api/microsoft.entityframeworkcore.infrastructure.iinfrastructure\-1), 
[IDbContextDependencies](https://learn.microsoft.com/dotnet/api/microsoft.entityframeworkcore.internal.idbcontextdependencies), 
[IDbSetCache](https://learn.microsoft.com/dotnet/api/microsoft.entityframeworkcore.internal.idbsetcache), 
[IDbContextPoolable](https://learn.microsoft.com/dotnet/api/microsoft.entityframeworkcore.internal.idbcontextpoolable), 
[IResettableService](https://learn.microsoft.com/dotnet/api/microsoft.entityframeworkcore.infrastructure.iresettableservice), 
[IDisposable](https://learn.microsoft.com/dotnet/api/system.idisposable), 
[IAsyncDisposable](https://learn.microsoft.com/dotnet/api/system.iasyncdisposable)

#### Inherited Members

[DbContext.Set<TEntity\>\(\)](https://learn.microsoft.com/dotnet/api/microsoft.entityframeworkcore.dbcontext.set\#microsoft\-entityframeworkcore\-dbcontext\-set\-1), 
[DbContext.Set<TEntity\>\(string\)](https://learn.microsoft.com/dotnet/api/microsoft.entityframeworkcore.dbcontext.set\#microsoft\-entityframeworkcore\-dbcontext\-set\-1\(system\-string\)), 
[DbContext.SaveChanges\(\)](https://learn.microsoft.com/dotnet/api/microsoft.entityframeworkcore.dbcontext.savechanges\#microsoft\-entityframeworkcore\-dbcontext\-savechanges), 
[DbContext.SaveChanges\(bool\)](https://learn.microsoft.com/dotnet/api/microsoft.entityframeworkcore.dbcontext.savechanges\#microsoft\-entityframeworkcore\-dbcontext\-savechanges\(system\-boolean\)), 
[DbContext.SaveChangesAsync\(CancellationToken\)](https://learn.microsoft.com/dotnet/api/microsoft.entityframeworkcore.dbcontext.savechangesasync\#microsoft\-entityframeworkcore\-dbcontext\-savechangesasync\(system\-threading\-cancellationtoken\)), 
[DbContext.SaveChangesAsync\(bool, CancellationToken\)](https://learn.microsoft.com/dotnet/api/microsoft.entityframeworkcore.dbcontext.savechangesasync\#microsoft\-entityframeworkcore\-dbcontext\-savechangesasync\(system\-boolean\-system\-threading\-cancellationtoken\)), 
[DbContext.Dispose\(\)](https://learn.microsoft.com/dotnet/api/microsoft.entityframeworkcore.dbcontext.dispose), 
[DbContext.DisposeAsync\(\)](https://learn.microsoft.com/dotnet/api/microsoft.entityframeworkcore.dbcontext.disposeasync), 
[DbContext.Entry<TEntity\>\(TEntity\)](https://learn.microsoft.com/dotnet/api/microsoft.entityframeworkcore.dbcontext.entry\#microsoft\-entityframeworkcore\-dbcontext\-entry\-1\(\-0\)), 
[DbContext.Entry\(object\)](https://learn.microsoft.com/dotnet/api/microsoft.entityframeworkcore.dbcontext.entry\#microsoft\-entityframeworkcore\-dbcontext\-entry\(system\-object\)), 
[DbContext.Add<TEntity\>\(TEntity\)](https://learn.microsoft.com/dotnet/api/microsoft.entityframeworkcore.dbcontext.add\#microsoft\-entityframeworkcore\-dbcontext\-add\-1\(\-0\)), 
[DbContext.AddAsync<TEntity\>\(TEntity, CancellationToken\)](https://learn.microsoft.com/dotnet/api/microsoft.entityframeworkcore.dbcontext.addasync\#microsoft\-entityframeworkcore\-dbcontext\-addasync\-1\(\-0\-system\-threading\-cancellationtoken\)), 
[DbContext.Attach<TEntity\>\(TEntity\)](https://learn.microsoft.com/dotnet/api/microsoft.entityframeworkcore.dbcontext.attach\#microsoft\-entityframeworkcore\-dbcontext\-attach\-1\(\-0\)), 
[DbContext.Update<TEntity\>\(TEntity\)](https://learn.microsoft.com/dotnet/api/microsoft.entityframeworkcore.dbcontext.update\#microsoft\-entityframeworkcore\-dbcontext\-update\-1\(\-0\)), 
[DbContext.Remove<TEntity\>\(TEntity\)](https://learn.microsoft.com/dotnet/api/microsoft.entityframeworkcore.dbcontext.remove\#microsoft\-entityframeworkcore\-dbcontext\-remove\-1\(\-0\)), 
[DbContext.Add\(object\)](https://learn.microsoft.com/dotnet/api/microsoft.entityframeworkcore.dbcontext.add\#microsoft\-entityframeworkcore\-dbcontext\-add\(system\-object\)), 
[DbContext.AddAsync\(object, CancellationToken\)](https://learn.microsoft.com/dotnet/api/microsoft.entityframeworkcore.dbcontext.addasync\#microsoft\-entityframeworkcore\-dbcontext\-addasync\(system\-object\-system\-threading\-cancellationtoken\)), 
[DbContext.Attach\(object\)](https://learn.microsoft.com/dotnet/api/microsoft.entityframeworkcore.dbcontext.attach\#microsoft\-entityframeworkcore\-dbcontext\-attach\(system\-object\)), 
[DbContext.Update\(object\)](https://learn.microsoft.com/dotnet/api/microsoft.entityframeworkcore.dbcontext.update\#microsoft\-entityframeworkcore\-dbcontext\-update\(system\-object\)), 
[DbContext.Remove\(object\)](https://learn.microsoft.com/dotnet/api/microsoft.entityframeworkcore.dbcontext.remove\#microsoft\-entityframeworkcore\-dbcontext\-remove\(system\-object\)), 
[DbContext.AddRange\(params object\[\]\)](https://learn.microsoft.com/dotnet/api/microsoft.entityframeworkcore.dbcontext.addrange\#microsoft\-entityframeworkcore\-dbcontext\-addrange\(system\-object\(\)\)), 
[DbContext.AddRangeAsync\(params object\[\]\)](https://learn.microsoft.com/dotnet/api/microsoft.entityframeworkcore.dbcontext.addrangeasync\#microsoft\-entityframeworkcore\-dbcontext\-addrangeasync\(system\-object\(\)\)), 
[DbContext.AttachRange\(params object\[\]\)](https://learn.microsoft.com/dotnet/api/microsoft.entityframeworkcore.dbcontext.attachrange\#microsoft\-entityframeworkcore\-dbcontext\-attachrange\(system\-object\(\)\)), 
[DbContext.UpdateRange\(params object\[\]\)](https://learn.microsoft.com/dotnet/api/microsoft.entityframeworkcore.dbcontext.updaterange\#microsoft\-entityframeworkcore\-dbcontext\-updaterange\(system\-object\(\)\)), 
[DbContext.RemoveRange\(params object\[\]\)](https://learn.microsoft.com/dotnet/api/microsoft.entityframeworkcore.dbcontext.removerange\#microsoft\-entityframeworkcore\-dbcontext\-removerange\(system\-object\(\)\)), 
[DbContext.AddRange\(IEnumerable<object\>\)](https://learn.microsoft.com/dotnet/api/microsoft.entityframeworkcore.dbcontext.addrange\#microsoft\-entityframeworkcore\-dbcontext\-addrange\(system\-collections\-generic\-ienumerable\(\(system\-object\)\)\)), 
[DbContext.AddRangeAsync\(IEnumerable<object\>, CancellationToken\)](https://learn.microsoft.com/dotnet/api/microsoft.entityframeworkcore.dbcontext.addrangeasync\#microsoft\-entityframeworkcore\-dbcontext\-addrangeasync\(system\-collections\-generic\-ienumerable\(\(system\-object\)\)\-system\-threading\-cancellationtoken\)), 
[DbContext.AttachRange\(IEnumerable<object\>\)](https://learn.microsoft.com/dotnet/api/microsoft.entityframeworkcore.dbcontext.attachrange\#microsoft\-entityframeworkcore\-dbcontext\-attachrange\(system\-collections\-generic\-ienumerable\(\(system\-object\)\)\)), 
[DbContext.UpdateRange\(IEnumerable<object\>\)](https://learn.microsoft.com/dotnet/api/microsoft.entityframeworkcore.dbcontext.updaterange\#microsoft\-entityframeworkcore\-dbcontext\-updaterange\(system\-collections\-generic\-ienumerable\(\(system\-object\)\)\)), 
[DbContext.RemoveRange\(IEnumerable<object\>\)](https://learn.microsoft.com/dotnet/api/microsoft.entityframeworkcore.dbcontext.removerange\#microsoft\-entityframeworkcore\-dbcontext\-removerange\(system\-collections\-generic\-ienumerable\(\(system\-object\)\)\)), 
[DbContext.Find\(Type, params object?\[\]?\)](https://learn.microsoft.com/dotnet/api/microsoft.entityframeworkcore.dbcontext.find\#microsoft\-entityframeworkcore\-dbcontext\-find\(system\-type\-system\-object\(\)\)), 
[DbContext.FindAsync\(Type, params object?\[\]?\)](https://learn.microsoft.com/dotnet/api/microsoft.entityframeworkcore.dbcontext.findasync\#microsoft\-entityframeworkcore\-dbcontext\-findasync\(system\-type\-system\-object\(\)\)), 
[DbContext.FindAsync\(Type, object?\[\]?, CancellationToken\)](https://learn.microsoft.com/dotnet/api/microsoft.entityframeworkcore.dbcontext.findasync\#microsoft\-entityframeworkcore\-dbcontext\-findasync\(system\-type\-system\-object\(\)\-system\-threading\-cancellationtoken\)), 
[DbContext.Find<TEntity\>\(params object?\[\]?\)](https://learn.microsoft.com/dotnet/api/microsoft.entityframeworkcore.dbcontext.find\#microsoft\-entityframeworkcore\-dbcontext\-find\-1\(system\-object\(\)\)), 
[DbContext.FindAsync<TEntity\>\(params object?\[\]?\)](https://learn.microsoft.com/dotnet/api/microsoft.entityframeworkcore.dbcontext.findasync\#microsoft\-entityframeworkcore\-dbcontext\-findasync\-1\(system\-object\(\)\)), 
[DbContext.FindAsync<TEntity\>\(object?\[\]?, CancellationToken\)](https://learn.microsoft.com/dotnet/api/microsoft.entityframeworkcore.dbcontext.findasync\#microsoft\-entityframeworkcore\-dbcontext\-findasync\-1\(system\-object\(\)\-system\-threading\-cancellationtoken\)), 
[DbContext.FromExpression<TResult\>\(Expression<Func<IQueryable<TResult\>\>\>\)](https://learn.microsoft.com/dotnet/api/microsoft.entityframeworkcore.dbcontext.fromexpression), 
[DbContext.Database](https://learn.microsoft.com/dotnet/api/microsoft.entityframeworkcore.dbcontext.database), 
[DbContext.ChangeTracker](https://learn.microsoft.com/dotnet/api/microsoft.entityframeworkcore.dbcontext.changetracker), 
[DbContext.Model](https://learn.microsoft.com/dotnet/api/microsoft.entityframeworkcore.dbcontext.model), 
[DbContext.ContextId](https://learn.microsoft.com/dotnet/api/microsoft.entityframeworkcore.dbcontext.contextid), 
[DbContext.SavingChanges](https://learn.microsoft.com/dotnet/api/microsoft.entityframeworkcore.dbcontext.savingchanges), 
[DbContext.SavedChanges](https://learn.microsoft.com/dotnet/api/microsoft.entityframeworkcore.dbcontext.savedchanges), 
[DbContext.SaveChangesFailed](https://learn.microsoft.com/dotnet/api/microsoft.entityframeworkcore.dbcontext.savechangesfailed), 
[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Infrastructure_Persistence_AppDbContext__ctor_Microsoft_EntityFrameworkCore_DbContextOptions_DndMcpAICsharpFun_Infrastructure_Persistence_AppDbContext__"></a> AppDbContext\(DbContextOptions<AppDbContext\>\)

The single EF Core context for the application: ingestion records plus the
user-facing companion data (users, campaigns, heroes, snapshots, chat).

```csharp
public AppDbContext(DbContextOptions<AppDbContext> options)
```

#### Parameters

`options` [DbContextOptions](https://learn.microsoft.com/dotnet/api/microsoft.entityframeworkcore.dbcontextoptions\-1)<[AppDbContext](DndMcpAICsharpFun.Infrastructure.Persistence.AppDbContext.md)\>

## Properties

### <a id="DndMcpAICsharpFun_Infrastructure_Persistence_AppDbContext_BastionHeroes"></a> BastionHeroes

```csharp
public DbSet<BastionHero> BastionHeroes { get; }
```

#### Property Value

 [DbSet](https://learn.microsoft.com/dotnet/api/microsoft.entityframeworkcore.dbset\-1)<[BastionHero](DndMcpAICsharpFun.Domain.BastionHero.md)\>

### <a id="DndMcpAICsharpFun_Infrastructure_Persistence_AppDbContext_BastionTurns"></a> BastionTurns

```csharp
public DbSet<BastionTurn> BastionTurns { get; }
```

#### Property Value

 [DbSet](https://learn.microsoft.com/dotnet/api/microsoft.entityframeworkcore.dbset\-1)<[BastionTurn](DndMcpAICsharpFun.Domain.BastionTurn.md)\>

### <a id="DndMcpAICsharpFun_Infrastructure_Persistence_AppDbContext_Bastions"></a> Bastions

```csharp
public DbSet<Bastion> Bastions { get; }
```

#### Property Value

 [DbSet](https://learn.microsoft.com/dotnet/api/microsoft.entityframeworkcore.dbset\-1)<[Bastion](DndMcpAICsharpFun.Domain.Bastion.md)\>

### <a id="DndMcpAICsharpFun_Infrastructure_Persistence_AppDbContext_Bm25BookStats"></a> Bm25BookStats

```csharp
public DbSet<Bm25BookStat> Bm25BookStats { get; }
```

#### Property Value

 [DbSet](https://learn.microsoft.com/dotnet/api/microsoft.entityframeworkcore.dbset\-1)<[Bm25BookStat](DndMcpAICsharpFun.Domain.Bm25BookStat.md)\>

### <a id="DndMcpAICsharpFun_Infrastructure_Persistence_AppDbContext_Bm25CorpusStats"></a> Bm25CorpusStats

```csharp
public DbSet<Bm25CorpusStat> Bm25CorpusStats { get; }
```

#### Property Value

 [DbSet](https://learn.microsoft.com/dotnet/api/microsoft.entityframeworkcore.dbset\-1)<[Bm25CorpusStat](DndMcpAICsharpFun.Domain.Bm25CorpusStat.md)\>

### <a id="DndMcpAICsharpFun_Infrastructure_Persistence_AppDbContext_Bm25TermStats"></a> Bm25TermStats

```csharp
public DbSet<Bm25TermStat> Bm25TermStats { get; }
```

#### Property Value

 [DbSet](https://learn.microsoft.com/dotnet/api/microsoft.entityframeworkcore.dbset\-1)<[Bm25TermStat](DndMcpAICsharpFun.Domain.Bm25TermStat.md)\>

### <a id="DndMcpAICsharpFun_Infrastructure_Persistence_AppDbContext_BookReadingPositions"></a> BookReadingPositions

```csharp
public DbSet<BookReadingPosition> BookReadingPositions { get; }
```

#### Property Value

 [DbSet](https://learn.microsoft.com/dotnet/api/microsoft.entityframeworkcore.dbset\-1)<[BookReadingPosition](DndMcpAICsharpFun.Domain.BookReadingPosition.md)\>

### <a id="DndMcpAICsharpFun_Infrastructure_Persistence_AppDbContext_CampaignEncounters"></a> CampaignEncounters

```csharp
public DbSet<CampaignEncounter> CampaignEncounters { get; }
```

#### Property Value

 [DbSet](https://learn.microsoft.com/dotnet/api/microsoft.entityframeworkcore.dbset\-1)<[CampaignEncounter](DndMcpAICsharpFun.Features.Encounters.CampaignEncounter.md)\>

### <a id="DndMcpAICsharpFun_Infrastructure_Persistence_AppDbContext_CampaignHistoryEntries"></a> CampaignHistoryEntries

```csharp
public DbSet<CampaignHistoryEntry> CampaignHistoryEntries { get; }
```

#### Property Value

 [DbSet](https://learn.microsoft.com/dotnet/api/microsoft.entityframeworkcore.dbset\-1)<[CampaignHistoryEntry](DndMcpAICsharpFun.Domain.CampaignHistoryEntry.md)\>

### <a id="DndMcpAICsharpFun_Infrastructure_Persistence_AppDbContext_CampaignLogEntries"></a> CampaignLogEntries

```csharp
public DbSet<CampaignLogEntry> CampaignLogEntries { get; }
```

#### Property Value

 [DbSet](https://learn.microsoft.com/dotnet/api/microsoft.entityframeworkcore.dbset\-1)<[CampaignLogEntry](DndMcpAICsharpFun.Domain.CampaignLogEntry.md)\>

### <a id="DndMcpAICsharpFun_Infrastructure_Persistence_AppDbContext_CampaignMaps"></a> CampaignMaps

```csharp
public DbSet<CampaignMap> CampaignMaps { get; }
```

#### Property Value

 [DbSet](https://learn.microsoft.com/dotnet/api/microsoft.entityframeworkcore.dbset\-1)<[CampaignMap](DndMcpAICsharpFun.Domain.CampaignMap.md)\>

### <a id="DndMcpAICsharpFun_Infrastructure_Persistence_AppDbContext_CampaignMembers"></a> CampaignMembers

```csharp
public DbSet<CampaignMember> CampaignMembers { get; }
```

#### Property Value

 [DbSet](https://learn.microsoft.com/dotnet/api/microsoft.entityframeworkcore.dbset\-1)<[CampaignMember](DndMcpAICsharpFun.Domain.CampaignMember.md)\>

### <a id="DndMcpAICsharpFun_Infrastructure_Persistence_AppDbContext_CampaignSessionEncounters"></a> CampaignSessionEncounters

```csharp
public DbSet<CampaignSessionEncounter> CampaignSessionEncounters { get; }
```

#### Property Value

 [DbSet](https://learn.microsoft.com/dotnet/api/microsoft.entityframeworkcore.dbset\-1)<[CampaignSessionEncounter](DndMcpAICsharpFun.Domain.CampaignSessionEncounter.md)\>

### <a id="DndMcpAICsharpFun_Infrastructure_Persistence_AppDbContext_CampaignSessionHeroes"></a> CampaignSessionHeroes

```csharp
public DbSet<CampaignSessionHero> CampaignSessionHeroes { get; }
```

#### Property Value

 [DbSet](https://learn.microsoft.com/dotnet/api/microsoft.entityframeworkcore.dbset\-1)<[CampaignSessionHero](DndMcpAICsharpFun.Domain.CampaignSessionHero.md)\>

### <a id="DndMcpAICsharpFun_Infrastructure_Persistence_AppDbContext_CampaignSessionPlayers"></a> CampaignSessionPlayers

```csharp
public DbSet<CampaignSessionPlayer> CampaignSessionPlayers { get; }
```

#### Property Value

 [DbSet](https://learn.microsoft.com/dotnet/api/microsoft.entityframeworkcore.dbset\-1)<[CampaignSessionPlayer](DndMcpAICsharpFun.Domain.CampaignSessionPlayer.md)\>

### <a id="DndMcpAICsharpFun_Infrastructure_Persistence_AppDbContext_CampaignSessions"></a> CampaignSessions

```csharp
public DbSet<CampaignSession> CampaignSessions { get; }
```

#### Property Value

 [DbSet](https://learn.microsoft.com/dotnet/api/microsoft.entityframeworkcore.dbset\-1)<[CampaignSession](DndMcpAICsharpFun.Domain.CampaignSession.md)\>

### <a id="DndMcpAICsharpFun_Infrastructure_Persistence_AppDbContext_Campaigns"></a> Campaigns

```csharp
public DbSet<Campaign> Campaigns { get; }
```

#### Property Value

 [DbSet](https://learn.microsoft.com/dotnet/api/microsoft.entityframeworkcore.dbset\-1)<[Campaign](DndMcpAICsharpFun.Domain.Campaign.md)\>

### <a id="DndMcpAICsharpFun_Infrastructure_Persistence_AppDbContext_ChatNotes"></a> ChatNotes

```csharp
public DbSet<ChatNotes> ChatNotes { get; }
```

#### Property Value

 [DbSet](https://learn.microsoft.com/dotnet/api/microsoft.entityframeworkcore.dbset\-1)<[ChatNotes](DndMcpAICsharpFun.Domain.ChatNotes.md)\>

### <a id="DndMcpAICsharpFun_Infrastructure_Persistence_AppDbContext_ChatTurns"></a> ChatTurns

```csharp
public DbSet<ChatTurn> ChatTurns { get; }
```

#### Property Value

 [DbSet](https://learn.microsoft.com/dotnet/api/microsoft.entityframeworkcore.dbset\-1)<[ChatTurn](DndMcpAICsharpFun.Domain.ChatTurn.md)\>

### <a id="DndMcpAICsharpFun_Infrastructure_Persistence_AppDbContext_ChoiceSetRows"></a> ChoiceSetRows

```csharp
public DbSet<ChoiceSetRow> ChoiceSetRows { get; }
```

#### Property Value

 [DbSet](https://learn.microsoft.com/dotnet/api/microsoft.entityframeworkcore.dbset\-1)<[ChoiceSetRow](DndMcpAICsharpFun.Domain.ChoiceSetRow.md)\>

### <a id="DndMcpAICsharpFun_Infrastructure_Persistence_AppDbContext_Combatants"></a> Combatants

```csharp
public DbSet<Combatant> Combatants { get; }
```

#### Property Value

 [DbSet](https://learn.microsoft.com/dotnet/api/microsoft.entityframeworkcore.dbset\-1)<[Combatant](DndMcpAICsharpFun.Features.Combat.Combatant.md)\>

### <a id="DndMcpAICsharpFun_Infrastructure_Persistence_AppDbContext_Combats"></a> Combats

```csharp
public DbSet<Combat> Combats { get; }
```

#### Property Value

 [DbSet](https://learn.microsoft.com/dotnet/api/microsoft.entityframeworkcore.dbset\-1)<[Combat](DndMcpAICsharpFun.Features.Combat.Combat.md)\>

### <a id="DndMcpAICsharpFun_Infrastructure_Persistence_AppDbContext_EvalCaseResults"></a> EvalCaseResults

```csharp
public DbSet<EvalCaseResult> EvalCaseResults { get; }
```

#### Property Value

 [DbSet](https://learn.microsoft.com/dotnet/api/microsoft.entityframeworkcore.dbset\-1)<[EvalCaseResult](DndMcpAICsharpFun.Features.Eval.EvalCaseResult.md)\>

### <a id="DndMcpAICsharpFun_Infrastructure_Persistence_AppDbContext_EvalRuns"></a> EvalRuns

```csharp
public DbSet<EvalRun> EvalRuns { get; }
```

#### Property Value

 [DbSet](https://learn.microsoft.com/dotnet/api/microsoft.entityframeworkcore.dbset\-1)<[EvalRun](DndMcpAICsharpFun.Features.Eval.EvalRun.md)\>

### <a id="DndMcpAICsharpFun_Infrastructure_Persistence_AppDbContext_FeatureUses"></a> FeatureUses

```csharp
public DbSet<FeatureUseRow> FeatureUses { get; }
```

#### Property Value

 [DbSet](https://learn.microsoft.com/dotnet/api/microsoft.entityframeworkcore.dbset\-1)<[FeatureUseRow](DndMcpAICsharpFun.Domain.FeatureUseRow.md)\>

### <a id="DndMcpAICsharpFun_Infrastructure_Persistence_AppDbContext_HeroAuraStates"></a> HeroAuraStates

```csharp
public DbSet<HeroAuraState> HeroAuraStates { get; }
```

#### Property Value

 [DbSet](https://learn.microsoft.com/dotnet/api/microsoft.entityframeworkcore.dbset\-1)<[HeroAuraState](DndMcpAICsharpFun.Domain.HeroAuraState.md)\>

### <a id="DndMcpAICsharpFun_Infrastructure_Persistence_AppDbContext_HeroRequests"></a> HeroRequests

```csharp
public DbSet<HeroRequest> HeroRequests { get; }
```

#### Property Value

 [DbSet](https://learn.microsoft.com/dotnet/api/microsoft.entityframeworkcore.dbset\-1)<[HeroRequest](DndMcpAICsharpFun.Domain.HeroRequest.md)\>

### <a id="DndMcpAICsharpFun_Infrastructure_Persistence_AppDbContext_HeroSnapshots"></a> HeroSnapshots

```csharp
public DbSet<HeroSnapshot> HeroSnapshots { get; }
```

#### Property Value

 [DbSet](https://learn.microsoft.com/dotnet/api/microsoft.entityframeworkcore.dbset\-1)<[HeroSnapshot](DndMcpAICsharpFun.Domain.HeroSnapshot.md)\>

### <a id="DndMcpAICsharpFun_Infrastructure_Persistence_AppDbContext_HeroSpellLoadouts"></a> HeroSpellLoadouts

```csharp
public DbSet<HeroSpellLoadout> HeroSpellLoadouts { get; }
```

#### Property Value

 [DbSet](https://learn.microsoft.com/dotnet/api/microsoft.entityframeworkcore.dbset\-1)<[HeroSpellLoadout](DndMcpAICsharpFun.Domain.HeroSpellLoadout.md)\>

### <a id="DndMcpAICsharpFun_Infrastructure_Persistence_AppDbContext_HeroStates"></a> HeroStates

```csharp
public DbSet<HeroState> HeroStates { get; }
```

#### Property Value

 [DbSet](https://learn.microsoft.com/dotnet/api/microsoft.entityframeworkcore.dbset\-1)<[HeroState](DndMcpAICsharpFun.Domain.HeroState.md)\>

### <a id="DndMcpAICsharpFun_Infrastructure_Persistence_AppDbContext_Heroes"></a> Heroes

```csharp
public DbSet<Hero> Heroes { get; }
```

#### Property Value

 [DbSet](https://learn.microsoft.com/dotnet/api/microsoft.entityframeworkcore.dbset\-1)<[Hero](DndMcpAICsharpFun.Domain.Hero.md)\>

### <a id="DndMcpAICsharpFun_Infrastructure_Persistence_AppDbContext_IngestionRecords"></a> IngestionRecords

```csharp
public DbSet<IngestionRecord> IngestionRecords { get; }
```

#### Property Value

 [DbSet](https://learn.microsoft.com/dotnet/api/microsoft.entityframeworkcore.dbset\-1)<[IngestionRecord](DndMcpAICsharpFun.Domain.IngestionRecord.md)\>

### <a id="DndMcpAICsharpFun_Infrastructure_Persistence_AppDbContext_ItemWeights"></a> ItemWeights

```csharp
public DbSet<ItemWeightRow> ItemWeights { get; }
```

#### Property Value

 [DbSet](https://learn.microsoft.com/dotnet/api/microsoft.entityframeworkcore.dbset\-1)<[ItemWeightRow](DndMcpAICsharpFun.Domain.ItemWeightRow.md)\>

### <a id="DndMcpAICsharpFun_Infrastructure_Persistence_AppDbContext_LibraryMaps"></a> LibraryMaps

```csharp
public DbSet<LibraryMap> LibraryMaps { get; }
```

#### Property Value

 [DbSet](https://learn.microsoft.com/dotnet/api/microsoft.entityframeworkcore.dbset\-1)<[LibraryMap](DndMcpAICsharpFun.Domain.LibraryMap.md)\>

### <a id="DndMcpAICsharpFun_Infrastructure_Persistence_AppDbContext_MagicItemGuide"></a> MagicItemGuide

```csharp
public DbSet<MagicItemGuideRow> MagicItemGuide { get; }
```

#### Property Value

 [DbSet](https://learn.microsoft.com/dotnet/api/microsoft.entityframeworkcore.dbset\-1)<[MagicItemGuideRow](DndMcpAICsharpFun.Domain.MagicItemGuideRow.md)\>

### <a id="DndMcpAICsharpFun_Infrastructure_Persistence_AppDbContext_McpApiKeys"></a> McpApiKeys

```csharp
public DbSet<McpApiKey> McpApiKeys { get; }
```

#### Property Value

 [DbSet](https://learn.microsoft.com/dotnet/api/microsoft.entityframeworkcore.dbset\-1)<[McpApiKey](DndMcpAICsharpFun.Domain.McpApiKey.md)\>

### <a id="DndMcpAICsharpFun_Infrastructure_Persistence_AppDbContext_Notes"></a> Notes

```csharp
public DbSet<Note> Notes { get; }
```

#### Property Value

 [DbSet](https://learn.microsoft.com/dotnet/api/microsoft.entityframeworkcore.dbset\-1)<[Note](DndMcpAICsharpFun.Domain.Note.md)\>

### <a id="DndMcpAICsharpFun_Infrastructure_Persistence_AppDbContext_PopularBuilds"></a> PopularBuilds

```csharp
public DbSet<PopularBuild> PopularBuilds { get; }
```

#### Property Value

 [DbSet](https://learn.microsoft.com/dotnet/api/microsoft.entityframeworkcore.dbset\-1)<[PopularBuild](DndMcpAICsharpFun.Domain.PopularBuild.md)\>

### <a id="DndMcpAICsharpFun_Infrastructure_Persistence_AppDbContext_SavedEncounters"></a> SavedEncounters

```csharp
public DbSet<SavedEncounter> SavedEncounters { get; }
```

#### Property Value

 [DbSet](https://learn.microsoft.com/dotnet/api/microsoft.entityframeworkcore.dbset\-1)<[SavedEncounter](DndMcpAICsharpFun.Features.Encounters.SavedEncounter.md)\>

### <a id="DndMcpAICsharpFun_Infrastructure_Persistence_AppDbContext_SeededBuildSlugs"></a> SeededBuildSlugs

```csharp
public DbSet<SeededBuildSlug> SeededBuildSlugs { get; }
```

#### Property Value

 [DbSet](https://learn.microsoft.com/dotnet/api/microsoft.entityframeworkcore.dbset\-1)<[SeededBuildSlug](DndMcpAICsharpFun.Domain.SeededBuildSlug.md)\>

### <a id="DndMcpAICsharpFun_Infrastructure_Persistence_AppDbContext_StartingEquipment"></a> StartingEquipment

```csharp
public DbSet<StartingEquipmentRow> StartingEquipment { get; }
```

#### Property Value

 [DbSet](https://learn.microsoft.com/dotnet/api/microsoft.entityframeworkcore.dbset\-1)<[StartingEquipmentRow](DndMcpAICsharpFun.Domain.StartingEquipmentRow.md)\>

### <a id="DndMcpAICsharpFun_Infrastructure_Persistence_AppDbContext_StructuredTableRows"></a> StructuredTableRows

```csharp
public DbSet<StructuredTableRow> StructuredTableRows { get; }
```

#### Property Value

 [DbSet](https://learn.microsoft.com/dotnet/api/microsoft.entityframeworkcore.dbset\-1)<[StructuredTableRow](DndMcpAICsharpFun.Domain.StructuredTableRow.md)\>

### <a id="DndMcpAICsharpFun_Infrastructure_Persistence_AppDbContext_StructuredTables"></a> StructuredTables

```csharp
public DbSet<StructuredTable> StructuredTables { get; }
```

#### Property Value

 [DbSet](https://learn.microsoft.com/dotnet/api/microsoft.entityframeworkcore.dbset\-1)<[StructuredTable](DndMcpAICsharpFun.Domain.StructuredTable.md)\>

### <a id="DndMcpAICsharpFun_Infrastructure_Persistence_AppDbContext_TreasureTables"></a> TreasureTables

```csharp
public DbSet<TreasureTableDbRow> TreasureTables { get; }
```

#### Property Value

 [DbSet](https://learn.microsoft.com/dotnet/api/microsoft.entityframeworkcore.dbset\-1)<[TreasureTableDbRow](DndMcpAICsharpFun.Domain.TreasureTableDbRow.md)\>

### <a id="DndMcpAICsharpFun_Infrastructure_Persistence_AppDbContext_Users"></a> Users

```csharp
public DbSet<User> Users { get; }
```

#### Property Value

 [DbSet](https://learn.microsoft.com/dotnet/api/microsoft.entityframeworkcore.dbset\-1)<[User](DndMcpAICsharpFun.Domain.User.md)\>

### <a id="DndMcpAICsharpFun_Infrastructure_Persistence_AppDbContext_ViewAsSessions"></a> ViewAsSessions

```csharp
public DbSet<ViewAsSession> ViewAsSessions { get; }
```

#### Property Value

 [DbSet](https://learn.microsoft.com/dotnet/api/microsoft.entityframeworkcore.dbset\-1)<[ViewAsSession](DndMcpAICsharpFun.Domain.ViewAsSession.md)\>

## Methods

### <a id="DndMcpAICsharpFun_Infrastructure_Persistence_AppDbContext_OnModelCreating_Microsoft_EntityFrameworkCore_ModelBuilder_"></a> OnModelCreating\(ModelBuilder\)

Override this method to further configure the model that was discovered by convention from the entity types
exposed in `DbSet` properties on your derived context. The resulting model may be cached
and re-used for subsequent instances of your derived context.

```csharp
protected override void OnModelCreating(ModelBuilder modelBuilder)
```

#### Parameters

`modelBuilder` [ModelBuilder](https://learn.microsoft.com/dotnet/api/microsoft.entityframeworkcore.modelbuilder)

The builder being used to construct the model for this context. Databases (and other extensions) typically
define extension methods on this object that allow you to configure aspects of the model that are specific
to a given database.

#### Remarks

<p>
    If a model is explicitly set on the options for this context (via `UseModel`)
    then this method will not be run. However, it will still run when creating a compiled model.
</p>
<p>
    See <a href="https://aka.ms/efcore-docs-modeling">Modeling entity types and relationships</a> for more information and
    examples.
</p>

