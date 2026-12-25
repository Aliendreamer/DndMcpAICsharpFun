# <a id="DndMcpAICsharpFun_Features_Bastions_ContributorFacts"></a> Class ContributorFacts

Namespace: [DndMcpAICsharpFun.Features.Bastions](DndMcpAICsharpFun.Features.Bastions.md)  
Assembly: DndMcpAICsharpFun.dll  

What one contributor (a linked hero, or the fun-mode ticks) brings to a Bastion. <code>AnyFocus</code> is the fun-mode
"any focus" tick: it satisfies every focus prerequisite. <code>NotContributing</code> carries the reason a contributor gives
no slots (for example a 2014 hero).

```csharp
public sealed record ContributorFacts : IEquatable<ContributorFacts>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[ContributorFacts](DndMcpAICsharpFun.Features.Bastions.ContributorFacts.md)

#### Implements

[IEquatable<ContributorFacts\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_Bastions_ContributorFacts__ctor_System_Nullable_System_Int64__System_String_System_Int32_System_Collections_Generic_IReadOnlySet_DndMcpAICsharpFun_Features_Bastions_FocusKind__System_Boolean_System_Boolean_System_String_System_Boolean_"></a> ContributorFacts\(long?, string, int, IReadOnlySet<FocusKind\>, bool, bool, string?, bool\)

What one contributor (a linked hero, or the fun-mode ticks) brings to a Bastion. <code>AnyFocus</code> is the fun-mode
"any focus" tick: it satisfies every focus prerequisite. <code>NotContributing</code> carries the reason a contributor gives
no slots (for example a 2014 hero).

```csharp
public ContributorFacts(long? HeroId, string Label, int Level, IReadOnlySet<FocusKind> Foci, bool Expertise, bool FightingStyle, string? NotContributing = null, bool AnyFocus = false)
```

#### Parameters

`HeroId` [long](https://learn.microsoft.com/dotnet/api/system.int64)?

`Label` [string](https://learn.microsoft.com/dotnet/api/system.string)

`Level` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`Foci` [IReadOnlySet](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlyset\-1)<[FocusKind](DndMcpAICsharpFun.Features.Bastions.FocusKind.md)\>

`Expertise` [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

`FightingStyle` [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

`NotContributing` [string](https://learn.microsoft.com/dotnet/api/system.string)?

`AnyFocus` [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

## Properties

### <a id="DndMcpAICsharpFun_Features_Bastions_ContributorFacts_AnyFocus"></a> AnyFocus

```csharp
public bool AnyFocus { get; init; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_Features_Bastions_ContributorFacts_Expertise"></a> Expertise

```csharp
public bool Expertise { get; init; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_Features_Bastions_ContributorFacts_FightingStyle"></a> FightingStyle

```csharp
public bool FightingStyle { get; init; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_Features_Bastions_ContributorFacts_Foci"></a> Foci

```csharp
public IReadOnlySet<FocusKind> Foci { get; init; }
```

#### Property Value

 [IReadOnlySet](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlyset\-1)<[FocusKind](DndMcpAICsharpFun.Features.Bastions.FocusKind.md)\>

### <a id="DndMcpAICsharpFun_Features_Bastions_ContributorFacts_HasAnyFocus"></a> HasAnyFocus

True when the contributor has some focus (a class focus, or the "any focus" tick).

```csharp
public bool HasAnyFocus { get; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="DndMcpAICsharpFun_Features_Bastions_ContributorFacts_HeroId"></a> HeroId

```csharp
public long? HeroId { get; init; }
```

#### Property Value

 [long](https://learn.microsoft.com/dotnet/api/system.int64)?

### <a id="DndMcpAICsharpFun_Features_Bastions_ContributorFacts_Label"></a> Label

```csharp
public string Label { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="DndMcpAICsharpFun_Features_Bastions_ContributorFacts_Level"></a> Level

```csharp
public int Level { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Features_Bastions_ContributorFacts_NotContributing"></a> NotContributing

```csharp
public string? NotContributing { get; init; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)?

## Methods

### <a id="DndMcpAICsharpFun_Features_Bastions_ContributorFacts_Excluded_System_String_"></a> Excluded\(string\)

The same facts marked as not contributing (no slots, every pick flagged with <code class="paramref">reason</code>).

```csharp
public ContributorFacts Excluded(string reason)
```

#### Parameters

`reason` [string](https://learn.microsoft.com/dotnet/api/system.string)

#### Returns

 [ContributorFacts](DndMcpAICsharpFun.Features.Bastions.ContributorFacts.md)

### <a id="DndMcpAICsharpFun_Features_Bastions_ContributorFacts_FromSheet_System_Int64_System_String_DndMcpAICsharpFun_Domain_CharacterSheet_"></a> FromSheet\(long, string, CharacterSheet\)

Facts worked out from a hero's sheet: level, focus from class, expertise and fighting-style features.

```csharp
public static ContributorFacts FromSheet(long heroId, string name, CharacterSheet sheet)
```

#### Parameters

`heroId` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`name` [string](https://learn.microsoft.com/dotnet/api/system.string)

`sheet` [CharacterSheet](DndMcpAICsharpFun.Domain.CharacterSheet.md)

#### Returns

 [ContributorFacts](DndMcpAICsharpFun.Features.Bastions.ContributorFacts.md)

### <a id="DndMcpAICsharpFun_Features_Bastions_ContributorFacts_FromTicks_System_Int32_DndMcpAICsharpFun_Domain_FocusTicks_"></a> FromTicks\(int, FocusTicks\)

Facts of the "for fun" mode: a level and ticked prerequisites. The Any tick satisfies every focus.

```csharp
public static ContributorFacts FromTicks(int level, FocusTicks ticks)
```

#### Parameters

`level` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`ticks` [FocusTicks](DndMcpAICsharpFun.Domain.FocusTicks.md)

#### Returns

 [ContributorFacts](DndMcpAICsharpFun.Features.Bastions.ContributorFacts.md)

