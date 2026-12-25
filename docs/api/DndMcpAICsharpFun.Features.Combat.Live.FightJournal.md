# <a id="DndMcpAICsharpFun_Features_Combat_Live_FightJournal"></a> Class FightJournal

Namespace: [DndMcpAICsharpFun.Features.Combat.Live](DndMcpAICsharpFun.Features.Combat.Live.md)  
Assembly: DndMcpAICsharpFun.dll  

Where a fight's journal lives, and the removal of what Akka's own delete leaves behind: the journal keeps the last
deleted event (marked, with its payload) so sequence numbers are never reused. A fight that is over has no use for
that, and the payload holds its secrets.

```csharp
public static class FightJournal
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[FightJournal](DndMcpAICsharpFun.Features.Combat.Live.FightJournal.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.MemberwiseClone\(\)](https://learn.microsoft.com/dotnet/api/system.object.memberwiseclone), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Fields

### <a id="DndMcpAICsharpFun_Features_Combat_Live_FightJournal_DefaultLimit"></a> DefaultLimit

How long the journal calls may take unless a caller says otherwise.

```csharp
public static readonly TimeSpan DefaultLimit
```

#### Field Value

 [TimeSpan](https://learn.microsoft.com/dotnet/api/system.timespan)

### <a id="DndMcpAICsharpFun_Features_Combat_Live_FightJournal_JournalTable"></a> JournalTable

The tables Akka.Persistence.Sql creates in `PersistenceSchema`.

```csharp
public const string JournalTable = "journal"
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_Combat_Live_FightJournal_SnapshotTable"></a> SnapshotTable

```csharp
public const string SnapshotTable = "snapshot"
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

## Methods

### <a id="DndMcpAICsharpFun_Features_Combat_Live_FightJournal_CombatIdOf_System_String_"></a> CombatIdOf\(string\)

The fight id of a persistence id of ours, or null for anyone else's (they are never touched).

```csharp
public static long? CombatIdOf(string persistenceId)
```

#### Parameters

`persistenceId` [string](https://learn.microsoft.com/dotnet/api/system.string)

#### Returns

 [long](https://learn.microsoft.com/dotnet/api/system.int64)?

### <a id="DndMcpAICsharpFun_Features_Combat_Live_FightJournal_FightIdsAsync_System_String_System_Threading_CancellationToken_System_Nullable_System_TimeSpan__"></a> FightIdsAsync\(string, CancellationToken, TimeSpan?\)

The fight ids that have journal or snapshot rows. Empty while Akka has not made its tables yet.

```csharp
public static Task<IReadOnlyList<long>> FightIdsAsync(string connectionString, CancellationToken ct, TimeSpan? within = null)
```

#### Parameters

`connectionString` [string](https://learn.microsoft.com/dotnet/api/system.string)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

`within` [TimeSpan](https://learn.microsoft.com/dotnet/api/system.timespan)?

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[long](https://learn.microsoft.com/dotnet/api/system.int64)\>\>

### <a id="DndMcpAICsharpFun_Features_Combat_Live_FightJournal_PersistenceIdOf_System_Int64_"></a> PersistenceIdOf\(long\)

```csharp
public static string PersistenceIdOf(long combatId)
```

#### Parameters

`combatId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

#### Returns

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_Combat_Live_FightJournal_PurgeAsync_System_String_System_Collections_Generic_IReadOnlyCollection_System_String__System_Threading_CancellationToken_System_Nullable_System_TimeSpan__"></a> PurgeAsync\(string, IReadOnlyCollection<string\>, CancellationToken, TimeSpan?\)

Removes every journal and snapshot row of the given persistence ids. Fails after <code class="paramref">within</code> (`DefaultLimit`).

```csharp
public static Task PurgeAsync(string connectionString, IReadOnlyCollection<string> persistenceIds, CancellationToken ct, TimeSpan? within = null)
```

#### Parameters

`connectionString` [string](https://learn.microsoft.com/dotnet/api/system.string)

`persistenceIds` [IReadOnlyCollection](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlycollection\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

`within` [TimeSpan](https://learn.microsoft.com/dotnet/api/system.timespan)?

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task)

