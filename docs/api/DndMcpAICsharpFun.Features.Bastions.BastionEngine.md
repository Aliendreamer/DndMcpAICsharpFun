# <a id="DndMcpAICsharpFun_Features_Bastions_BastionEngine"></a> Class BastionEngine

Namespace: [DndMcpAICsharpFun.Features.Bastions](DndMcpAICsharpFun.Features.Bastions.md)  
Assembly: DndMcpAICsharpFun.dll  

Pure planning for a Bastion: slots, qualification and build prices, all from the book data passed in.

```csharp
public static class BastionEngine
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[BastionEngine](DndMcpAICsharpFun.Features.Bastions.BastionEngine.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.MemberwiseClone\(\)](https://learn.microsoft.com/dotnet/api/system.object.memberwiseclone), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Methods

### <a id="DndMcpAICsharpFun_Features_Bastions_BastionEngine_CanAdd_DndMcpAICsharpFun_Domain_BastionLayout_System_Collections_Generic_IReadOnlyList_DndMcpAICsharpFun_Features_Bastions_ContributorFacts__System_Collections_Generic_IReadOnlyList_DndMcpAICsharpFun_Features_Bastions_FacilityData__DndMcpAICsharpFun_Features_Bastions_BastionRules_System_Nullable_System_Int64__System_String_"></a> CanAdd\(BastionLayout, IReadOnlyList<ContributorFacts\>, IReadOnlyList<FacilityData\>, BastionRules, long?, string\)

Why <code class="paramref">facility</code> cannot be added for the contributor, or null when it can.

```csharp
public static string? CanAdd(BastionLayout layout, IReadOnlyList<ContributorFacts> contributors, IReadOnlyList<FacilityData> facilities, BastionRules rules, long? heroId, string facility)
```

#### Parameters

`layout` [BastionLayout](DndMcpAICsharpFun.Domain.BastionLayout.md)

`contributors` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[ContributorFacts](DndMcpAICsharpFun.Features.Bastions.ContributorFacts.md)\>

`facilities` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[FacilityData](DndMcpAICsharpFun.Features.Bastions.FacilityData.md)\>

`rules` [BastionRules](DndMcpAICsharpFun.Features.Bastions.BastionRules.md)

`heroId` [long](https://learn.microsoft.com/dotnet/api/system.int64)?

`facility` [string](https://learn.microsoft.com/dotnet/api/system.string)

#### Returns

 [string](https://learn.microsoft.com/dotnet/api/system.string)?

### <a id="DndMcpAICsharpFun_Features_Bastions_BastionEngine_CanAddBasic_DndMcpAICsharpFun_Domain_BastionLayout_System_Collections_Generic_IReadOnlyList_DndMcpAICsharpFun_Features_Bastions_FacilityData__System_String_DndMcpAICsharpFun_Features_Bastions_FacilitySpace_System_Boolean_"></a> CanAddBasic\(BastionLayout, IReadOnlyList<FacilityData\>, string, FacilitySpace, bool\)

Why a basic facility cannot be added at <code class="paramref">space</code> (with <code class="paramref">free</code> marking it as one of
the two free starting ones), or null when it can. Basic facilities have no slots; only duplicates (unless
AllowMultiple) and the free-starting-pair rule apply.

```csharp
public static string? CanAddBasic(BastionLayout layout, IReadOnlyList<FacilityData> facilities, string facility, FacilitySpace space, bool free)
```

#### Parameters

`layout` [BastionLayout](DndMcpAICsharpFun.Domain.BastionLayout.md)

`facilities` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[FacilityData](DndMcpAICsharpFun.Features.Bastions.FacilityData.md)\>

`facility` [string](https://learn.microsoft.com/dotnet/api/system.string)

`space` [FacilitySpace](DndMcpAICsharpFun.Features.Bastions.FacilitySpace.md)

`free` [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

#### Returns

 [string](https://learn.microsoft.com/dotnet/api/system.string)?

### <a id="DndMcpAICsharpFun_Features_Bastions_BastionEngine_Plan_DndMcpAICsharpFun_Domain_BastionLayout_System_Collections_Generic_IReadOnlyList_DndMcpAICsharpFun_Features_Bastions_ContributorFacts__System_Collections_Generic_IReadOnlyList_DndMcpAICsharpFun_Features_Bastions_FacilityData__DndMcpAICsharpFun_Features_Bastions_BastionRules_"></a> Plan\(BastionLayout, IReadOnlyList<ContributorFacts\>, IReadOnlyList<FacilityData\>, BastionRules\)

```csharp
public static BastionPlan Plan(BastionLayout layout, IReadOnlyList<ContributorFacts> contributors, IReadOnlyList<FacilityData> facilities, BastionRules rules)
```

#### Parameters

`layout` [BastionLayout](DndMcpAICsharpFun.Domain.BastionLayout.md)

`contributors` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[ContributorFacts](DndMcpAICsharpFun.Features.Bastions.ContributorFacts.md)\>

`facilities` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[FacilityData](DndMcpAICsharpFun.Features.Bastions.FacilityData.md)\>

`rules` [BastionRules](DndMcpAICsharpFun.Features.Bastions.BastionRules.md)

#### Returns

 [BastionPlan](DndMcpAICsharpFun.Features.Bastions.BastionPlan.md)

