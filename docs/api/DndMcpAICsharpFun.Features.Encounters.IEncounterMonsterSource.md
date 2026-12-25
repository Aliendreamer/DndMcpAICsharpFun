# <a id="DndMcpAICsharpFun_Features_Encounters_IEncounterMonsterSource"></a> Interface IEncounterMonsterSource

Namespace: [DndMcpAICsharpFun.Features.Encounters](DndMcpAICsharpFun.Features.Encounters.md)  
Assembly: DndMcpAICsharpFun.dll  

Retrieves monster candidates for encounter building: filtered by edition, a CR range, an
optional theme, and (when true) restricted to SRD-only content. Backed by the structured
entity store in production; a hand-written fake stands in for it in
<code>EncounterGeneratorTests</code>.

```csharp
public interface IEncounterMonsterSource
```

## Methods

### <a id="DndMcpAICsharpFun_Features_Encounters_IEncounterMonsterSource_FindAsync_DndMcpAICsharpFun_Domain_DndVersion_System_Double_System_Double_System_String_System_Boolean_System_Int32_System_Threading_CancellationToken_System_String_"></a> FindAsync\(DndVersion, double, double, string?, bool, int, CancellationToken, string?\)

```csharp
Task<IReadOnlyList<MonsterRef>> FindAsync(DndVersion ed, double crGte, double crLte, string? theme, bool srdOnly, int limit, CancellationToken ct, string? environment = null)
```

#### Parameters

`ed` [DndVersion](DndMcpAICsharpFun.Domain.DndVersion.md)

`crGte` [double](https://learn.microsoft.com/dotnet/api/system.double)

`crLte` [double](https://learn.microsoft.com/dotnet/api/system.double)

`theme` [string](https://learn.microsoft.com/dotnet/api/system.string)?

`srdOnly` [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

`limit` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

`environment` [string](https://learn.microsoft.com/dotnet/api/system.string)?

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[MonsterRef](DndMcpAICsharpFun.Features.Encounters.MonsterRef.md)\>\>

### <a id="DndMcpAICsharpFun_Features_Encounters_IEncounterMonsterSource_ListAllAsync_DndMcpAICsharpFun_Domain_DndVersion_System_Threading_CancellationToken_"></a> ListAllAsync\(DndVersion, CancellationToken\)

Every monster of the edition with a usable CR, with its environments: the list the manual picker offers.
The default asks `FindAsync` for a large unthemed set; the production source lists the store.

```csharp
Task<IReadOnlyList<MonsterRef>> ListAllAsync(DndVersion ed, CancellationToken ct)
```

#### Parameters

`ed` [DndVersion](DndMcpAICsharpFun.Domain.DndVersion.md)

`ct` [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)

#### Returns

 [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task\-1)<[IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[MonsterRef](DndMcpAICsharpFun.Features.Encounters.MonsterRef.md)\>\>

