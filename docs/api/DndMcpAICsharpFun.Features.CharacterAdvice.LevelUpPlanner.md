# <a id="DndMcpAICsharpFun_Features_CharacterAdvice_LevelUpPlanner"></a> Class LevelUpPlanner

Namespace: [DndMcpAICsharpFun.Features.CharacterAdvice](DndMcpAICsharpFun.Features.CharacterAdvice.md)  
Assembly: DndMcpAICsharpFun.dll  

Pure, deterministic computation of "what changes at the next level" for advancing
<code>targetClass</code> by one level. Whether this is an existing-class advance or a new-class dip is
derived from <code class="paramref">sheet</code> — <code>targetClass</code> is a dip if it is not already present
in <code>sheet.Classes</code>, an advance otherwise. No I/O; option menus (`Options`)
are left empty — they are filled by a later grounded-option-lookup step.

```csharp
public sealed class LevelUpPlanner
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[LevelUpPlanner](DndMcpAICsharpFun.Features.CharacterAdvice.LevelUpPlanner.md)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Methods

### <a id="DndMcpAICsharpFun_Features_CharacterAdvice_LevelUpPlanner_Plan_DndMcpAICsharpFun_Domain_CharacterSheet_System_String_DndMcpAICsharpFun_Domain_Entities_Fields_ClassFields_DndMcpAICsharpFun_Domain_Entities_Fields_SubclassFields_DndMcpAICsharpFun_Domain_DndVersion_"></a> Plan\(CharacterSheet, string, ClassFields, SubclassFields?, DndVersion\)

```csharp
public LevelUpDelta Plan(CharacterSheet sheet, string targetClass, ClassFields classFields, SubclassFields? currentSubclassFields, DndVersion edition)
```

#### Parameters

`sheet` [CharacterSheet](DndMcpAICsharpFun.Domain.CharacterSheet.md)

`targetClass` [string](https://learn.microsoft.com/dotnet/api/system.string)

`classFields` [ClassFields](DndMcpAICsharpFun.Domain.Entities.Fields.ClassFields.md)

`currentSubclassFields` [SubclassFields](DndMcpAICsharpFun.Domain.Entities.Fields.SubclassFields.md)?

`edition` [DndVersion](DndMcpAICsharpFun.Domain.DndVersion.md)

#### Returns

 [LevelUpDelta](DndMcpAICsharpFun.Features.CharacterAdvice.LevelUpDelta.md)

