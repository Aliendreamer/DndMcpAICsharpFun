# <a id="DndMcpAICsharpFun_Features_Encounters_EncounterAssessor"></a> Class EncounterAssessor

Namespace: [DndMcpAICsharpFun.Features.Encounters](DndMcpAICsharpFun.Features.Encounters.md)  
Assembly: DndMcpAICsharpFun.dll  

Rates a party+monster list encounter, pure over `EncounterMath`.

```csharp
public sealed class EncounterAssessor
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[EncounterAssessor](DndMcpAICsharpFun.Features.Encounters.EncounterAssessor.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Methods

### <a id="DndMcpAICsharpFun_Features_Encounters_EncounterAssessor_Assess_System_Collections_Generic_IReadOnlyList_System_Int32__System_Collections_Generic_IReadOnlyList_DndMcpAICsharpFun_Features_Encounters_MonsterRef__DndMcpAICsharpFun_Domain_DndVersion_"></a> Assess\(IReadOnlyList<int\>, IReadOnlyList<MonsterRef\>, DndVersion\)

```csharp
public EncounterAssessment Assess(IReadOnlyList<int> partyLevels, IReadOnlyList<MonsterRef> monsters, DndVersion ed)
```

#### Parameters

`partyLevels` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[int](https://learn.microsoft.com/dotnet/api/system.int32)\>

`monsters` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[MonsterRef](DndMcpAICsharpFun.Features.Encounters.MonsterRef.md)\>

`ed` [DndVersion](DndMcpAICsharpFun.Domain.DndVersion.md)

#### Returns

 [EncounterAssessment](DndMcpAICsharpFun.Features.Encounters.EncounterAssessment.md)

