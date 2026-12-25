# <a id="DndMcpAICsharpFun_Features_Resolution_MulticlassRules_AbilityRequirement"></a> Class MulticlassRules.AbilityRequirement

Namespace: [DndMcpAICsharpFun.Features.Resolution](DndMcpAICsharpFun.Features.Resolution.md)  
Assembly: DndMcpAICsharpFun.dll  

One ability score the rule asks for ("Strength", 13).

```csharp
public sealed record MulticlassRules.AbilityRequirement : IEquatable<MulticlassRules.AbilityRequirement>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[MulticlassRules.AbilityRequirement](DndMcpAICsharpFun.Features.Resolution.MulticlassRules.AbilityRequirement.md)

#### Implements

[IEquatable<MulticlassRules.AbilityRequirement\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Resolution_MulticlassRules_AbilityRequirement__ctor_System_String_System_Int32_"></a> AbilityRequirement\(string, int\)

One ability score the rule asks for ("Strength", 13).

```csharp
public AbilityRequirement(string Ability, int Minimum)
```

#### Parameters

`Ability` [string](https://learn.microsoft.com/dotnet/api/system.string)

`Minimum` [int](https://learn.microsoft.com/dotnet/api/system.int32)

## Properties

### <a id="DndMcpAICsharpFun_Features_Resolution_MulticlassRules_AbilityRequirement_Ability"></a> Ability

```csharp
public string Ability { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_Resolution_MulticlassRules_AbilityRequirement_Minimum"></a> Minimum

```csharp
public int Minimum { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

