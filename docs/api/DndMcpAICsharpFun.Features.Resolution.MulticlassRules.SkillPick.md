# <a id="DndMcpAICsharpFun_Features_Resolution_MulticlassRules_SkillPick"></a> Class MulticlassRules.SkillPick

Namespace: [DndMcpAICsharpFun.Features.Resolution](DndMcpAICsharpFun.Features.Resolution.md)  
Assembly: DndMcpAICsharpFun.dll  

A "choose N skills from this list" grant.

```csharp
public sealed record MulticlassRules.SkillPick : IEquatable<MulticlassRules.SkillPick>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[MulticlassRules.SkillPick](DndMcpAICsharpFun.Features.Resolution.MulticlassRules.SkillPick.md)

#### Implements

[IEquatable<MulticlassRules.SkillPick\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Resolution_MulticlassRules_SkillPick__ctor_System_Int32_System_Collections_Generic_IReadOnlyList_System_String__"></a> SkillPick\(int, IReadOnlyList<string\>\)

A "choose N skills from this list" grant.

```csharp
public SkillPick(int Count, IReadOnlyList<string> From)
```

#### Parameters

`Count` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`From` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>

## Properties

### <a id="DndMcpAICsharpFun_Features_Resolution_MulticlassRules_SkillPick_Count"></a> Count

```csharp
public int Count { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Features_Resolution_MulticlassRules_SkillPick_From"></a> From

```csharp
public IReadOnlyList<string> From { get; init; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>

