# <a id="DndMcpAICsharpFun_Features_Encounters_ListedRating"></a> Class ListedRating

Namespace: [DndMcpAICsharpFun.Features.Encounters](DndMcpAICsharpFun.Features.Encounters.md)  
Assembly: DndMcpAICsharpFun.dll  

The rating a list shows for a kept encounter.

```csharp
public static class ListedRating
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[ListedRating](DndMcpAICsharpFun.Features.Encounters.ListedRating.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.MemberwiseClone\(\)](https://learn.microsoft.com/dotnet/api/system.object.memberwiseclone), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Methods

### <a id="DndMcpAICsharpFun_Features_Encounters_ListedRating_Of_DndMcpAICsharpFun_Domain_DndVersion_DndMcpAICsharpFun_Features_Encounters_Difficulty_System_Collections_Generic_IReadOnlyList_System_Int32__System_Int32_System_Collections_Generic_IReadOnlyList_DndMcpAICsharpFun_Features_Encounters_EncounterMonster__"></a> Of\(DndVersion, Difficulty, IReadOnlyList<int\>, int, IReadOnlyList<EncounterMonster\>\)

2024 rows are rated anew from their stored party and XP, so a row saved under the older reading of the budgets
agrees with the builder. A row without a party, and every 2014 row, shows what was stored. Nothing is rewritten.

```csharp
public static Difficulty Of(DndVersion edition, Difficulty stored, IReadOnlyList<int> party, int totalXp, IReadOnlyList<EncounterMonster> monsters)
```

#### Parameters

`edition` [DndVersion](DndMcpAICsharpFun.Domain.DndVersion.md)

`stored` [Difficulty](DndMcpAICsharpFun.Features.Encounters.Difficulty.md)

`party` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[int](https://learn.microsoft.com/dotnet/api/system.int32)\>

`totalXp` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`monsters` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[EncounterMonster](DndMcpAICsharpFun.Features.Encounters.EncounterMonster.md)\>

#### Returns

 [Difficulty](DndMcpAICsharpFun.Features.Encounters.Difficulty.md)

