# <a id="DndMcpAICsharpFun_Features_PopularBuilds_BuildPrefill"></a> Class BuildPrefill

Namespace: [DndMcpAICsharpFun.Features.PopularBuilds](DndMcpAICsharpFun.Features.PopularBuilds.md)  
Assembly: DndMcpAICsharpFun.dll  

Fills the subclass and ability-or-feat answers of a level from the build's row, and turns a
build's allowed values into something the plan's choice really offers. The one place that matching lives
(the level-up wizard and the new-hero page both use it).

```csharp
public static class BuildPrefill
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[BuildPrefill](DndMcpAICsharpFun.Features.PopularBuilds.BuildPrefill.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.MemberwiseClone\(\)](https://learn.microsoft.com/dotnet/api/system.object.memberwiseclone), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Methods

### <a id="DndMcpAICsharpFun_Features_PopularBuilds_BuildPrefill_Apply_DndMcpAICsharpFun_Features_LevelUp_StepPlan_DndMcpAICsharpFun_Domain_ProgressionStep_System_Collections_Generic_IDictionary_System_String_System_String__"></a> Apply\(StepPlan, ProgressionStep?, IDictionary<string, string\>\)

Sets <code>subclass</code> and <code>asi</code> from the row when the plan asks for them and no answer is there yet.
True when anything was set. The caller checks that the plan's class is the row's class.

```csharp
public static bool Apply(StepPlan plan, ProgressionStep? row, IDictionary<string, string> answers)
```

#### Parameters

`plan` [StepPlan](DndMcpAICsharpFun.Features.LevelUp.StepPlan.md)

`row` [ProgressionStep](DndMcpAICsharpFun.Domain.ProgressionStep.md)?

`answers` [IDictionary](https://learn.microsoft.com/dotnet/api/system.collections.generic.idictionary\-2)<[string](https://learn.microsoft.com/dotnet/api/system.string), [string](https://learn.microsoft.com/dotnet/api/system.string)\>

#### Returns

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_Features_PopularBuilds_BuildPrefill_CanApply_DndMcpAICsharpFun_Features_LevelUp_StepPlan_System_Collections_Generic_IEnumerable_DndMcpAICsharpFun_Features_PopularBuilds_PickDifference__"></a> CanApply\(StepPlan?, IEnumerable<PickDifference\>\)

True when "Use the build's pick" would change something: a class difference (the caller restarts
with the build's class) or a subclass/ASI difference the plan's choice really offers.

```csharp
public static bool CanApply(StepPlan? plan, IEnumerable<PickDifference> differences)
```

#### Parameters

`plan` [StepPlan](DndMcpAICsharpFun.Features.LevelUp.StepPlan.md)?

`differences` [IEnumerable](https://learn.microsoft.com/dotnet/api/system.collections.generic.ienumerable\-1)<[PickDifference](DndMcpAICsharpFun.Features.PopularBuilds.PickDifference.md)\>

#### Returns

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_Features_PopularBuilds_BuildPrefill_FirstAllowedOption_DndMcpAICsharpFun_Features_LevelUp_StepChoice_System_Collections_Generic_IReadOnlyList_System_String__"></a> FirstAllowedOption\(StepChoice, IReadOnlyList<string\>\)

The first allowed value the choice actually offers, as the answer to store; null when none is.
A choice without a list of options (typed answer) takes the first usable allowed value as it stands.

```csharp
public static string? FirstAllowedOption(StepChoice choice, IReadOnlyList<string> allowed)
```

#### Parameters

`choice` [StepChoice](DndMcpAICsharpFun.Features.LevelUp.StepChoice.md)

`allowed` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>

#### Returns

 [string](https://learn.microsoft.com/dotnet/api/system.string)?

