# <a id="DndMcpAICsharpFun_Features_Encounters_TargetFit"></a> Class TargetFit

Namespace: [DndMcpAICsharpFun.Features.Encounters](DndMcpAICsharpFun.Features.Encounters.md)  
Assembly: DndMcpAICsharpFun.dll  

Brings an advisor proposal into the target band by changing monster counts only (the model picks monsters; the
app does the math). Raises a count without overshooting the target (the strongest monster first, the weakest first
for `Many`; at most `FewMax` monsters for `Few`), or lowers
counts while the encounter is above it. Pure.

```csharp
public static class TargetFit
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[TargetFit](DndMcpAICsharpFun.Features.Encounters.TargetFit.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.MemberwiseClone\(\)](https://learn.microsoft.com/dotnet/api/system.object.memberwiseclone), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Fields

### <a id="DndMcpAICsharpFun_Features_Encounters_TargetFit_FewMax"></a> FewMax

The most monsters "few, strong" allows.

```csharp
public const int FewMax = 2
```

#### Field Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Features_Encounters_TargetFit_ManyMin"></a> ManyMin

The fewest monsters "many, weaker" asks the model for.

```csharp
public const int ManyMin = 5
```

#### Field Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Features_Encounters_TargetFit_MaxMonsters"></a> MaxMonsters

The most monsters a fitted proposal may hold.

```csharp
public const int MaxMonsters = 20
```

#### Field Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

## Methods

### <a id="DndMcpAICsharpFun_Features_Encounters_TargetFit_Fit_DndMcpAICsharpFun_Features_Encounters_EncounterProposal_System_Collections_Generic_IReadOnlyList_System_Int32__DndMcpAICsharpFun_Domain_DndVersion_DndMcpAICsharpFun_Features_Encounters_Difficulty_DndMcpAICsharpFun_Features_Encounters_GroupSize_"></a> Fit\(EncounterProposal, IReadOnlyList<int\>, DndVersion, Difficulty, GroupSize\)

```csharp
public static EncounterProposal Fit(EncounterProposal p, IReadOnlyList<int> party, DndVersion ed, Difficulty target, GroupSize size = GroupSize.Any)
```

#### Parameters

`p` [EncounterProposal](DndMcpAICsharpFun.Features.Encounters.EncounterProposal.md)

`party` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[int](https://learn.microsoft.com/dotnet/api/system.int32)\>

`ed` [DndVersion](DndMcpAICsharpFun.Domain.DndVersion.md)

`target` [Difficulty](DndMcpAICsharpFun.Features.Encounters.Difficulty.md)

`size` [GroupSize](DndMcpAICsharpFun.Features.Encounters.GroupSize.md)

#### Returns

 [EncounterProposal](DndMcpAICsharpFun.Features.Encounters.EncounterProposal.md)

