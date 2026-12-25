# <a id="DndMcpAICsharpFun_Features_CharacterAdvice_FeatAbility"></a> Class FeatAbility

Namespace: [DndMcpAICsharpFun.Features.CharacterAdvice](DndMcpAICsharpFun.Features.CharacterAdvice.md)  
Assembly: DndMcpAICsharpFun.dll  

One way a feat raises abilities: <code class="paramref">Fixed</code> are always applied (keys "STR".."CHA"); when
<code class="paramref">ChooseFrom</code> is not empty the player picks <code class="paramref">ChooseCount</code> different abilities
from it and each gets <code class="paramref">ChooseAmount</code>.

```csharp
public sealed record FeatAbility : IEquatable<FeatAbility>
```

#### Inheritance

[object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[FeatAbility](DndMcpAICsharpFun.Features.CharacterAdvice.FeatAbility.md)

#### Implements

[IEquatable<FeatAbility\>](https://learn.microsoft.com/dotnet/api/system.iequatable\-1)

#### Inherited Members

[object.Equals\(object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\)), 
[object.Equals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.equals\#system\-object\-equals\(system\-object\-system\-object\)), 
[object.GetHashCode\(\)](https://learn.microsoft.com/dotnet/api/system.object.gethashcode), 
[object.GetType\(\)](https://learn.microsoft.com/dotnet/api/system.object.gettype), 
[object.ReferenceEquals\(object?, object?\)](https://learn.microsoft.com/dotnet/api/system.object.referenceequals), 
[object.ToString\(\)](https://learn.microsoft.com/dotnet/api/system.object.tostring)

## Constructors

### <a id="DndMcpAICsharpFun_Features_CharacterAdvice_FeatAbility__ctor_System_Collections_Generic_IReadOnlyDictionary_System_String_System_Int32__System_Collections_Generic_IReadOnlyList_System_String__System_Int32_System_Int32_"></a> FeatAbility\(IReadOnlyDictionary<string, int\>, IReadOnlyList<string\>, int, int\)

One way a feat raises abilities: <code class="paramref">Fixed</code> are always applied (keys "STR".."CHA"); when
<code class="paramref">ChooseFrom</code> is not empty the player picks <code class="paramref">ChooseCount</code> different abilities
from it and each gets <code class="paramref">ChooseAmount</code>.

```csharp
public FeatAbility(IReadOnlyDictionary<string, int> Fixed, IReadOnlyList<string> ChooseFrom, int ChooseAmount, int ChooseCount = 1)
```

#### Parameters

`Fixed` [IReadOnlyDictionary](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary\-2)<[string](https://learn.microsoft.com/dotnet/api/system.string), [int](https://learn.microsoft.com/dotnet/api/system.int32)\>

`ChooseFrom` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>

`ChooseAmount` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`ChooseCount` [int](https://learn.microsoft.com/dotnet/api/system.int32)

## Properties

### <a id="DndMcpAICsharpFun_Features_CharacterAdvice_FeatAbility_ChooseAmount"></a> ChooseAmount

```csharp
public int ChooseAmount { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Features_CharacterAdvice_FeatAbility_ChooseCount"></a> ChooseCount

```csharp
public int ChooseCount { get; init; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="DndMcpAICsharpFun_Features_CharacterAdvice_FeatAbility_ChooseFrom"></a> ChooseFrom

```csharp
public IReadOnlyList<string> ChooseFrom { get; init; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist\-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>

### <a id="DndMcpAICsharpFun_Features_CharacterAdvice_FeatAbility_Fixed"></a> Fixed

```csharp
public IReadOnlyDictionary<string, int> Fixed { get; init; }
```

#### Property Value

 [IReadOnlyDictionary](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary\-2)<[string](https://learn.microsoft.com/dotnet/api/system.string), [int](https://learn.microsoft.com/dotnet/api/system.int32)\>

## Methods

### <a id="DndMcpAICsharpFun_Features_CharacterAdvice_FeatAbility_Describe"></a> Describe\(\)

Short text for an alternative, such as "STR +1" or "choose 1 of INT, WIS, CHA +1".

```csharp
public string Describe()
```

#### Returns

 [string](https://learn.microsoft.com/dotnet/api/system.string)

