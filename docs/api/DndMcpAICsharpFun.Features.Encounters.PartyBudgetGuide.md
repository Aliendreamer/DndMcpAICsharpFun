# <a id="DndMcpAICsharpFun_Features_Encounters_PartyBudgetGuide"></a> Class PartyBudgetGuide

Namespace: [DndMcpAICsharpFun.Features.Encounters](DndMcpAICsharpFun.Features.Encounters.md)  
Assembly: DndMcpAICsharpFun.dll  

The party's encounter budget shown above the monster list: each band's XP and the strongest CR that fits it as one,
two or four equal monsters. All numbers come from `EncounterMath` (2014 thresholds and group multiplier;
2024 budgets with no multiplier and no Deadly band).

```csharp
public static class PartyBudgetGuide
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[PartyBudgetGuide](DndMcpAICsharpFun.Features.Encounters.PartyBudgetGuide.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.MemberwiseClone\(\)](https://learn.microsoft.com/dotnet/api/system.object.memberwiseclone), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Methods

### <a id="DndMcpAICsharpFun_Features_Encounters_PartyBudgetGuide_For_System_Collections_Generic_IReadOnlyList_System_Int32__DndMcpAICsharpFun_Domain_DndVersion_"></a> For\(IReadOnlyList<int\>, DndVersion\)

```csharp
public static IReadOnlyList<BudgetBand> For(IReadOnlyList<int> party, DndVersion ed)
```

#### Parameters

`party` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[int](https://learn.microsoft.com/dotnet/api/system.int32)\>

`ed` [DndVersion](DndMcpAICsharpFun.Domain.DndVersion.md)

#### Returns

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[BudgetBand](DndMcpAICsharpFun.Features.Encounters.BudgetBand.md)\>

### <a id="DndMcpAICsharpFun_Features_Encounters_PartyBudgetGuide_XpText_System_Int32_"></a> XpText\(int\)

```csharp
public static string XpText(int xp)
```

#### Parameters

`xp` [int](https://learn.microsoft.com/dotnet/api/system.int32)

#### Returns

 [string](https://learn.microsoft.com/dotnet/api/system.string)

