# <a id="DndMcpAICsharpFun_Features_Resolution_MulticlassRules_MulticlassInfo"></a> Class MulticlassRules.MulticlassInfo

Namespace: [DndMcpAICsharpFun.Features.Resolution](DndMcpAICsharpFun.Features.Resolution.md)  
Assembly: DndMcpAICsharpFun.dll  

What a class asks for and gives when it is taken as a multiclass. <code>Requirement</code> is a list of
any-of groups; each group is an all-of set of ability scores. Proficiency names are lower-case as the rule prints them.

```csharp
public sealed record MulticlassRules.MulticlassInfo : IEquatable<MulticlassRules.MulticlassInfo>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[MulticlassRules.MulticlassInfo](DndMcpAICsharpFun.Features.Resolution.MulticlassRules.MulticlassInfo.md)

#### Implements

[IEquatable<MulticlassRules.MulticlassInfo\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Resolution_MulticlassRules_MulticlassInfo__ctor_System_Collections_Generic_IReadOnlyList_System_Collections_Generic_IReadOnlyList_DndMcpAICsharpFun_Features_Resolution_MulticlassRules_AbilityRequirement___System_Collections_Generic_IReadOnlyList_System_String__System_Collections_Generic_IReadOnlyList_System_String__System_Collections_Generic_IReadOnlyList_System_String__DndMcpAICsharpFun_Features_Resolution_MulticlassRules_SkillPick_System_Collections_Generic_IReadOnlyList_DndMcpAICsharpFun_Features_Resolution_MulticlassRules_ToolPick__"></a> MulticlassInfo\(IReadOnlyList<IReadOnlyList<AbilityRequirement\>\>, IReadOnlyList<string\>, IReadOnlyList<string\>, IReadOnlyList<string\>, SkillPick?, IReadOnlyList<ToolPick\>\)

What a class asks for and gives when it is taken as a multiclass. <code>Requirement</code> is a list of
any-of groups; each group is an all-of set of ability scores. Proficiency names are lower-case as the rule prints them.

```csharp
public MulticlassInfo(IReadOnlyList<IReadOnlyList<MulticlassRules.AbilityRequirement>> Requirement, IReadOnlyList<string> Armor, IReadOnlyList<string> Weapons, IReadOnlyList<string> Tools, MulticlassRules.SkillPick? Skills, IReadOnlyList<MulticlassRules.ToolPick> ToolPicks)
```

#### Parameters

`Requirement` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[MulticlassRules](DndMcpAICsharpFun.Features.Resolution.MulticlassRules.md).[AbilityRequirement](DndMcpAICsharpFun.Features.Resolution.MulticlassRules.AbilityRequirement.md)\>\>

`Armor` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>

`Weapons` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>

`Tools` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>

`Skills` [MulticlassRules](DndMcpAICsharpFun.Features.Resolution.MulticlassRules.md).[SkillPick](DndMcpAICsharpFun.Features.Resolution.MulticlassRules.SkillPick.md)?

`ToolPicks` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[MulticlassRules](DndMcpAICsharpFun.Features.Resolution.MulticlassRules.md).[ToolPick](DndMcpAICsharpFun.Features.Resolution.MulticlassRules.ToolPick.md)\>

## Properties

### <a id="DndMcpAICsharpFun_Features_Resolution_MulticlassRules_MulticlassInfo_Armor"></a> Armor

```csharp
public IReadOnlyList<string> Armor { get; init; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>

### <a id="DndMcpAICsharpFun_Features_Resolution_MulticlassRules_MulticlassInfo_Requirement"></a> Requirement

```csharp
public IReadOnlyList<IReadOnlyList<MulticlassRules.AbilityRequirement>> Requirement { get; init; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[MulticlassRules](DndMcpAICsharpFun.Features.Resolution.MulticlassRules.md).[AbilityRequirement](DndMcpAICsharpFun.Features.Resolution.MulticlassRules.AbilityRequirement.md)\>\>

### <a id="DndMcpAICsharpFun_Features_Resolution_MulticlassRules_MulticlassInfo_Skills"></a> Skills

```csharp
public MulticlassRules.SkillPick? Skills { get; init; }
```

#### Property Value

 [MulticlassRules](DndMcpAICsharpFun.Features.Resolution.MulticlassRules.md).[SkillPick](DndMcpAICsharpFun.Features.Resolution.MulticlassRules.SkillPick.md)?

### <a id="DndMcpAICsharpFun_Features_Resolution_MulticlassRules_MulticlassInfo_ToolPicks"></a> ToolPicks

```csharp
public IReadOnlyList<MulticlassRules.ToolPick> ToolPicks { get; init; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[MulticlassRules](DndMcpAICsharpFun.Features.Resolution.MulticlassRules.md).[ToolPick](DndMcpAICsharpFun.Features.Resolution.MulticlassRules.ToolPick.md)\>

### <a id="DndMcpAICsharpFun_Features_Resolution_MulticlassRules_MulticlassInfo_Tools"></a> Tools

```csharp
public IReadOnlyList<string> Tools { get; init; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>

### <a id="DndMcpAICsharpFun_Features_Resolution_MulticlassRules_MulticlassInfo_Weapons"></a> Weapons

```csharp
public IReadOnlyList<string> Weapons { get; init; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>

